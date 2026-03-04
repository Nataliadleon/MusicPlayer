using Hqub.Lastfm;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using System.ComponentModel;
using System.Windows.Forms;
using TagLib;

namespace MusicPlayer
{
    public partial class MusicPlayer1 : Form
    {
        private AudioFileReader audioFile;
        private WaveOutEvent outputDevice;
        private string apiKey = "672a5f152d84bce12da3dd4fc668f77a";
        private List<string> rutasCompletas = new List<string>();
        private OpenFileDialog buscadorArchivos = new OpenFileDialog();
        private bool estaSilenciado = false;
        private int volumenAnterior = 50;
        private bool modoAleatorio = false;
        private Random random = new Random();

        public MusicPlayer1()
        {

            ConfigurarColumnasDetalles();
            InitializeComponent();
            ConfigurarBuscador();
            picAlbum.AllowDrop = true;
            CargarPlaylist();
        }
        private void ConfigurarBuscador()
        {
            buscadorArchivos.Filter = "Archivos MP3 (*.mp3)|*.mp3|Todos los archivos (*.*)|*.*";
            buscadorArchivos.Multiselect = true;
            buscadorArchivos.Title = "Selecciona tus canciones favoritas";
        }
        private void ConfigurarColumnasDetalles()
        {
            // Creamos dos columnas: una para el nombre de la propiedad y otra para el valor
            dgvDetalles.Columns.Add("Propiedad", "Propiedad");
            dgvDetalles.Columns.Add("Valor", "Detalle");

            // Ajuste visual para que ocupen todo el ancho
            dgvDetalles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalles.Columns.Clear();
        }
        private void CargarPlaylist()
        {// Usamos System.IO.File para los archivos de texto
            if (System.IO.File.Exists("playlist.txt"))
            {
                // LIMPIEZA PREVIA para evitar duplicados al recargar
                rutasCompletas.Clear();
                lstPlaylist.Items.Clear();

                try
                {
                    var lineas = System.IO.File.ReadAllLines("playlist.txt");
                    foreach (var ruta in lineas)
                    {
                        if (System.IO.File.Exists(ruta))
                        {
                            rutasCompletas.Add(ruta);

                            // Usamos TagLib.File para la música
                            var musicFile = TagLib.File.Create(ruta);

                            string mostrar = string.IsNullOrEmpty(musicFile.Tag.Title)
                                ? System.IO.Path.GetFileName(ruta)
                                : $"{musicFile.Tag.FirstArtist} - {musicFile.Tag.Title}";

                            lstPlaylist.Items.Add(mostrar);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar: " + ex.Message);
                }
            }
        }
        private void ActualizarArchivoPlaylist()
        {
            try
            {
                System.IO.File.WriteAllLines("playlist.txt", rutasCompletas);
            }
            catch { /* Manejar error silenciosamente */ }
        }
        private void IniciarReproduccion()
        {// 1. Verificamos que haya algo seleccionado en el ListBox
            if (lstPlaylist.SelectedIndex == -1) return;

            // 2. Obtenemos la ruta física usando el índice
            int indice = lstPlaylist.SelectedIndex;
            string rutaArchivo = rutasCompletas[indice];

            // 3. Limpieza de los recursos de audio de NAudio
            if (outputDevice != null) { outputDevice.Stop(); outputDevice.Dispose(); outputDevice = null; }
            if (audioFile != null) { audioFile.Dispose(); audioFile = null; }

            try
            {
                // 4. Configuración y reproducción del audio
                audioFile = new AudioFileReader(rutaArchivo);
                outputDevice = new WaveOutEvent();
                outputDevice.Init(audioFile);

                // --- LA LÍNEA MÁGICA VA AQUÍ ---
                outputDevice.PlaybackStopped += OnPlaybackStopped;
                // -------------------------------

                outputDevice.Play();

                // 5. EXTRACCIÓN DE METADATOS CON TAGLIB#
                var file = TagLib.File.Create(rutaArchivo);
                string artista = string.IsNullOrEmpty(file.Tag.FirstArtist) ? "Artista Desconocido" : file.Tag.FirstArtist;
                string titulo = string.IsNullOrEmpty(file.Tag.Title) ? Path.GetFileNameWithoutExtension(rutaArchivo) : file.Tag.Title;

                // 6. ACTUALIZACIÓN DE LA INTERFAZ VISUAL
                lblInfoCancion.Text = $"{artista} - {titulo}";
                CargarImagenAlbum(rutaArchivo);
                outputDevice.Play(); outputDevice.Stop();
                ActualizarDetallesTecnicos(rutaArchivo);

                // 7. Configuración de tiempos y controles
                trackBarTime.Maximum = (int)audioFile.TotalTime.TotalSeconds;
                lblTotalTime.Text = audioFile.TotalTime.ToString(@"mm\:ss");
                timer1.Start();

                // Actualizamos el icono (Usamos el símbolo de pausa real para que no parezca una "i")
                btnPlayPause.Text = "⏸";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al reproducir: " + ex.Message);
            }
        }

        private void OnPlaybackStopped(object sender, StoppedEventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                // Solo si hay canciones, pasamos a la siguiente
                if (lstPlaylist.Items.Count > 0)
                {
                    btnNext_Click(null, null); // Reutilizamos tu lógica del botón Next
                }
            }));
        }
        private void ActualizarDetallesTecnicos(string ruta)
        {
            try
            {
                var file = TagLib.File.Create(ruta);
                dgvDetalles.Rows.Clear();

                // Añadimos la info técnica fila por fila
                dgvDetalles.Rows.Add("Álbum", file.Tag.Album ?? "N/A");
                dgvDetalles.Rows.Add("Año", file.Tag.Year != 0 ? file.Tag.Year.ToString() : "N/A");
                dgvDetalles.Rows.Add("Género", file.Tag.FirstGenre ?? "N/A");
                dgvDetalles.Rows.Add("Bitrate", file.Properties.AudioBitrate + " kbps");
                dgvDetalles.Rows.Add("Frecuencia", file.Properties.AudioSampleRate + " Hz");
            }
            catch { /* Evita que el programa truene si el archivo está ocupado */ }
        }
        private async Task BuscarCaratulaEnLinea(string nombreCancion)
        {
            try
            {
                lblStatus.Text = "Buscando en Last.fm...";
                var client = new LastfmClient(apiKey);

                // Intentamos limpiar un poco el nombre si tiene guiones (Artista - Canción)
                string[] partes = nombreCancion.Split('-');
                PagedResponse<Hqub.Lastfm.Entities.Track> response;

                if (partes.Length > 1)
                {
                    // Si hay un guión, buscamos usando artista y track por separado
                    response = await client.Track.SearchAsync(partes[1].Trim(), partes[0].Trim());
                }
                else
                {
                    // Si no hay guión, buscamos el texto completo
                    response = await client.Track.SearchAsync(nombreCancion);
                }

                if (response != null && response.Items.Count > 0)
                {
                    var track = response.Items.ElementAt(0);
                    // IMPORTANTE: Last.fm a veces devuelve URLs vacías o la estrella si no hay arte
                    string urlImagen = track.Images.LastOrDefault()?.Url;

                    // Filtro para evitar la imagen de la estrella (si la URL contiene "default_album")
                    if (!string.IsNullOrEmpty(urlImagen) && !urlImagen.Contains("default_album"))
                    {
                        picAlbum.LoadAsync(urlImagen);
                        lblStatus.Text = "Imagen cargada";
                        return;
                    }
                }

                // Si llegamos aquí, es que no hubo foto real
                picAlbum.Image = Properties.Resources.default_album;
                lblStatus.Text = "Sin carátula";
            }
            catch
            {
                picAlbum.Image = Properties.Resources.default_album;
                lblStatus.Text = "Error de conexión";
            }
        }
        private void picAlbum_LoadCompleted(object sender, AsyncCompletedEventArgs e)
        {
            // Cuando la imagen de internet termina de bajar, borramos el texto de carga
            lblStatus.Text = "";
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (buscadorArchivos.ShowDialog() == DialogResult.OK)
            {
                foreach (string ruta in buscadorArchivos.FileNames)
                {
                    if (!rutasCompletas.Contains(ruta))
                    {
                        rutasCompletas.Add(ruta);

                        // EXTRAEMOS TÍTULO BONITO CON TAGLIB#
                        var file = TagLib.File.Create(ruta);
                        string titulo = string.IsNullOrEmpty(file.Tag.Title)
                            ? Path.GetFileName(ruta)
                            : $"{file.Tag.FirstArtist} - {file.Tag.Title}";

                        lstPlaylist.Items.Add(titulo);
                    }
                }
                ActualizarArchivoPlaylist();
            }
        }

