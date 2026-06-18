using System;
using System.Drawing;
using System.Windows.Forms;

namespace b_suavizado
{
    public class Form1 : Form
    {
        private Button btnCargar;
        private Button btnSuavizar;
        private PictureBox picOriginal;
        private PictureBox picSuavizada;
        private Label lblInfo;
        private NumericUpDown numIteraciones; // Control para número de pasadas
        private Label lblIteraciones;

        private Bitmap imagenOriginal;
        private Bitmap imagenSuavizada;

        public Form1()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Filtro de Suavizado (Promedio 3x3) - Múltiples pasadas";
            this.Size = new Size(920, 560);
            this.StartPosition = FormStartPosition.CenterScreen;

            // PictureBoxes
            picOriginal = new PictureBox() { Location = new Point(12, 12), Size = new Size(420, 420), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.LightGray };
            picSuavizada = new PictureBox() { Location = new Point(450, 12), Size = new Size(420, 420), SizeMode = PictureBoxSizeMode.Zoom, BorderStyle = BorderStyle.FixedSingle, BackColor = Color.LightGray };

            // Botones
            btnCargar = new Button() { Text = "Cargar Imagen", Location = new Point(12, 445), Size = new Size(120, 30) };
            btnCargar.Click += BtnCargar_Click;

            btnSuavizar = new Button() { Text = "Aplicar Suavizado", Location = new Point(150, 445), Size = new Size(150, 30) };
            btnSuavizar.Click += BtnSuavizar_Click;
            btnSuavizar.Enabled = false;

            // Control numérico para iteraciones
            lblIteraciones = new Label() { Text = "Pasadas:", Location = new Point(320, 450), Size = new Size(60, 25) };
            numIteraciones = new NumericUpDown() { Location = new Point(380, 448), Size = new Size(50, 25), Minimum = 1, Maximum = 10, Value = 1, Increment = 1 };

            // Etiqueta informativa
            lblInfo = new Label() { Location = new Point(12, 485), Size = new Size(850, 40), Text = "Cargue una imagen. Seleccione cuántas veces aplicar el filtro. Mientras más pasadas, más suavizado." };

            // Agregar controles
            this.Controls.Add(picOriginal);
            this.Controls.Add(picSuavizada);
            this.Controls.Add(btnCargar);
            this.Controls.Add(btnSuavizar);
            this.Controls.Add(lblIteraciones);
            this.Controls.Add(numIteraciones);
            this.Controls.Add(lblInfo);
        }

        private void BtnCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imágenes|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(ofd.FileName);
                picOriginal.Image = (Bitmap)imagenOriginal.Clone();
                btnSuavizar.Enabled = true;
                picSuavizada.Image = null;
                lblInfo.Text = "Imagen cargada. Seleccione el número de pasadas y presione 'Aplicar Suavizado'.";
            }
        }

        private void BtnSuavizar_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null) return;

            int iteraciones = (int)numIteraciones.Value;
            // Empezamos con una copia de la original
            Bitmap trabajo = (Bitmap)imagenOriginal.Clone();

            for (int paso = 0; paso < iteraciones; paso++)
            {
                trabajo = AplicarFiltroPromedio(trabajo);
            }

            imagenSuavizada = trabajo;
            picSuavizada.Image = imagenSuavizada;
            lblInfo.Text = $"Filtro aplicado {iteraciones} veces. Se nota más suavizado con múltiples pasadas.";
        }

        private Bitmap AplicarFiltroPromedio(Bitmap entrada)
        {
            Bitmap salida = new Bitmap(entrada.Width, entrada.Height);

            // Procesar píxeles interiores (con ventana completa 3x3)
            for (int i = 1; i < entrada.Width - 1; i++)
            {
                for (int j = 1; j < entrada.Height - 1; j++)
                {
                    int sumaR = 0, sumaG = 0, sumaB = 0;

                    for (int di = -1; di <= 1; di++)
                        for (int dj = -1; dj <= 1; dj++)
                        {
                            Color c = entrada.GetPixel(i + di, j + dj);
                            sumaR += c.R;
                            sumaG += c.G;
                            sumaB += c.B;
                        }

                    salida.SetPixel(i, j, Color.FromArgb(sumaR / 9, sumaG / 9, sumaB / 9));
                }
            }

            // Copiar bordes
            for (int i = 0; i < entrada.Width; i++)
            {
                salida.SetPixel(i, 0, entrada.GetPixel(i, 0));
                salida.SetPixel(i, entrada.Height - 1, entrada.GetPixel(i, entrada.Height - 1));
            }
            for (int j = 0; j < entrada.Height; j++)
            {
                salida.SetPixel(0, j, entrada.GetPixel(0, j));
                salida.SetPixel(entrada.Width - 1, j, entrada.GetPixel(entrada.Width - 1, j));
            }

            return salida;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (imagenOriginal != null) imagenOriginal.Dispose();
                if (imagenSuavizada != null) imagenSuavizada.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}