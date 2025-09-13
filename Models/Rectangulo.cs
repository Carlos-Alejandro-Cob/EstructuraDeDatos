using System;

namespace EstructuraDeDatos.Models
{
    public sealed class Rectangulo : IFigura
    {
        public decimal Base { get; }
        public decimal Altura { get; }
        public string Nombre => "Rectángulo";

        public Rectangulo(decimal @base, decimal altura)
        {
            if (@base <= 0 || altura <= 0)
                throw new ArgumentOutOfRangeException("Dimensiones deben ser > 0");

            Base = @base;
            Altura = altura;
        }

        public decimal CalcularArea() => Base * Altura;

        public decimal CalcularPerimetro() => 2 * (Base + Altura);
    }
}


