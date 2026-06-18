using System;
using System.Drawing;
using System.Windows.Forms;

namespace a_clasificacion
{
    // clasificacion de texturas, van aprendiendo, los calcula
    public partial class Form1 : Form
    {
        // Controles
        private Button buttonCargar;
        private ComboBox comboTextura;
        private Button buttonAprender;
        private PictureBox pictureBox1;
        private ListBox listBoxHistorial;
        private Label labelResultado;
        private Label labelInstrucciones;

        // Variables para procesamiento (misma logica que el original)
        private Bitmap imagenOriginal;
        private int tamBloque = 20;
        private double[,] texturas = new double[4, 6];
        private bool[] texturaAprendida = new bool[4];
        private string[] nombresTextura = { "Cesped", "Tierra", "Cemento", "Asfalto" };
        private bool modoAprendizaje = false;

        public Form1()
        {
            InicializarComponentesManual();
        }

        private void InicializarComponentesManual()
        {
            this.Text = "Clasificador de Texturas - Interfaz Simple";
            this.Size = new Size(620, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Panel superior: instrucciones
            labelInstrucciones = new Label();
            labelInstrucciones.Location = new Point(12, 12);
            labelInstrucciones.Size = new Size(580, 20);
            labelInstrucciones.Text = "1) Carga una imagen   2) Elige textura   3) Aprender   4) Clic para clasificar";
            labelInstrucciones.Font = new Font("Arial", 9, FontStyle.Italic);

            // PictureBox
            pictureBox1 = new PictureBox();
            pictureBox1.Location = new Point(12, 40);
            pictureBox1.Size = new Size(440, 380);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.BackColor = Color.LightGray;
            pictureBox1.MouseClick += new MouseEventHandler(pictureBox1_MouseClick);

            // Boton cargar imagen
            buttonCargar = new Button();
            buttonCargar.Text = "Cargar Imagen";
            buttonCargar.Location = new Point(462, 40);
            buttonCargar.Size = new Size(140, 30);
            buttonCargar.Click += new EventHandler(buttonCargar_Click);

            // ComboBox para elegir textura a aprender
            comboTextura = new ComboBox();
            comboTextura.Location = new Point(462, 90);
            comboTextura.Size = new Size(140, 25);
            comboTextura.DropDownStyle = ComboBoxStyle.DropDownList;
            comboTextura.Items.AddRange(nombresTextura);
            comboTextura.SelectedIndex = 0;

            // Boton unico para aprender la textura seleccionada en el combo
            buttonAprender = new Button();
            buttonAprender.Text = "Aprender";
            buttonAprender.Location = new Point(462, 122);
            buttonAprender.Size = new Size(140, 30);
            buttonAprender.Click += new EventHandler(buttonAprender_Click);

            // Label de resultado
            labelResultado = new Label();
            labelResultado.Location = new Point(462, 165);
            labelResultado.Size = new Size(140, 50);
            labelResultado.Font = new Font("Arial", 9, FontStyle.Bold);
            labelResultado.BackColor = Color.LightYellow;
            labelResultado.BorderStyle = BorderStyle.FixedSingle;
            labelResultado.Text = "Resultado: --";

            // ListBox con el historial de clasificaciones
            listBoxHistorial = new ListBox();
            listBoxHistorial.Location = new Point(462, 225);
            listBoxHistorial.Size = new Size(140, 195);

            // Agregar controles
            this.Controls.Add(labelInstrucciones);
            this.Controls.Add(pictureBox1);
            this.Controls.Add(buttonCargar);
            this.Controls.Add(comboTextura);
            this.Controls.Add(buttonAprender);
            this.Controls.Add(labelResultado);
            this.Controls.Add(listBoxHistorial);
        }

        // Cargar imagen
        private void buttonCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(ofd.FileName);
                pictureBox1.Image = (Bitmap)imagenOriginal.Clone();
                labelResultado.Text = "Resultado: --";
                listBoxHistorial.Items.Clear();
                listBoxHistorial.Items.Add("Imagen cargada.");
            }
        }

        // Activa el modo aprendizaje para la textura elegida en el ComboBox
        private void buttonAprender_Click(object sender, EventArgs e)
        {
            if (imagenOriginal == null)
            {
                MessageBox.Show("Primero carga una imagen.");
                return;
            }
            modoAprendizaje = true;
            string textura = comboTextura.SelectedItem.ToString();
            listBoxHistorial.Items.Add("Modo aprendizaje: clic en zona de " + textura);
        }

        // Evento del clic en el PictureBox (con escalado de coordenadas)
        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            if (imagenOriginal == null) return;

            int imgWidth = imagenOriginal.Width;
            int imgHeight = imagenOriginal.Height;
            int pBoxWidth = pictureBox1.Width;
            int pBoxHeight = pictureBox1.Height;

            float ratioX = (float)pBoxWidth / imgWidth;
            float ratioY = (float)pBoxHeight / imgHeight;
            float ratio = Math.Min(ratioX, ratioY);

            int actualWidth = (int)(imgWidth * ratio);
            int actualHeight = (int)(imgHeight * ratio);

            int imageX = (int)((e.X - (pBoxWidth - actualWidth) / 2) / ratio);
            int imageY = (int)((e.Y - (pBoxHeight - actualHeight) / 2) / ratio);

            if (imageX < 0 || imageX >= imgWidth || imageY < 0 || imageY >= imgHeight)
                return;

