using System;
using System.Collections.Generic;
using System.Text;

namespace Biblioteca_de_Consola
{
    internal interface IPrestable
    {
        bool EstadoPrestado {  get; }
        void Prestar();
        void Devolver();
    }
}
