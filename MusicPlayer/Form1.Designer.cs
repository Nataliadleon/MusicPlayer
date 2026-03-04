namespace MusicPlayer
{
    partial class MusicPlayer1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MusicPlayer1));
            btnPlayPause = new Button();
            btnNext = new Button();
            btnPrevious = new Button();
            lstPlaylist = new ListBox();
            trackBarTime = new TrackBar();
            trackBarVolume = new TrackBar();
            lblCurrentTime = new Label();
            lblTotalTime = new Label();
            btnAdd = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            btnClearList = new Button();
            btnRemoveSong = new Button();
            picAlbum = new PictureBox();
            lblStatus = new Label();
            btnMute = new Button();
            lblInfoCancion = new Label();
            btnOpenWMP = new Button();
            button1 = new Button();
            btnShuffle = new Button();
            dgvDetalles = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)trackBarTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAlbum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            SuspendLayout();
            // 
            // btnPlayPause
            // 
            btnPlayPause.BackColor = Color.Transparent;
            btnPlayPause.FlatAppearance.BorderSize = 0;
            btnPlayPause.FlatStyle = FlatStyle.Flat;
            btnPlayPause.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPlayPause.ForeColor = Color.DarkMagenta;
            btnPlayPause.Location = new Point(406, 259);
            btnPlayPause.Name = "btnPlayPause";
            btnPlayPause.Size = new Size(52, 58);
            btnPlayPause.TabIndex = 0;
            btnPlayPause.Text = "▶";
            btnPlayPause.UseVisualStyleBackColor = false;
            btnPlayPause.Click += btnPlayPause_Click;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.Transparent;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.ForeColor = Color.DarkMagenta;
            btnNext.Location = new Point(499, 269);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(49, 45);
            btnNext.TabIndex = 1;
            btnNext.Text = "⏭";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // btnPrevious
            // 
            btnPrevious.BackColor = Color.Transparent;
            btnPrevious.FlatAppearance.BorderSize = 0;
            btnPrevious.FlatStyle = FlatStyle.Flat;
            btnPrevious.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPrevious.ForeColor = Color.DarkMagenta;
            btnPrevious.Location = new Point(309, 265);
            btnPrevious.Name = "btnPrevious";
            btnPrevious.Size = new Size(48, 52);
            btnPrevious.TabIndex = 2;
            btnPrevious.Text = "⏮";
            btnPrevious.UseVisualStyleBackColor = false;
            btnPrevious.Click += btnPrevious_Click;
            // 
            // lstPlaylist
            // 
            lstPlaylist.BackColor = Color.MistyRose;
            lstPlaylist.FormattingEnabled = true;
            lstPlaylist.Location = new Point(35, 39);
            lstPlaylist.Name = "lstPlaylist";
            lstPlaylist.Size = new Size(225, 224);
            lstPlaylist.TabIndex = 3;
            lstPlaylist.DoubleClick += lstPlaylist_DoubleClick;
            lstPlaylist.KeyDown += lstPlaylist_KeyDown;
            // 
            // trackBarTime
            // 
            trackBarTime.Location = new Point(312, 323);
            trackBarTime.Name = "trackBarTime";
            trackBarTime.Size = new Size(236, 56);
            trackBarTime.TabIndex = 4;
            trackBarTime.Scroll += trackBarTime_Scroll;
            // 
            // trackBarVolume
            // 
            trackBarVolume.BackColor = Color.Linen;
            trackBarVolume.Location = new Point(579, 39);
            trackBarVolume.Maximum = 100;
            trackBarVolume.Name = "trackBarVolume";
            trackBarVolume.Orientation = Orientation.Vertical;
            trackBarVolume.Size = new Size(56, 224);
            trackBarVolume.TabIndex = 5;
            trackBarVolume.Scroll += trackBarVolume_Scroll;
            // 
            // lblCurrentTime
            // 
            lblCurrentTime.AutoSize = true;
            lblCurrentTime.BackColor = Color.Transparent;
            lblCurrentTime.Location = new Point(281, 319);
            lblCurrentTime.Name = "lblCurrentTime";
            lblCurrentTime.Size = new Size(36, 20);
            lblCurrentTime.TabIndex = 6;
            lblCurrentTime.Text = "0:00";
            // 
            // lblTotalTime
            // 
            lblTotalTime.AutoSize = true;
            lblTotalTime.BackColor = Color.Transparent;
            lblTotalTime.Location = new Point(542, 323);
            lblTotalTime.Name = "lblTotalTime";
            lblTotalTime.Size = new Size(36, 20);
            lblTotalTime.TabIndex = 7;
            lblTotalTime.Text = "0:00";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(35, 272);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(225, 29);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add Song";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // btnClearList
            // 
            btnClearList.Location = new Point(35, 362);
            btnClearList.Name = "btnClearList";
            btnClearList.Size = new Size(225, 29);
            btnClearList.TabIndex = 9;
            btnClearList.Text = "Clear List";
            btnClearList.UseVisualStyleBackColor = true;
            btnClearList.Click += btnClearList_Click;
            // 
            // btnRemoveSong
            // 
            btnRemoveSong.Location = new Point(35, 319);
            btnRemoveSong.Name = "btnRemoveSong";
            btnRemoveSong.Size = new Size(225, 29);
            btnRemoveSong.TabIndex = 10;
            btnRemoveSong.Text = "Remove Song";
            btnRemoveSong.UseVisualStyleBackColor = true;
            btnRemoveSong.Click += btnRemoveSong_Click;
            // 
            // picAlbum
            // 
            picAlbum.BackColor = Color.Transparent;
            picAlbum.Location = new Point(304, 39);
            picAlbum.Name = "picAlbum";
            picAlbum.Size = new Size(239, 224);
            picAlbum.SizeMode = PictureBoxSizeMode.Zoom;
            picAlbum.TabIndex = 11;
            picAlbum.TabStop = false;
            picAlbum.DragDrop += picAlbum_DragDrop;
            picAlbum.DragEnter += picAlbum_DragEnter;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.ForeColor = Color.Transparent;
            lblStatus.Location = new Point(683, 374);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(0, 20);
            lblStatus.TabIndex = 12;
            // 
            // btnMute
            // 
            btnMute.Anchor = AnchorStyles.Left;
            btnMute.BackColor = Color.Transparent;
            btnMute.FlatAppearance.BorderColor = Color.White;
            btnMute.FlatAppearance.BorderSize = 0;
            btnMute.FlatStyle = FlatStyle.Flat;
            btnMute.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMute.ForeColor = Color.DarkMagenta;
            btnMute.Location = new Point(579, 272);
            btnMute.Name = "btnMute";
            btnMute.Size = new Size(56, 46);
            btnMute.TabIndex = 13;
            btnMute.Text = "🔊";
            btnMute.TextImageRelation = TextImageRelation.TextBeforeImage;
            btnMute.UseVisualStyleBackColor = false;
            btnMute.Click += btnMute_Click;
            // 
            // lblInfoCancion
            // 
            lblInfoCancion.AutoSize = true;
            lblInfoCancion.BackColor = Color.Transparent;
            lblInfoCancion.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblInfoCancion.ForeColor = SystemColors.ControlLightLight;
            lblInfoCancion.Location = new Point(304, 395);
            lblInfoCancion.Name = "lblInfoCancion";
            lblInfoCancion.Size = new Size(0, 38);
            lblInfoCancion.TabIndex = 14;
            lblInfoCancion.Click += lblInfoCancion_Click;
            // 
            // btnOpenWMP
            // 
            btnOpenWMP.Location = new Point(579, 397);
            btnOpenWMP.Name = "btnOpenWMP";
            btnOpenWMP.Size = new Size(131, 29);
            btnOpenWMP.TabIndex = 15;
            btnOpenWMP.Text = "📺OpenWMP";
            btnOpenWMP.UseVisualStyleBackColor = true;
            btnOpenWMP.Click += btnOpenWMP_Click;
            // 
            // button1
            // 
            button1.Location = new Point(579, 371);
            button1.Name = "button1";
            button1.Size = new Size(131, 29);
            button1.TabIndex = 16;
            button1.Text = "Open Folder";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnShuffle
            // 
            btnShuffle.BackColor = Color.Transparent;
            btnShuffle.FlatAppearance.BorderSize = 0;
            btnShuffle.FlatStyle = FlatStyle.Flat;
            btnShuffle.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnShuffle.ForeColor = Color.DarkMagenta;
            btnShuffle.Location = new Point(267, 269);
            btnShuffle.Name = "btnShuffle";
            btnShuffle.Size = new Size(37, 45);
            btnShuffle.TabIndex = 17;
            btnShuffle.Text = "🔀";
            btnShuffle.UseVisualStyleBackColor = false;
            btnShuffle.Click += btnShuffle_Click;
            // 
            // dgvDetalles
            // 
            dgvDetalles.BackgroundColor = Color.MistyRose;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalles.Location = new Point(641, 39);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.RowHeadersWidth = 51;
            dgvDetalles.Size = new Size(138, 224);
            dgvDetalles.TabIndex = 18;
            // 
            // MusicPlayer1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonHighlight;
            BackgroundImage = Properties.Resources.Logo_Escuela_de_Música_moderno_ilustrativo__blanco_con_negro____2_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(800, 442);
            Controls.Add(dgvDetalles);
            Controls.Add(btnShuffle);
            Controls.Add(button1);
            Controls.Add(btnOpenWMP);
            Controls.Add(lblInfoCancion);
            Controls.Add(btnMute);
            Controls.Add(lblStatus);
            Controls.Add(picAlbum);
            Controls.Add(btnRemoveSong);
            Controls.Add(btnClearList);
            Controls.Add(btnAdd);
            Controls.Add(lblTotalTime);
            Controls.Add(lblCurrentTime);
            Controls.Add(trackBarVolume);
            Controls.Add(trackBarTime);
            Controls.Add(lstPlaylist);
            Controls.Add(btnPrevious);
            Controls.Add(btnNext);
            Controls.Add(btnPlayPause);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "MusicPlayer1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            Paint += Form1_Paint;
            ((System.ComponentModel.ISupportInitialize)trackBarTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)trackBarVolume).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAlbum).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPlayPause;
        private Button btnNext;
        private Button btnPrevious;
        private ListBox lstPlaylist;
        private TrackBar trackBarTime;
        private TrackBar trackBarVolume;
        private Label lblCurrentTime;
        private Label lblTotalTime;
        private Button btnAdd;
        private System.Windows.Forms.Timer timer1;
        private Button btnClearList;
        private Button btnRemoveSong;
        private PictureBox picAlbum;
        private Label lblStatus;
        private Button btnMute;
        private Label lblInfoCancion;
        private Button btnOpenWMP;
        private Button button1;
        private Button btnShuffle;
        private DataGridView dgvDetalles;
    }
}
