using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_de_Consola
{
    internal abstract class Publicacion
    {
        public int Id {  get; set; }
        public string Titulo {  get; set; }
        public string Autor {  get; set; }
        public int AnioPublicacion {  get; set; }

        protected Publicacion() { }

        public Publicacion(string titulo, string autor, int anioPublicacion)
        {
            Titulo = titulo;
            Autor = autor;
            AnioPublicacion = anioPublicacion;
        }

        public void MostrarInformacion()
        {
            Console.WriteLine(
                $"Título: {Titulo}\n" +
                $"Autor : {Autor}\n" +
                $"Año   : {AnioPublicacion}\n" +
                "------------------------------"
            );
        }
    }
}
