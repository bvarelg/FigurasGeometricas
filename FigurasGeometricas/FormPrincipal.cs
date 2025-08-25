using FigurasGeometricas.Clases;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace FigurasGeometricas
{
    public partial class FormPrincipal : Form
    {
        private Figura figuraActual;
        public FormPrincipal()
        {
            InitializeComponent();
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            //Agregando las opciones al ComboBox
            cmbFiguras.Items.AddRange(new string[] { "Círculo", "Rectángulo", "Triángulo" });
            cmbFiguras.SelectedIndex = 0; // Selecciona la primera opción por defecto
        }

        // Ocultar o mostrar los TextBox según la figura seleccionada
        private void cmbFiguras_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblValor1.Text = "Radio:";
            lblValor2.Text = "Ancho:";
            lblValor3.Text = "Alto:";
            txtValor1.Visible = true;
            lblValor1.Visible = true;
            txtValor2.Visible = false;
            lblValor2.Visible = false;
            txtValor3.Visible = false;
            lblValor3.Visible = false;
            switch (cmbFiguras.SelectedItem.ToString())
            {
                case "Círculo":
                    lblValor1.Text = "Radio:";
                    break;
                case "Rectángulo":
                    lblValor1.Text = "Ancho:";
                    lblValor2.Text = "Alto:";
                    txtValor2.Visible = true;
                    lblValor2.Visible = true;
                    break;
                case "Triángulo":
                    lblValor1.Text = "Lado A:";
                    lblValor2.Text = "Lado B:";
                    lblValor3.Text = "Lado C:";
                    txtValor2.Visible = true;
                    lblValor2.Visible = true;
                    txtValor3.Visible = true;
                    lblValor3.Visible = true;
                    break;
            }
            // Limpiar los TextBox
            txtValor1.Clear();
        }

        private void btn_Dibujar_Click(object sender, EventArgs e)
        {
            try
            {
                using (Graphics g = pictureBoxDibujo.CreateGraphics())
                {
                    // Limpiar el área de dibujo
                    g.Clear(pictureBoxDibujo.BackColor);

                    // Centro del PictureBox
                    int centroX = pictureBoxDibujo.Width / 2;
                    int centroY = pictureBoxDibujo.Height / 2;

                    // Leer valores
                    double radio = 0, ancho = 0, alto = 0, ladoA = 0, ladoB = 0, ladoC = 0;
                    string figura = cmbFiguras.SelectedItem.ToString();

                    // Crear figura según selección
                    switch (figura)
                    {
                        case "Círculo":
                            radio = double.Parse(txtValor1.Text);
                            radio = AjustarTamano(radio, pictureBoxDibujo.Width, pictureBoxDibujo.Height);
                            figuraActual = new Circulo(centroX, centroY, radio);
                            break;

                        case "Rectángulo":
                            ancho = double.Parse(txtValor1.Text);
                            alto = double.Parse(txtValor2.Text);

                            // Ajustamos tamaño proporcional si excede el área
                            double factorEscalaRect = CalcularFactorEscala(ancho, alto, pictureBoxDibujo.Width, pictureBoxDibujo.Height);
                            ancho *= factorEscalaRect;
                            alto *= factorEscalaRect;

                            figuraActual = new Rectangulo(centroX, centroY, ancho, alto);
                            break;

                        case "Triángulo":
                            ladoA = double.Parse(txtValor1.Text);
                            ladoB = double.Parse(txtValor2.Text);
                            ladoC = double.Parse(txtValor3.Text);

                            // Para el triángulo ajustamos el tamaño máximo posible
                            double maxLado = Math.Max(ladoA, Math.Max(ladoB, ladoC));
                            double factorEscalaTri = AjustarTamano(maxLado, pictureBoxDibujo.Width, pictureBoxDibujo.Height) / maxLado;

                            ladoA *= factorEscalaTri;
                            ladoB *= factorEscalaTri;
                            ladoC *= factorEscalaTri;

                            figuraActual = new Triangulo(centroX, centroY + 50, ladoA, ladoB, ladoC);
                            break;
                    }

                    // Dibujar la figura
                    figuraActual.Dibujar(g);

                    // Mostrar resultados
                    lblResultados.Text = $"Área: {figuraActual.CalcularArea():F2}, Perímetro: {figuraActual.CalcularPerimetro():F2}";
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos.", "Error de formato", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocurrió un error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Limpiando el área de dibujo

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar área de dibujo
            pictureBoxDibujo.Refresh();

            // Limpiar los TextBox
            txtValor1.Text = txtValor2.Text = txtValor3.Text = string.Empty;

            // Reiniciar resultados
            lblResultados.Text = "Área: 0 | Perímetro: 0";
        }

        // Ajusta un tamaño único (como el radio del círculo)
        private double AjustarTamano(double valor, int anchoMax, int altoMax)
        {
            double maxTamano = Math.Min(anchoMax, altoMax) * 0.4; // margen de 20% alrededor
            return valor > maxTamano ? maxTamano : valor;
        }

        // Calcula un factor de escala para figuras rectangulares
        private double CalcularFactorEscala(double ancho, double alto, int anchoMax, int altoMax)
        {
            double maxAncho = anchoMax * 0.7;
            double maxAlto = altoMax * 0.7;
            double factorAncho = maxAncho / ancho;
            double factorAlto = maxAlto / alto;

            return Math.Min(1, Math.Min(factorAncho, factorAlto));
        }


    }
}