        private void btnPlayPause_Click(object sender, EventArgs e)
        {
            // CASO 1: No hay nada cargado o la reproducción se detuvo por completo
            if (outputDevice == null || outputDevice.PlaybackState == PlaybackState.Stopped)
            {
                IniciarReproduccion();
            }
            // CASO 2: La música está sonando, así que la pausamos
            else if (outputDevice.PlaybackState == PlaybackState.Playing)
            {
                outputDevice.Pause();
                btnPlayPause.Text = "▶"; // Cambiamos el texto para indicar que puede volver a sonar
            }
            // CASO 3: La música está en pausa, así que la reanudamos
            else if (outputDevice.PlaybackState == PlaybackState.Paused)
            {
                outputDevice.Play();
                btnPlayPause.Text = "⏸"; // Usamos el símbolo de pausa
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                trackBarTime.Value = (int)audioFile.CurrentTime.TotalSeconds;
                lblCurrentTime.Text = audioFile.CurrentTime.ToString(@"mm\:ss");
            }
        }

        private void trackBarTime_Scroll(object sender, EventArgs e)
        {
            if (audioFile != null)
            {
                // Saltamos en la canción al segundo que elegimos en la barra
                audioFile.CurrentTime = TimeSpan.FromSeconds(trackBarTime.Value);
            }
        }

