using System;

namespace EstructuraDeDatos.Models
{
    public sealed class Cuadrado : IFigura
    {
        public decimal Lado { get; }
        public string Nombre => "Cuadrado";

        public Cuadrado(decimal lado)
        {
            if (lado <= 0)
                throw new ArgumentOutOfRangeException("El lado debe ser > 0");
            Lado = lado;
        }

        public decimal CalcularArea() => Lado * Lado;

        public decimal CalcularPerimetro() => 4 * Lado;
    }
}


