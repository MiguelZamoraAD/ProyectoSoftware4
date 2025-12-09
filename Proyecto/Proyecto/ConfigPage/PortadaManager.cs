using PdfiumViewer;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

namespace Proyecto
{
    public static class PortadaManager
    {
        /// <summary>
        /// Extrae la primera página de un PDF y la guarda como imagen de portada
        /// </summary>
        /// <param name="rutaPdf">Ruta del archivo PDF</param>
        /// <param name="rutaSalida">Ruta donde guardar la imagen</param>
        /// <param name="ancho">Ancho máximo de la imagen (opcional)</param>
        /// <returns>True si se extrajo correctamente</returns>
        public static bool ExtraerPortada(string rutaPdf, string rutaSalida, int ancho = 300)
        {
            try
            {
                if (!File.Exists(rutaPdf))
                    return false;

                // Cargar el documento PDF
                using (var document = PdfDocument.Load(rutaPdf))
                {
                    if (document.PageCount == 0)
                        return false;

                    // Renderizar la primera página
                    using (var image = document.Render(0, ancho, ancho * 1400 / 1000, false))
                    {
                        // Asegurar que el directorio existe
                        string directorio = Path.GetDirectoryName(rutaSalida);
                        if (!Directory.Exists(directorio))
                            Directory.CreateDirectory(directorio);

                        // Guardar la imagen en formato JPEG
                        image.Save(rutaSalida, ImageFormat.Jpeg);
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al extraer portada: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Genera una imagen por defecto para libros sin portada
        /// </summary>
        public static void CrearImagenPorDefecto(string rutaSalida, string titulo = "Sin Portada")
        {
            try
            {
                // Crear una imagen de 300x400 píxeles
                using (Bitmap bitmap = new Bitmap(300, 400))
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    // Fondo
                    g.Clear(Color.LightGray);

                    // Borde
                    g.DrawRectangle(Pens.DarkGray, 0, 0, 299, 399);

                    // Texto
                    using (Font font = new Font("Arial", 14, FontStyle.Bold))
                    using (StringFormat sf = new StringFormat())
                    {
                        sf.Alignment = StringAlignment.Center;
                        sf.LineAlignment = StringAlignment.Center;

                        g.DrawString(titulo, font, Brushes.Black,
                                    new Rectangle(0, 0, 300, 400), sf);
                    }

                    // Guardar la imagen
                    string directorio = Path.GetDirectoryName(rutaSalida);
                    if (!Directory.Exists(directorio))
                        Directory.CreateDirectory(directorio);

                    bitmap.Save(rutaSalida, ImageFormat.Jpeg);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al crear imagen por defecto: {ex.Message}");
            }
        }
    }
}