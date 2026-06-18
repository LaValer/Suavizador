using System;
using System.Drawing;
using System.Windows.Forms;

namespace suavizado
{
    // Filtro de Suavizado (Promedio 3x3) - Diseño muy distinto

    public partial class Form1 : Form
    {
        private MenuStrip menuPrincipal;
        private ToolStripMenuItem menuArchivo;
        private ToolStripMenuItem menuItemCargar;

        private Panel panelImagenes;
        private Label lblOriginal;
        private PictureBox picOriginal;
        private Label lblSuavizada;
        private PictureBox picSuavizada;

        private Panel panelBotones;
        private Button btnSuave;
        private Button btnMedio;
        private Button btnFuerte;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel statusLabel;

        private Bitmap imagenOriginal;
        private Bitmap imagenSuavizada;

        public Form1()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            this.Text = "Suavizado de Imagen 3x3";
            this.Size = new Size(520, 760);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ---------- Menu superior ----------
            menuPrincipal = new MenuStrip();
            menuArchivo = new ToolStripMenuItem("Archivo");
            menuItemCargar = new ToolStripMenuItem("Cargar imagen...");
            menuItemCargar.Click += new EventHandler(MenuItemCargar_Click);
            menuArchivo.DropDownItems.Add(menuItemCargar);
            menuPrincipal.Items.Add(menuArchivo);
            this.Controls.Add(menuPrincipal);
            this.MainMenuStrip = menuPrincipal;

            // ---------- Panel con las dos imagenes apiladas ----------
            panelImagenes = new Panel();
            panelImagenes.Location = new Point(0, 28);
            panelImagenes.Size = new Size(520, 600);
            panelImagenes.AutoScroll = true;

            lblOriginal = new Label();
            lblOriginal.Text = "Imagen original";
            lblOriginal.Location = new Point(20, 10);
            lblOriginal.Size = new Size(460, 20);
            lblOriginal.Font = new Font("Arial", 9, FontStyle.Bold);

            picOriginal = new PictureBox();
            picOriginal.Location = new Point(20, 32);
            picOriginal.Size = new Size(460, 260);
            picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            picOriginal.BorderStyle = BorderStyle.FixedSingle;
            picOriginal.BackColor = Color.WhiteSmoke;

            lblSuavizada = new Label();
            lblSuavizada.Text = "Imagen suavizada";
            lblSuavizada.Location = new Point(20, 305);
            lblSuavizada.Size = new Size(460, 20);
            lblSuavizada.Font = new Font("Arial", 9, FontStyle.Bold);

            picSuavizada = new PictureBox();
            picSuavizada.Location = new Point(20, 327);
            picSuavizada.Size = new Size(460, 260);
            picSuavizada.SizeMode = PictureBoxSizeMode.Zoom;
            picSuavizada.BorderStyle = BorderStyle.FixedSingle;
            picSuavizada.BackColor = Color.WhiteSmoke;

            panelImagenes.Controls.Add(lblOriginal);
            panelImagenes.Controls.Add(picOriginal);
            panelImagenes.Controls.Add(lblSuavizada);
            panelImagenes.Controls.Add(picSuavizada);
            this.Controls.Add(panelImagenes);

            // ---------- Panel inferior con los 3 botones de intensidad ----------
            panelBotones = new Panel();
            panelBotones.Location = new Point(0, 630);
            panelBotones.Size = new Size(520, 70);

            btnSuave = new Button();
            btnSuave.Text = "Suave";
            btnSuave.Location = new Point(20, 15);
            btnSuave.Size = new Size(140, 40);
            btnSuave.Enabled = false;
            btnSuave.Click += new EventHandler(BtnSuave_Click);

            btnMedio = new Button();
            btnMedio.Text = "Medio";
            btnMedio.Location = new Point(190, 15);
            btnMedio.Size = new Size(140, 40);
            btnMedio.Enabled = false;
            btnMedio.Click += new EventHandler(BtnMedio_Click);

            btnFuerte = new Button();
            btnFuerte.Text = "Fuerte";
            btnFuerte.Location = new Point(360, 15);
            btnFuerte.Size = new Size(140, 40);
            btnFuerte.Enabled = false;
            btnFuerte.Click += new EventHandler(BtnFuerte_Click);

            panelBotones.Controls.Add(btnSuave);
            panelBotones.Controls.Add(btnMedio);
            panelBotones.Controls.Add(btnFuerte);
            this.Controls.Add(panelBotones);

            // ---------- Barra de estado ----------
            statusStrip = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            statusLabel.Text = "Use el menu Archivo > Cargar imagen para comenzar.";
            statusStrip.Items.Add(statusLabel);
            this.Controls.Add(statusStrip);
        }

        // Cargar imagen desde el menu
        private void MenuItemCargar_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                imagenOriginal = new Bitmap(ofd.FileName);
                picOriginal.Image = (Bitmap)imagenOriginal.Clone();
                picSuavizada.Image = null;

                btnSuave.Enabled = true;
                btnMedio.Enabled = true;
                btnFuerte.Enabled = true;

                statusLabel.Text = "Imagen cargada. Elija una intensidad de suavizado.";
            }
        }

        // Cada boton aplica una cantidad fija de pasadas distinta
        private void BtnSuave_Click(object sender, EventArgs e)
        {
            AplicarSuavizadoConIntensidad(1, "Suave");
        }

        private void BtnMedio_Click(object sender, EventArgs e)
        {
            AplicarSuavizadoConIntensidad(3, "Medio");
        }

        private void BtnFuerte_Click(object sender, EventArgs e)
        {
            AplicarSuavizadoConIntensidad(6, "Fuerte");
        }

        // Aplica el filtro la cantidad de veces indicada y actualiza la vista
        private void AplicarSuavizadoConIntensidad(int pasadas, string nombreIntensidad)
        {
            if (imagenOriginal == null) return;

            Bitmap trabajo = (Bitmap)imagenOriginal.Clone();

            for (int paso = 0; paso < pasadas; paso++)
            {
                trabajo = AplicarFiltroPromedio(trabajo);
            }

            imagenSuavizada = trabajo;
            picSuavizada.Image = imagenSuavizada;

            statusLabel.Text = "Intensidad '" + nombreIntensidad + "' aplicada (" + pasadas + " pasada(s) del filtro 3x3).";
        }

        // Filtro de promedio 3x3: recorre cada pixel interior, toma sus 8
        // vecinos mas el mismo (ventana 3x3) y promedia R, G y B por separado.
        private Bitmap AplicarFiltroPromedio(Bitmap entrada)
        {
            Bitmap salida = new Bitmap(entrada.Width, entrada.Height);

            for (int i = 1; i < entrada.Width - 1; i++)
            {
                for (int j = 1; j < entrada.Height - 1; j++)
                {
                    int sumaR = 0, sumaG = 0, sumaB = 0;

                    for (int di = -1; di <= 1; di++)
                    {
                        for (int dj = -1; dj <= 1; dj++)
                        {
                            Color c = entrada.GetPixel(i + di, j + dj);
                            sumaR += c.R;
                            sumaG += c.G;
                            sumaB += c.B;
                        }
                    }

                    salida.SetPixel(i, j, Color.FromArgb(sumaR / 9, sumaG / 9, sumaB / 9));
                }
            }

            // Copiar bordes tal cual (no tienen los 8 vecinos completos)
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

       
    }
}
