using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MusicPlayer
{
    internal class VectorManager
    {   //asignamos una constante para el tamaño del vector
        const int DEFAULT_SIZE = 100;
        //variable de instancia
        private int[] vector;

        //propiedad para acceder al vector
        public int[] Vector
        { get { return Vector; } }

        //constructor
        public VectorManager(int size)
        {
            vector = new int[size];
        }
        public VectorManager()
        {
            vector = new int[DEFAULT_SIZE];
        }

        //método para llenar el arreglo con números en orden del 1 al tamaño del arreglo
        public void Fill()
        {
            for (int i = 0; i < vector.Length; i++)
            {
                vector[i] = i + 1;
            }
        }
        //método para desordenar el arreglo
        public void Mix()
        {
            Random rand = new Random();
            for (int i = 0; i < vector.Length; i++)
            {
                int randomIndex = rand.Next(vector.Length);
                //intercambiamos el elemento actual con el elemento en el índice aleatorio
                int temp = vector[i];
                vector[i] = vector[randomIndex];
                vector[randomIndex] = temp;
            }
            //generar un nuevo vector en caso de que el usuario quiera cambiar el tamaño del vector

        }
    }
}

