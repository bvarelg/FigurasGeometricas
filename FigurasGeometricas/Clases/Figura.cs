using System.Drawing;

namespace FigurasGeometricas.Clases
{
    public abstract class Figura
    {
        // Atributos
        public int PosicionX { get; set; }
        public int PosicionY { get; set; }
        // Constructor
        public Figura(int x, int y)
        {
            this.PosicionX = x;
            this.PosicionY = y;
        }
        // Métodos abstractos
        public abstract double CalcularArea();
        public abstract double CalcularPerimetro();
        public abstract void Dibujar(Graphics g);
    }
}
