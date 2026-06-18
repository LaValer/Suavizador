using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace clasificacionTexturas
{
    public partial class Form1 : Form
    {
        private Bitmap _imagenOriginal;
        private ImageTextureClassifier _clasificador = new ImageTextureClassifier();

        public Form1()
        {
            InitializeComponent();

            picOriginal.SizeMode = PictureBoxSizeMode.Zoom;
            picOriginal.BorderStyle = BorderStyle.FixedSingle;

            btnCargar.Text = "Cargar Imagen";
            btnClasificar.Text = "Clasificar";
            btnClasificar.Enabled = false;
        }

        // ── Botón 1: Cargar imagen ──────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Seleccionar imagen";
            dlg.Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp";

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                if (_imagenOriginal != null)
                    _imagenOriginal.Dispose();

                _imagenOriginal = new Bitmap(dlg.FileName);
                picOriginal.Image = _imagenOriginal;
                btnClasificar.Enabled = true;

                MessageBox.Show(
                    "Imagen cargada correctamente.\nTamaño: "
                    + _imagenOriginal.Width + "x" + _imagenOriginal.Height + " px",
                    "Listo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            dlg.Dispose();
        }

        // ── Botón 2: Clasificar ─────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            if (_imagenOriginal == null) return;

            btnClasificar.Enabled = false;
            btnClasificar.Text = "Clasificando...";
            Application.DoEvents();

            try
            {
                int bloque = Math.Max(32, Math.Min(_imagenOriginal.Width, _imagenOriginal.Height) / 10);

                List<ClassificationResult> resultados =
                    _clasificador.ClassifyImage(_imagenOriginal, bloque);

                Bitmap mapa = _clasificador.GenerarMapa(_imagenOriginal, resultados);
                picOriginal.Image = mapa;

                MessageBox.Show(
                    GenerarResumen(resultados),
                    "Resultado de Clasificación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnClasificar.Enabled = true;
                btnClasificar.Text = "Clasificar";
            }
        }

        // ── Resumen ─────────────────────────────────────────
        private string GenerarResumen(List<ClassificationResult> resultados)
        {
            int total = resultados.Count;
            var grupos = resultados
                .GroupBy(r => r.Tipo)
                .OrderByDescending(g => g.Count());

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("RESULTADO DE CLASIFICACION");
            sb.AppendLine(new string('-', 35));
            sb.AppendLine("Bloques analizados: " + total);
            sb.AppendLine();

            foreach (var g in grupos)
            {
                double pct = 100.0 * g.Count() / total;
                double conf = g.Average(r => r.Confianza);
                sb.AppendLine(string.Format("  {0,-12} {1,5:F1}%  (conf. {2:P0})",
                    g.Key, pct, conf));
            }

            sb.AppendLine(new string('-', 35));
            sb.AppendLine("Clase dominante: " + grupos.First().Key);
            return sb.ToString();
        }

        private void picOriginal_Click(object sender, EventArgs e) { }
    }
}