using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_de_Consola
{
    internal class Enciclopedia : Publicacion
    {
        public Enciclopedia(string titulo, string autor, int anioPublicacion) : base(titulo, autor, anioPublicacion)
        {
        }
    }
}
