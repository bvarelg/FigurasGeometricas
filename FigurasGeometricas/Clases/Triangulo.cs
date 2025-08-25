using System;
using System.Drawing;

namespace FigurasGeometricas.Clases
{
    public class Triangulo : Figura
    {
        public double LadoA { get; set; }
        public double LadoB { get; set; }
        public double LadoC { get; set; }
        public Triangulo(int x, int y, double ladoA, double ladoB, double ladoC) : base(x, y)
        {
            this.LadoA = ladoA;
            this.LadoB = ladoB;
            this.LadoC = ladoC;
        }
        public override double CalcularArea()
        {
            double s = (LadoA + LadoB + LadoC) / 2;
            return Math.Sqrt(s * (s - LadoA) * (s - LadoB) * (s - LadoC));
        }
        public override double CalcularPerimetro() => LadoA + LadoB + LadoC;
        public override void Dibujar(Graphics g)
        {
            Pen lapiz = new Pen(Color.Green, 2);

            // Calcular la altura del triángulo
            float altura = (float)Math.Sqrt(Math.Pow(LadoB, 2) - Math.Pow((LadoA / 2), 2));

            // Ajustar puntos: dibujamos con base horizontal y vértice arriba
            PointF p1 = new PointF(PosicionX - (float)(LadoA / 2), PosicionY);            // Base izquierda
            PointF p2 = new PointF(PosicionX + (float)(LadoA / 2), PosicionY);            // Base derecha
            PointF p3 = new PointF(PosicionX, PosicionY - altura);                        // Vértice superior

            g.DrawPolygon(lapiz, new PointF[] { p1, p2, p3 });
        }


    }
}
