namespace EstructuraDeDatos.Models
{
    public interface IFigura
    {
        decimal CalcularArea();
        decimal CalcularPerimetro();
        string Nombre { get; }
    }
}


