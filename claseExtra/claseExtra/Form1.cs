using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace claseExtra
{
    public partial class Form1 : Form
    {
        Bitmap bmp; // Variable para la imagen original
        int colorR, colorG, colorB; // Para un solo píxel
        int sR, sG, sB; // Para el promedio de texturas

        public Form1()
        {
            InitializeComponent();
        }

        // 1. BOTÓN PARA CARGAR IMAGEN
        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.Filter = "Archivos JPG|*.jpg|Archivos PNG|*.png";
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                bmp = new Bitmap(openFileDialog1.FileName);
                pictureBox1.Image = bmp;
                textBox1.Text = bmp.Height.ToString();
                textBox2.Text = bmp.Width.ToString();
            }
        }

        // 2. CLICK EN LA IMAGEN PARA CAPTURAR COLOR/TEXTURA
        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            int x = e.X;
            int y = e.Y;

            // Validar que no se salga de los bordes al tomar la muestra de 10x10
            if (x + 10 > bmp.Width || y + 10 > bmp.Height) return;

            int sumR = 0, sumG = 0, sumB = 0;
            for (int i = x; i < x + 10; i++)
            {
                for (int j = y; j < y + 10; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    sumR += c.R;
                    sumG += c.G;
                    sumB += c.B;
                }
            }

            sR = sumR / 100;
            sG = sumG / 100;
            sB = sumB / 100;

            // Guardamos también para el reconocimiento de un solo pixel (botón 4)
            colorR = sR; colorG = sG; colorB = sB;

            textBox3.Text = sR.ToString();
            textBox4.Text = sG.ToString();
            textBox5.Text = sB.ToString();
        }

        // 3. BOTÓN MAPA AZUL
        private void button2_Click(object sender, EventArgs e)
        {
            Bitmap bmp2 = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    bmp2.SetPixel(i, j, Color.FromArgb(0, 0, c.B));
                }
            }
            pictureBox2.Image = bmp2;
        }

        // 4. BOTÓN ESCALA DE GRISES
        private void button3_Click(object sender, EventArgs e)
        {
            Bitmap bmp2 = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    int gris = (c.R + c.G + c.B) / 3;
                    bmp2.SetPixel(i, j, Color.FromArgb(gris, gris, gris));
                }
            }
            pictureBox2.Image = bmp2;
        }

        // 5. BOTÓN RECONOCIMIENTO DE PÍXELES (POR RANGO)
        private void button4_Click(object sender, EventArgs e)
        {
            Bitmap bmp2 = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width; i++)
            {
                for (int j = 0; j < bmp.Height; j++)
                {
                    Color c = bmp.GetPixel(i, j);
                    if ((c.R > colorR - 100 && c.R < colorR + 100) &&
                        (c.G > colorG - 100 && c.G < colorG + 100) &&
                        (c.B > colorB - 100 && c.B < colorB + 100))
                    {
                        bmp2.SetPixel(i, j, Color.Black);
                    }
                    else
                    {
                        bmp2.SetPixel(i, j, Color.FromArgb(c.R, c.G, c.B));
                    }
                }
            }
            pictureBox2.Image = bmp2;
        }

        // 6. BOTÓN RECONOCIMIENTO POR TEXTURA (BLOQUES 10x10)
        private void button5_Click(object sender, EventArgs e)
        {
            Bitmap bmp2 = new Bitmap(bmp.Width, bmp.Height);
            for (int i = 0; i < bmp.Width - 10; i += 10)
            {
                for (int j = 0; j < bmp.Height - 10; j += 10)
                {
                    int stR = 0, stG = 0, stB = 0;
                    for (int m = i; m < i + 10; m++)
                    {
                        for (int n = j; n < j + 10; n++)
                        {
                            Color c = bmp.GetPixel(m, n);
                            stR += c.R; stG += c.G; stB += c.B;
                        }
                    }
                    stR /= 100; stG /= 100; stB /= 100;

                    bool esParecido = (stR > sR - 100 && stR < sR + 100) &&
                                      (stG > sG - 100 && stG < sG + 100) &&
                                      (stB > sB - 100 && stB < sB + 100);

                    for (int m = i; m < i + 10; m++)
                    {
                        for (int n = j; n < j + 10; n++)
                        {
                            if (esParecido)
                                bmp2.SetPixel(m, n, Color.Black);
                            else
                            {
                                Color original = bmp.GetPixel(m, n);
                                bmp2.SetPixel(m, n, original);
                            }
                        }
                    }
                }
            }
            pictureBox2.Image = bmp2;
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void Form1_SizeChanged(object sender, EventArgs e) { }
    }
}