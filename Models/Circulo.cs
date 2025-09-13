using System;

namespace EstructuraDeDatos.Models
{
    public sealed class Circulo : IFigura
    {
        public decimal Radio { get; }
        public string Nombre => "Círculo";

        public Circulo(decimal radio)
        {
            if (radio <= 0)
                throw new ArgumentOutOfRangeException("El radio debe ser > 0");
            Radio = radio;
        }

        public decimal CalcularArea() => (decimal)Math.PI * Radio * Radio;

        public decimal CalcularPerimetro() => 2m * (decimal)Math.PI * Radio;
    }
}


