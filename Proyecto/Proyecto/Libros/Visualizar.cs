using Data;
using Microsoft.Web.WebView2.WinForms;
using MySql.Data.MySqlClient;
using Proyecto.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Visualizar : Form
    {
        private Libro _libro;
        private bool _isTranslating = false;
        private bool _esTraduccion;

        public Visualizar(Libro libro, bool esTraduccion)
        {
            // Configurar formulario sin bordes
            this.FormBorderStyle = FormBorderStyle.None;
            this.StartPosition = FormStartPosition.CenterScreen;

            InitializeComponent();
            _libro = libro;
            _esTraduccion = esTraduccion;

            // Configurar eventos para arrastre
            ConfigurarArrastre();

            // Resto de tu código existente...
            if (btnAbrirPDF == null || btnTraducir == null || lblTitulo == null)
            {
                MessageBox.Show("Error: Controles no inicializados correctamente.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            CargarDatosLibro();
            ConfigurarEventos();
        }

        private void ConfigurarArrastre()
        {
            // Para arrastre usando API de Windows (más simple)
            this.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    FormDragger.DragForm(this);
                }
            };

            // OPCIONAL: También puedes configurar controles específicos para arrastrar
            if (panelHeader != null)
            {
                panelHeader.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        FormDragger.DragForm(this);
                    }
                };
            }

            if (lblTitulo != null)
            {
                lblTitulo.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        FormDragger.DragForm(this);
                    }
                };
            }
        }

        private async Task CargarDatosLibroAsync()
        {
            try
            {
                if (_libro != null && lblTitulo != null)
                {
                    // Si es traducción, agregar indicador en el título
                    if (_esTraduccion && !_libro.Nombre.Contains("(Traducción"))
                    {
                        lblTitulo.Text = $"{_libro.Nombre} (Traducción)";
                    }
                    else
                    {
                        lblTitulo.Text = _libro.Nombre;
                    }
                }

                // Cargar portada si existe
                if (pbPortada != null && _libro != null)
                {
                    if (!string.IsNullOrEmpty(_libro.PortadaAbsoluta) && File.Exists(_libro.PortadaAbsoluta))
                    {
                        try
                        {
                            // Liberar imagen anterior si existe
                            if (pbPortada.Image != null)
                            {
                                pbPortada.Image.Dispose();
                                pbPortada.Image = null;
                            }

                            // Cargar sin bloquear el archivo
                            using (var fs = new FileStream(_libro.PortadaAbsoluta, FileMode.Open, FileAccess.Read))
                            {
                                var image = Image.FromStream(fs);
                                pbPortada.Image = (Image)image.Clone();
                                image.Dispose();
                            }

                            if (btnTraducir != null)
                            {
                                btnTraducir.Visible = !_esTraduccion;
                            }
                        }
                        catch
                        {
                            pbPortada.BackColor = Color.LightGray;
                            if (pbPortada.Image != null)
                            {
                                pbPortada.Image.Dispose();
                                pbPortada.Image = null;
                            }
                        }
                    }
                    else
                    {
                        // Cargar imagen por defecto
                        pbPortada.BackColor = Color.LightGray;
                        if (pbPortada.Image != null)
                        {
                            pbPortada.Image.Dispose();
                            pbPortada.Image = null;
                        }
                    }
                }

                // IMPORTANTE: Ocultar botón de traducir si es una traducción
                if (btnTraducir != null)
                {
                    btnTraducir.Visible = !_esTraduccion;
                }

                // Inicializar WebView2 - Con await real
                if (webView2 != null)
                {
                    try
                    {
                        await webView2.EnsureCoreWebView2Async(null);
                        Console.WriteLine("WebView2 inicializado correctamente");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error inicializando WebView2: {ex.Message}");
                        // No es crítico, continuamos sin WebView2
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar datos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LimpiarRecursos()
        {
            // Liberar imagen de portada
            if (pbPortada != null && pbPortada.Image != null)
            {
                pbPortada.Image.Dispose();
                pbPortada.Image = null;
            }

            // Liberar WebView2
            if (webView2 != null)
            {
                webView2.Dispose();
                webView2 = null;
            }
        }

        private async void CargarDatosLibro()
        {
            await CargarDatosLibroAsync();
        }

        private void ConfigurarEventos()
        {
            if (btnAbrirPDF != null)
            {
                btnAbrirPDF.Click += BtnAbrirPDF_Click;
            }

            if (btnTraducir != null && !_esTraduccion)
            {
                btnTraducir.Click += BtnTraducir_Click;
            }
        }

        private void BtnAbrirPDF_Click(object sender, EventArgs e)
        {
            try
            {
                string rutaCompleta = _libro.RutaAbsoluta;

                if (File.Exists(rutaCompleta))
                {
                    string urlLocal = new Uri(rutaCompleta).AbsoluteUri;

                    if (webView2 != null && webView2.CoreWebView2 != null)
                    {
                        webView2.CoreWebView2.Navigate(urlLocal);
                    }

                    // Mostrar WebView y botón para cerrar
                    if (pnlWebViewContainer != null) pnlWebViewContainer.Visible = true;
                    if (btnTraducir != null) btnTraducir.Visible = !_esTraduccion;
                    if (btnAbrirPDF != null) btnAbrirPDF.Enabled = false;
                }
                else
                {
                    MessageBox.Show("El archivo PDF no existe.", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al abrir el PDF: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTraducir_Click(object sender, EventArgs e)
        {
            if (_isTranslating)
            {
                MessageBox.Show("Ya hay una traducción en proceso.", "Información",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (_libro == null)
            {
                MessageBox.Show("No hay libro para traducir.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string pdfPath = _libro.RutaAbsoluta;

            if (!File.Exists(pdfPath))
            {
                MessageBox.Show("El archivo PDF no existe.", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Preguntar confirmación al usuario
            DialogResult result = MessageBox.Show(
                $"¿Desea traducir '{_libro.Nombre}' de español a inglés?\n\n" +
                "Este proceso puede tardar varios minutos dependiendo del tamaño del documento.",
                "Confirmar Traducción",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Iniciar traducción en un hilo separado
            _isTranslating = true;
            btnTraducir.Enabled = false;

            // Usar Task.Run para ejecutar en segundo plano
            Task.Run(() => ProcesarTraduccion(pdfPath));
        }

        private async void ProcesarTraduccion(string pdfPath)
        {
            try
            {
                // Generar ruta para el PDF traducido
                string fileName = Path.GetFileNameWithoutExtension(pdfPath);
                string extension = Path.GetExtension(pdfPath);
                string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string translatedFileName = $"{fileName}_traducido_EN_{timestamp}{extension}";

                // Crear directorio para traducciones si no existe
                string translationsDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Traducciones");
                Directory.CreateDirectory(translationsDir);

                string outputPath = Path.Combine(translationsDir, translatedFileName);

                // Usar Invoke para mostrar el formulario de progreso en el hilo de UI
                this.Invoke(new Action(() =>
                {
                    MostrarProgresoTraduccion(pdfPath, outputPath);
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _isTranslating = false;
                    btnTraducir.Enabled = true;
                }));
            }
        }

        private void MostrarProgresoTraduccion(string pdfPath, string outputPath)
        {
            // Mostrar formulario de progreso
            using (var progressForm = new TranslationProgressForm(pdfPath, outputPath, "es", "en"))
            {
                progressForm.StartTranslation();
                var dialogResult = progressForm.ShowDialog(this);

                if (dialogResult == DialogResult.OK && progressForm.Success)
                {
                    /* Preguntar si desea abrir el PDF traducido
                    DialogResult openResult = MessageBox.Show(
                        "Traducción completada exitosamente.\n\n" +
                        "¿Desea abrir el documento traducido?",
                        "Traducción Completada",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (openResult == DialogResult.Yes)
                    {
                        // Abrir el PDF traducido en el visor
                        string urlLocal = new Uri(outputPath).AbsoluteUri;
                        if (webView2 != null && webView2.CoreWebView2 != null)
                        {
                            webView2.CoreWebView2.Navigate(urlLocal);
                        }
                    }
                    */

                    // Guarda en la base de datos (antes se preguntaba se pude cambiar para que quede asi preguntando)
                    DialogResult saveResult = DialogResult.Yes;


                    // Preguntar si desea guardar en la base de datos
                    /*DialogResult saveResult = MessageBox.Show(
                        "¿Desea guardar la traducción en la base de datos?",
                        "Guardar Traducción",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);
                    */

                    if (saveResult == DialogResult.Yes)
                    {
                        GuardarTraduccionEnBD(outputPath);
                    }
                }
                else if (dialogResult == DialogResult.Abort)
                {
                    MessageBox.Show($"Error en la traducción: {progressForm.ErrorMessage}",
                                  "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else if (dialogResult == DialogResult.Cancel)
                {
                    MessageBox.Show("Traducción cancelada por el usuario.",
                                  "Cancelado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }

            _isTranslating = false;
            btnTraducir.Enabled = true;
        }

        private void GuardarTraduccionEnBD(string translatedPdfPath)
        {
            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    // Crear rutas relativas
                    string rutaRelativaBaseTraduccion = "Traducciones";
                    string rutaAbsolutaBaseTraduccion = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaBaseTraduccion);

                    // Crear rutas para la portada traducida (usar misma portada si existe)
                    string rutaRelativaPortada = null;
                    if (!string.IsNullOrEmpty(_libro.PortadaAbsoluta) && File.Exists(_libro.PortadaAbsoluta))
                    {
                        string extensionPortada = Path.GetExtension(_libro.PortadaAbsoluta);
                        string nombrePortadaTraduccion = $"{Path.GetFileNameWithoutExtension(translatedPdfPath)}_portada{extensionPortada}";
                        rutaRelativaPortada = Path.Combine(rutaRelativaBaseTraduccion, nombrePortadaTraduccion);
                        string rutaAbsolutaPortada = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortada);

                        // Copiar portada
                        File.Copy(_libro.PortadaAbsoluta, rutaAbsolutaPortada, false);
                    }

                    // Obtener ruta relativa del PDF traducido
                    string rutaRelativaTraduccion = Path.Combine(rutaRelativaBaseTraduccion, Path.GetFileName(translatedPdfPath));

                    // Insertar en la tabla de traducciones
                    string queryInsert = @"INSERT INTO traducciones (nombre, documento, portada, idioma_original, idioma_traducido) 
                                         VALUES (@nombre, @documento, @portada, @idioma_original, @idioma_traducido)";

                    using (MySqlCommand cmd = new MySqlCommand(queryInsert, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", $"{_libro.Nombre} (Traducción EN)");
                        cmd.Parameters.AddWithValue("@documento", rutaRelativaTraduccion);
                        cmd.Parameters.AddWithValue("@portada", rutaRelativaPortada ?? (object)DBNull.Value);
                        cmd.Parameters.AddWithValue("@idioma_original", "es");
                        cmd.Parameters.AddWithValue("@idioma_traducido", "en");
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Traducción guardada en la base de datos exitosamente.",
                                  "Guardado Completado",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar en la base de datos: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

/*        private void MarcarComoTraducido(Libro libro)
        {
            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    // Crear nuevas rutas para el archivo traducido
                    string rutaRelativaBaseTraduccion = Path.Combine("recursos", "libroT");
                    string rutaAbsolutaBaseTraduccion = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaBaseTraduccion);

                    string rutaRelativaPortadaTraduccion = Path.Combine("recursos", "portadaT");
                    string rutaAbsolutaPortadaTraduccion = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortadaTraduccion);

                    Directory.CreateDirectory(rutaAbsolutaBaseTraduccion);
                    Directory.CreateDirectory(rutaAbsolutaPortadaTraduccion);

                    // Generar nombres únicos para evitar conflictos
                    string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    string nombreTraduccion = $"{libro.Nombre}_traduccion_{timestamp}";

                    // Mover/renombrar el archivo PDF
                    string extension = Path.GetExtension(libro.RutaAbsoluta);
                    string nombreArchivoTraduccion = $"{nombreTraduccion}{extension}";
                    string rutaRelativaTraduccion = Path.Combine(rutaRelativaBaseTraduccion, nombreArchivoTraduccion);
                    string rutaAbsolutaTraduccion = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaTraduccion);

                    // Copiar el archivo PDF (mejor copiar que mover para no perder original)
                    if (File.Exists(libro.RutaAbsoluta))
                    {
                        File.Copy(libro.RutaAbsoluta, rutaAbsolutaTraduccion, false);
                    }

                    // Mover/renombrar la portada
                    string rutaRelativaPortada = null;
                    if (!string.IsNullOrEmpty(libro.PortadaAbsoluta) && File.Exists(libro.PortadaAbsoluta))
                    {
                        string extensionPortada = Path.GetExtension(libro.PortadaAbsoluta);
                        string nombrePortadaTraduccion = $"{nombreTraduccion}_portada{extensionPortada}";
                        rutaRelativaPortada = Path.Combine(rutaRelativaPortadaTraduccion, nombrePortadaTraduccion);
                        string rutaAbsolutaPortada = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortada);

                        File.Copy(libro.PortadaAbsoluta, rutaAbsolutaPortada, false);
                    }

                    // Insertar el nuevo registro como traducción
                    string queryInsert = @"INSERT INTO traducciones (nombre, documento, portada) 
                                         VALUES (@nombre, @documento, @portada)";

                    using (MySqlCommand cmd = new MySqlCommand(queryInsert, conexion))
                    {
                        cmd.Parameters.AddWithValue("@nombre", $"{libro.Nombre} (Traducción)");
                        cmd.Parameters.AddWithValue("@documento", rutaRelativaTraduccion);
                        cmd.Parameters.AddWithValue("@portada", rutaRelativaPortada ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }

                    // Actualizar el registro original para marcarlo como traducido
                    string queryUpdate = @"UPDATE libros SET nombre = CONCAT(nombre, ' (Original)') 
                                         WHERE id = @id";

                    using (MySqlCommand cmdUpdate = new MySqlCommand(queryUpdate, conexion))
                    {
                        cmdUpdate.Parameters.AddWithValue("@id", libro.Id);
                        cmdUpdate.ExecuteNonQuery();
                    }

                    MessageBox.Show("Libro marcado como traducido exitosamente.\n\n" +
                                  "Ahora aparecerá en la sección de traducciones.",
                                  "Traducción Completada",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    // Actualizar el libro actual
                    libro.Nombre = $"{libro.Nombre} (Original)";
                    if (lblTitulo != null)
                        lblTitulo.Text = libro.Nombre;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al marcar como traducido: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
*/
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            LimpiarRecursos();
            this.Hide();
            Form1 formVisualizar = new Form1();
            formVisualizar.ShowDialog();
        }

        private void btnAbrirPDF_Click_1(object sender, EventArgs e)
        {
            // Este método ya está manejado por BtnAbrirPDF_Click
        }
    }
}