            if (modoAprendizaje)
            {
                AprenderTexturaDesdeClic(imageX, imageY);
                return;
            }

            ClasificarPunto(imageX, imageY);
        }

        // Aprende la textura seleccionada en el ComboBox a partir del punto clicado
        private void AprenderTexturaDesdeClic(int x, int y)
        {
            int idx = comboTextura.SelectedIndex;

            int mitad = tamBloque / 2;
            int x0 = Math.Max(0, x - mitad);
            int y0 = Math.Max(0, y - mitad);
            int x1 = Math.Min(imagenOriginal.Width - 1, x + mitad);
            int y1 = Math.Min(imagenOriginal.Height - 1, y + mitad);
            int total = (x1 - x0 + 1) * (y1 - y0 + 1);

            double sumaR = 0, sumaG = 0, sumaB = 0;
            double sumaCuadR = 0, sumaCuadG = 0, sumaCuadB = 0;

            for (int i = x0; i <= x1; i++)
                for (int j = y0; j <= y1; j++)
                {
                    Color c = imagenOriginal.GetPixel(i, j);
                    sumaR += c.R; sumaG += c.G; sumaB += c.B;
                    sumaCuadR += c.R * c.R; sumaCuadG += c.G * c.G; sumaCuadB += c.B * c.B;
                }

            double promR = sumaR / total, promG = sumaG / total, promB = sumaB / total;
            double varR = Math.Max(0, (sumaCuadR / total) - (promR * promR));
            double varG = Math.Max(0, (sumaCuadG / total) - (promG * promG));
            double varB = Math.Max(0, (sumaCuadB / total) - (promB * promB));
            double stdR = Math.Sqrt(varR), stdG = Math.Sqrt(varG), stdB = Math.Sqrt(varB);

            texturas[idx, 0] = promR;
            texturas[idx, 1] = promG;
            texturas[idx, 2] = promB;
            texturas[idx, 3] = stdR;
            texturas[idx, 4] = stdG;
            texturas[idx, 5] = stdB;
            texturaAprendida[idx] = true;

            listBoxHistorial.Items.Add(nombresTextura[idx] + " aprendida OK");
            labelResultado.Text = "Aprendida: " + nombresTextura[idx];
            modoAprendizaje = false;
        }

        // Clasifica el punto mapeado (misma logica que el original: distancia euclidiana)
        private void ClasificarPunto(int x, int y)
        {
            int aprendidas = 0;
            for (int i = 0; i < 4; i++) if (texturaAprendida[i]) aprendidas++;
            if (aprendidas == 0)
            {
                labelResultado.Text = "Resultado: aprende una textura primero.";
                return;
            }

            int mitad = tamBloque / 2;
            int x0 = Math.Max(0, x - mitad);
            int y0 = Math.Max(0, y - mitad);
            int x1 = Math.Min(imagenOriginal.Width - 1, x + mitad);
            int y1 = Math.Min(imagenOriginal.Height - 1, y + mitad);
            int total = (x1 - x0 + 1) * (y1 - y0 + 1);

            double sumaR = 0, sumaG = 0, sumaB = 0;
            double sumaCuadR = 0, sumaCuadG = 0, sumaCuadB = 0;

            for (int i = x0; i <= x1; i++)
                for (int j = y0; j <= y1; j++)
                {
                    Color c = imagenOriginal.GetPixel(i, j);
                    sumaR += c.R; sumaG += c.G; sumaB += c.B;
                    sumaCuadR += c.R * c.R; sumaCuadG += c.G * c.G; sumaCuadB += c.B * c.B;
                }

            double promR = sumaR / total, promG = sumaG / total, promB = sumaB / total;
            double varR = Math.Max(0, (sumaCuadR / total) - (promR * promR));
            double varG = Math.Max(0, (sumaCuadG / total) - (promG * promG));
            double varB = Math.Max(0, (sumaCuadB / total) - (promB * promB));
            double[] vectorPunto = { promR, promG, promB, Math.Sqrt(varR), Math.Sqrt(varG), Math.Sqrt(varB) };

            int mejor = -1;
            double mejorDist = double.MaxValue;
            for (int t = 0; t < 4; t++)
            {
                if (texturaAprendida[t])
                {
                    double[] vtext = { texturas[t, 0], texturas[t, 1], texturas[t, 2], texturas[t, 3], texturas[t, 4], texturas[t, 5] };
                    double d = DistanciaEuclidiana(vectorPunto, vtext);
                    if (d < mejorDist)
                    {
                        mejorDist = d;
                        mejor = t;
                    }
                }
            }

            if (mejor != -1)
            {
                labelResultado.Text = "Resultado: " + nombresTextura[mejor];
                listBoxHistorial.Items.Add("(" + x + "," + y + ") -> " + nombresTextura[mejor] + " [d=" + mejorDist.ToString("F1") + "]");
            }
            else
            {
                labelResultado.Text = "Resultado: no se pudo clasificar";
            }
        }

        private double DistanciaEuclidiana(double[] v1, double[] v2)
        {
            double suma = 0;
            for (int i = 0; i < v1.Length; i++)
            {
                double d = v1[i] - v2[i];
                suma += d * d;
            }
            return Math.Sqrt(suma);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new System.Drawing.Size(620, 520);
            this.Name = "Form1";
            this.ResumeLayout(false);
        }
    }
}
