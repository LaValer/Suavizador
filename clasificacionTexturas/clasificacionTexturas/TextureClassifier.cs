using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace clasificacionTexturas
{
    // ─── Enum de tipos de textura ───────────────────────────────────────
    public enum TextureType
    {
        Cesped,
        Tierra,
        Cemento,
        Asfalto,
        Desconocido
    }

    // ─── Características de textura ─────────────────────────────────────
    public class TextureFeatures
    {
        public double MediaR;
        public double MediaG;
        public double MediaB;
        public double DesviacionR;
        public double DesviacionG;
        public double DesviacionB;
        public double MediaBrillo;
        public double DesviacionBrillo;
        public double Contraste;
        public double Homogeneidad;
        public double Energia;
        public double Entropia;
        public double IndiceVegetacion;
        public double IndiceOscuridad;
        public double IndiceGrisaceo;
    }

    // ─── Resultado de clasificación ─────────────────────────────────────
    public class ClassificationResult
    {
        public TextureType Tipo;
        public double Confianza;
        public Dictionary<TextureType, double> Probabilidades;
        public TextureFeatures Caracteristicas;
        public Rectangle Region;
    }

    // ─── Extractor de características ───────────────────────────────────
    public class FeatureExtractor
    {
        public TextureFeatures Extract(Bitmap imagen, Rectangle region)
        {
            List<Color> pixeles = GetPixels(imagen, region);
            TextureFeatures f = new TextureFeatures();

            // Medias de color
            f.MediaR = pixeles.Average(p => (double)p.R);
            f.MediaG = pixeles.Average(p => (double)p.G);
            f.MediaB = pixeles.Average(p => (double)p.B);

            // Desviaciones
            f.DesviacionR = StdDev(pixeles.Select(p => (double)p.R));
            f.DesviacionG = StdDev(pixeles.Select(p => (double)p.G));
            f.DesviacionB = StdDev(pixeles.Select(p => (double)p.B));

            // Brillo
            List<double> brillo = pixeles
                .Select(p => 0.299 * p.R + 0.587 * p.G + 0.114 * p.B)
                .ToList();

            f.MediaBrillo = brillo.Average();
            f.DesviacionBrillo = StdDev(brillo);
            f.Contraste = brillo.Max() - brillo.Min();

            // GLCM simplificado
            List<int> gris = brillo.Select(b => (int)(b / 16)).ToList();
            f.Homogeneidad = ComputeHomogeneity(gris);
            f.Energia = ComputeEnergy(gris);
            f.Entropia = ComputeEntropy(gris);

            // Índices espectrales
            double sumGR = f.MediaG + f.MediaR;
            f.IndiceVegetacion = sumGR > 0
                ? (f.MediaG - f.MediaR) / sumGR : 0;

            f.IndiceOscuridad = 1.0 - (f.MediaBrillo / 255.0);

            double maxC = Math.Max(f.MediaR, Math.Max(f.MediaG, f.MediaB));
            double minC = Math.Min(f.MediaR, Math.Min(f.MediaG, f.MediaB));
            f.IndiceGrisaceo = maxC > 0 ? 1.0 - ((maxC - minC) / maxC) : 1.0;

            return f;
        }

        private List<Color> GetPixels(Bitmap bmp, Rectangle region)
        {
            List<Color> pixels = new List<Color>();
            int x1 = Math.Max(0, region.X);
            int y1 = Math.Max(0, region.Y);
            int x2 = Math.Min(bmp.Width, region.X + region.Width);
            int y2 = Math.Min(bmp.Height, region.Y + region.Height);

            for (int y = y1; y < y2; y++)
                for (int x = x1; x < x2; x++)
                    pixels.Add(bmp.GetPixel(x, y));

            return pixels.Count > 0 ? pixels : new List<Color> { Color.Gray };
        }

        private double StdDev(IEnumerable<double> values)
        {
            List<double> list = values.ToList();
            double mean = list.Average();
            return Math.Sqrt(list.Average(v => Math.Pow(v - mean, 2)));
        }

        private double ComputeHomogeneity(List<int> gris)
        {
            double h = 0; int total = 0;
            for (int i = 0; i < gris.Count - 1; i++)
            {
                h += 1.0 / (1.0 + Math.Abs(gris[i] - gris[i + 1]));
                total++;
            }
            return total > 0 ? h / total : 0;
        }

        private double ComputeEnergy(List<int> gris)
        {
            double[] hist = new double[16];
            foreach (int g in gris) hist[Math.Min(g, 15)]++;
            for (int i = 0; i < 16; i++) hist[i] /= gris.Count;
            double e = 0;
            foreach (double h in hist) e += h * h;
            return e;
        }

        private double ComputeEntropy(List<int> gris)
        {
            double[] hist = new double[16];
            foreach (int g in gris) hist[Math.Min(g, 15)]++;
            for (int i = 0; i < 16; i++) hist[i] /= gris.Count;
            double e = 0;
            foreach (double h in hist)
                if (h > 0) e -= h * Math.Log(h, 2);
            return e;
        }
    }

    // ─── Clasificador por reglas ─────────────────────────────────────────
    public class TextureRuleClassifier
    {
        public ClassificationResult Classify(TextureFeatures f, Rectangle region)
        {
            Dictionary<TextureType, double> scores = new Dictionary<TextureType, double>
            {
                { TextureType.Cesped,  ScoreCesped(f)  },
                { TextureType.Tierra,  ScoreTierra(f)  },
                { TextureType.Cemento, ScoreCemento(f) },
                { TextureType.Asfalto, ScoreAsfalto(f) }
            };

            // Softmax
            double sumExp = 0;
            foreach (double s in scores.Values)
                sumExp += Math.Exp(s * 5);

            Dictionary<TextureType, double> probs = new Dictionary<TextureType, double>();
            foreach (KeyValuePair<TextureType, double> kv in scores)
                probs[kv.Key] = Math.Exp(kv.Value * 5) / sumExp;

            TextureType mejorTipo = TextureType.Desconocido;
            double mejorProb = 0;
            foreach (KeyValuePair<TextureType, double> kv in probs)
                if (kv.Value > mejorProb) { mejorProb = kv.Value; mejorTipo = kv.Key; }

            ClassificationResult result = new ClassificationResult();
            result.Tipo = mejorProb > 0.35 ? mejorTipo : TextureType.Desconocido;
            result.Confianza = mejorProb;
            result.Probabilidades = probs;
            result.Caracteristicas = f;
            result.Region = region;
            return result;
        }

        private double ScoreCesped(TextureFeatures f)
        {
            double s = 0;
            // Verde dominante sobre rojo Y azul (incluso verde oscuro)
            if (f.MediaG > f.MediaR * 1.1 && f.MediaG > f.MediaB * 1.1) s += 0.5;
            // NDVI positivo (más verde que rojo)
            if (f.IndiceVegetacion > 0.03) s += 0.3;
            // Variación de textura (pasto tiene irregular)
            if (f.DesviacionBrillo > 5) s += 0.1;
            // Penalizar si es muy grisáceo (no es pasto)
            if (f.IndiceGrisaceo > 0.92) s -= 0.3;
            return s;
        }

        private double ScoreTierra(TextureFeatures f)
        {
            double s = 0;
            // Rojo o amarillo dominante
            if (f.MediaR > f.MediaG && f.MediaR > f.MediaB) s += 0.35;
            if (f.MediaR > f.MediaB * 1.2) s += 0.2;
            // Brillo medio
            if (f.MediaBrillo > 50 && f.MediaBrillo < 170) s += 0.2;
            // Sin verde dominante y sin gris puro
            if (f.IndiceVegetacion < 0.0 && f.IndiceGrisaceo < 0.88) s += 0.25;
            return s;
        }

        private double ScoreCemento(TextureFeatures f)
        {
            double s = 0;
            // Canales RGB muy similares entre sí (gris)
            if (f.IndiceGrisaceo > 0.88) s += 0.45;
            // Brillo medio-alto
            if (f.MediaBrillo > 110 && f.MediaBrillo < 230) s += 0.3;
            // Superficie relativamente uniforme
            if (f.DesviacionBrillo < 35) s += 0.15;
            if (f.Homogeneidad > 0.65) s += 0.1;
            return s;
        }

        private double ScoreAsfalto(TextureFeatures f)
        {
            double s = 0;
            // Muy oscuro
            if (f.MediaBrillo < 70) s += 0.35;
            if (f.IndiceOscuridad > 0.72) s += 0.3;
            // Grisáceo oscuro (no verde)
            if (f.IndiceGrisaceo > 0.82) s += 0.2;
            // Penalizar fuertemente si hay dominancia verde
            if (f.MediaG > f.MediaR * 1.08) s -= 0.5;
            if (f.IndiceVegetacion > 0.03) s -= 0.4;
            if (f.DesviacionBrillo < 40) s += 0.15;
            return s;
        }
    }

    // ─── Clasificador principal ──────────────────────────────────────────
    public class ImageTextureClassifier
    {
        private FeatureExtractor _extractor = new FeatureExtractor();
        private TextureRuleClassifier _classifier = new TextureRuleClassifier();

        public List<ClassificationResult> ClassifyImage(Bitmap imagen, int tamanoBloque = 64)
        {
            List<ClassificationResult> resultados = new List<ClassificationResult>();

            for (int y = 0; y < imagen.Height; y += tamanoBloque)
                for (int x = 0; x < imagen.Width; x += tamanoBloque)
                {
                    int w = Math.Min(tamanoBloque, imagen.Width - x);
                    int h = Math.Min(tamanoBloque, imagen.Height - y);
                    Rectangle region = new Rectangle(x, y, w, h);

                    TextureFeatures features = _extractor.Extract(imagen, region);
                    ClassificationResult res = _classifier.Classify(features, region);
                    resultados.Add(res);
                }

            return resultados;
        }

        public Bitmap GenerarMapa(Bitmap original, List<ClassificationResult> resultados)
        {
            Bitmap mapa = new Bitmap(original.Width, original.Height);
            using (Graphics g = Graphics.FromImage(mapa))
            {
                g.DrawImage(original, 0, 0);

                Dictionary<TextureType, Color> colores = new Dictionary<TextureType, Color>
                {
                    { TextureType.Cesped,      Color.FromArgb(140, 0,   180, 0)   },
                    { TextureType.Tierra,      Color.FromArgb(140, 139, 90,  43)  },
                    { TextureType.Cemento,     Color.FromArgb(140, 180, 180, 180) },
                    { TextureType.Asfalto,     Color.FromArgb(140, 40,  40,  40)  },
                    { TextureType.Desconocido, Color.FromArgb(80,  255, 0,   255) }
                };

                Dictionary<TextureType, string> etiquetas = new Dictionary<TextureType, string>
                {
                    { TextureType.Cesped,      "CESPED"  },
                    { TextureType.Tierra,      "TIERRA"  },
                    { TextureType.Cemento,     "CEMENTO" },
                    { TextureType.Asfalto,     "ASFALTO" },
                    { TextureType.Desconocido, "?"       }
                };

                Font font = new Font("Arial", 7, System.Drawing.FontStyle.Bold);

                foreach (ClassificationResult r in resultados)
                {
                    using (SolidBrush brush = new SolidBrush(colores[r.Tipo]))
                        g.FillRectangle(brush, r.Region);

                    if (r.Region.Width >= 48)
                    {
                        string label = etiquetas[r.Tipo] + "\n" +
                                       string.Format("{0:P0}", r.Confianza);
                        g.DrawString(label, font, Brushes.White,
                                     r.Region.X + 2, r.Region.Y + 2);
                    }
                }

                font.Dispose();
            }
            return mapa;
        }
    }
}