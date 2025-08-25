using System;
using System.Drawing;

namespace FigurasGeometricas.Clases
{
    public class Circulo : Figura
    {
        public double Radio { get; set; }
        public Circulo(int x, int y, double radio) : base(x, y)
        {
            this.Radio = radio;
        }
        public override double CalcularArea() => Math.PI * Math.Pow(this.Radio, 2);
        public override double CalcularPerimetro() => 2 * Math.PI * this.Radio;

        public override void Dibujar(Graphics g)
        {
            using (Pen lapiz = new Pen(Color.Blue, 2))
            {
                // Dibujar centrando el círculo correctamente
                float x = (float)(PosicionX - Radio);
                float y = (float)(PosicionY - Radio);
                float diametro = (float)(Radio * 2);

                g.DrawEllipse(lapiz, x, y, diametro, diametro);
            }
        }

    }
}
