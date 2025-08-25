using System.Drawing;


namespace FigurasGeometricas.Clases
{
    public class Rectangulo : Figura
    {
        public double Ancho { get; set; }
        public double Alto { get; set; }
        public Rectangulo(int x, int y, double ancho, double alto) : base(x, y)
        {
            this.Ancho = ancho;
            this.Alto = alto;
        }
        public override double CalcularArea() => this.Ancho * this.Alto;
        public override double CalcularPerimetro() => 2 * (this.Ancho + this.Alto);
        public override void Dibujar(Graphics g)
        {
            using (Pen lapiz = new Pen(Color.Red, 2))
            {
                // Calcular coordenadas para centrar el rectángulo
                float x = (float)(PosicionX - Ancho / 2);
                float y = (float)(PosicionY - Alto / 2);

                g.DrawRectangle(lapiz, x, y, (float)Ancho, (float)Alto);
            }
        }

    }


}
