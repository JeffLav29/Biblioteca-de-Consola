using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_de_Consola
{
    internal class Libro : Publicacion, IPrestable
    {
        public bool EstadoPrestado {  get; private set; }

        public Libro(string titulo, string autor, int anioPublicacion) : base(titulo, autor, anioPublicacion)
        {
            EstadoPrestado = false;
        }

        public void Devolver()
        {
            if (!EstadoPrestado)
            {
                Console.WriteLine($"\nEl libro '{Titulo}' ya estaba en la biblioteca");
            }
            else
            {
                EstadoPrestado = false;
                Console.WriteLine($"\nSe devolvio el libro '{Titulo}'.");
            }
        }

        public void Prestar()
        {
            if (EstadoPrestado)
            {
                Console.WriteLine($"\nEl libro '{Titulo}' ya esta prestado. No se puede prestar");
            }
            else
            {
                EstadoPrestado = true;
                Console.WriteLine($"\nSe ha prestado el libro '{Titulo}'.");
            }
        }
    }
}
