using System;

namespace EstructuraDeDatos.Models
{
    public sealed class Triangulo : IFigura
    {
        public decimal LadoA { get; }
        public decimal LadoB { get; }
        public decimal LadoC { get; }
        public decimal Base { get; }
        public decimal Altura { get; }
        public string Nombre => "Triángulo";

        public Triangulo(decimal ladoA, decimal ladoB, decimal ladoC, decimal @base, decimal altura)
        {
            if (ladoA <= 0 || ladoB <= 0 || ladoC <= 0 || @base <= 0 || altura <= 0)
                throw new ArgumentOutOfRangeException("Todos los valores deben ser > 0");

            // Validación desigualdad triangular
            if (ladoA + ladoB <= ladoC || ladoA + ladoC <= ladoB || ladoB + ladoC <= ladoA)
                throw new ArgumentException("No cumple desigualdad triangular");

            LadoA = ladoA;
            LadoB = ladoB;
            LadoC = ladoC;
            Base = @base;
            Altura = altura;
        }

        public decimal CalcularArea() => (Base * Altura) / 2m;

        public decimal CalcularPerimetro() => LadoA + LadoB + LadoC;
    }
}