        private void trackBarVolume_Scroll(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                // NAudio usa valores de 0.0f a 1.0f
                outputDevice.Volume = trackBarVolume.Value / 100f;
            }

            // Si movemos la barra, quitamos el modo silencio
            estaSilenciado = false;
            btnMute.Text = "🔊";
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (lstPlaylist.Items.Count > 0)
            {
                int nuevoIndice;

                if (modoAleatorio)
                {
                    // Elige un número al azar entre 0 y el total de canciones
                    nuevoIndice = random.Next(0, lstPlaylist.Items.Count);
                }
                else
                {
                    // Sigue el orden normal
                    nuevoIndice = (lstPlaylist.SelectedIndex + 1) % lstPlaylist.Items.Count;
                }

                lstPlaylist.SelectedIndex = nuevoIndice;
                IniciarReproduccion();
            }

        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (lstPlaylist.Items.Count > 0)
            {
                int nuevoIndice = (lstPlaylist.SelectedIndex - 1 + lstPlaylist.Items.Count) % lstPlaylist.Items.Count;
                lstPlaylist.SelectedIndex = nuevoIndice;
                IniciarReproduccion();
            }
        }

        private void lstPlaylist_DoubleClick(object sender, EventArgs e)
        {
            if (lstPlaylist.SelectedIndex != -1)
            {
                IniciarReproduccion();
            }
        }

        private void btnClearList_Click(object sender, EventArgs e)
        {
            if (outputDevice != null)
            {
                outputDevice.Stop();
            }

            lstPlaylist.Items.Clear();
            rutasCompletas.Clear();

            //Reseteamos los labels y la barra de progreso
            lblCurrentTime.Text = "00:00";
            lblTotalTime.Text = "00:00";
            trackBarTime.Value = 0;
            btnPlayPause.Text = "▶ Play";

            //Apagamos el reloj
            timer1.Stop();
            ActualizarArchivoPlaylist();
            MessageBox.Show("Lista vaciada correctamente.");
        }

        private void btnRemoveSong_Click(object sender, EventArgs e)
        {
            // 1. Verificamos que haya algo seleccionado para borrar
            if (lstPlaylist.SelectedIndex != -1)
            {
                // Guardamos el índice seleccionado
                int indiceAEliminar = lstPlaylist.SelectedIndex;

                // 2. Si la canción que vamos a borrar es la que está sonando, detenemos el audio
                if (outputDevice != null && outputDevice.PlaybackState != PlaybackState.Stopped)
                {
                    outputDevice.Stop();
                }

                // 3. Eliminamos de la lista secreta (rutas)
                rutasCompletas.RemoveAt(indiceAEliminar);

                // 4. Eliminamos de la lista visual (ListBox)
                lstPlaylist.Items.RemoveAt(indiceAEliminar);
                ActualizarArchivoPlaylist();
                // 5. Limpiamos los labels de tiempo si la lista queda vacía
                if (lstPlaylist.Items.Count == 0)
                {
                    lblCurrentTime.Text = "00:00";
                    lblTotalTime.Text = "00:00";
                    trackBarTime.Value = 0;
                    timer1.Stop();
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una canción de la lista para eliminarla.");
            }
        }
        private async void CargarImagenAlbum(string ruta)
        {
            try
            {
                // INTENTO 1: Usar TagLib# para buscar imagen incrustada en el MP3
                var archivoMetadatos = TagLib.File.Create(ruta);

                if (archivoMetadatos.Tag.Pictures.Length > 0)
                {
                    var binarioImagen = archivoMetadatos.Tag.Pictures[0].Data.Data;
                    using (var ms = new MemoryStream(binarioImagen))
                    {
                        picAlbum.Image = Image.FromStream(ms);
                    }
                    lblStatus.Text = "Imagen del archivo local";
                }
                else
                {
                    // INTENTO 2: Si no tiene imagen, buscar en Last.fm vía internet
                    string nombreLimpio = Path.GetFileNameWithoutExtension(ruta);
                    await BuscarCaratulaEnLinea(nombreLimpio);
                }
            }
            catch
            {
                // Si falla el archivo, intentamos internet de todos modos
                await BuscarCaratulaEnLinea(Path.GetFileNameWithoutExtension(ruta));
            }

        }
        private void lstPlaylist_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void picAlbum_DragEnter(object sender, DragEventArgs e)
        {
            // Si lo que arrastran es un archivo, permitimos la copia
            if (e.Data.GetDataPresent(DataFormats.FileDrop))
                e.Effect = DragDropEffects.Copy;
        }

        private void picAlbum_DragDrop(object sender, DragEventArgs e)
        {
            // Si lo que arrastran es un archivo, permitimos la copia
            // Obtenemos la ruta del archivo soltado
            string[] archivos = (string[])e.Data.GetData(DataFormats.FileDrop);
            string rutaImagen = archivos[0];

            try
            {
                // Cargamos la imagen seleccionada manualmente
                picAlbum.Image = Image.FromFile(rutaImagen);
                lblStatus.Text = "Imagen personalizada";
            }
            catch
            {
                MessageBox.Show("Asegúrate de soltar una imagen válida (JPG o PNG).");
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                // Guardamos todas las rutas de la lista 'rutasCompletas' en un archivo de texto
                System.IO.File.WriteAllLines("playlist.txt", rutasCompletas);
            }
            catch (Exception ex)
            {
                // Si hay un error al guardar, no bloqueamos el cierre
            }
        }

        private void btnMute_Click(object sender, EventArgs e)
        {
            if (outputDevice == null) return;

            if (!estaSilenciado)
            {
                // Guardamos el volumen actual para recuperarlo después
                volumenAnterior = trackBarVolume.Value;
                trackBarVolume.Value = 0;
                outputDevice.Volume = 0f;
                btnMute.Text = "🔇";
                estaSilenciado = true;
            }
            else
            {
                // Restauramos el volumen anterior
                trackBarVolume.Value = volumenAnterior;
                outputDevice.Volume = volumenAnterior / 100f;
                btnMute.Text = "🔊";
                estaSilenciado = false;
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnOpenWMP_Click(object sender, EventArgs e)
        {
            // 1. Verificamos que haya una canción seleccionada en la lista (ListBox)
            if (lstPlaylist.SelectedIndex != -1)
            {
                // 2. Obtenemos la ruta real usando el índice seleccionado
                int indice = lstPlaylist.SelectedIndex;
                string rutaArchivo = rutasCompletas[indice];

                try
                {
                    // 3. Pausamos nuestro reproductor para evitar que suenen dos cosas a la vez
                    if (outputDevice != null && outputDevice.PlaybackState == PlaybackState.Playing)
                    {
                        outputDevice.Pause();
                        btnPlayPause.Text = "▶"; // Cambiamos el icono a Play
                    }

                    // 4. Abrimos el archivo con el reproductor predeterminado de Windows
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = rutaArchivo,
                        UseShellExecute = true
                    });
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir el archivo: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Por favor, selecciona una canción de la lista primero.");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Verificamos que haya una canción seleccionada en tu ListBox
            if (lstPlaylist.SelectedIndex != -1)
            {
                // 2. Obtenemos la ruta real desde tu lista de rutas
                string rutaArchivo = rutasCompletas[lstPlaylist.SelectedIndex];

                try
                {
                    // 3. Ejecutamos el explorador de archivos con el comando /select
                    // Esto abre la carpeta y marca el archivo en azul automáticamente.
                    string argumento = $"/select,\"{rutaArchivo}\"";
                    System.Diagnostics.Process.Start("explorer.exe", argumento);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo abrir la carpeta: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Primero selecciona una canción de la lista.");
            }
        }

        private void lblInfoCancion_Click(object sender, EventArgs e)
        {

        }

        private void btnShuffle_Click(object sender, EventArgs e)
        {
         
        }
    }
}