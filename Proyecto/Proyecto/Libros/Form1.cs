using Data;
using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using Proyecto.Helpers;
using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class Form1 : Form
    {
        private enum TipoContenido { Libros, Traducciones }
        private TipoContenido _tipoContenidoActual = TipoContenido.Libros;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarLibrosDesdeBD();
            ConfigurarArrastre();
        }

        private void ConfigurarArrastre()
        {
            // Para arrastre usando API de Windows (más simple)
            this.MouseDown += (s, e) => {
                if (e.Button == MouseButtons.Left)
                {
                    FormDragger.DragForm(this);
                }
            };

            // OPCIONAL: También puedes configurar controles específicos para arrastrar
            // Por ejemplo, si tienes un panel de título o header
            if (panelHeader != null) // Asumiendo que tienes un panel para el título
            {
                panelHeader.MouseDown += (s, e) => {
                    if (e.Button == MouseButtons.Left)
                    {
                        FormDragger.DragForm(this);
                    }
                };
            }

            // También el label del título
            if (lblTitulo != null)
            {
                lblTitulo.MouseDown += (s, e) => {
                    if (e.Button == MouseButtons.Left)
                    {
                        FormDragger.DragForm(this);
                    }
                };
            }
        }

        private void CargarLibrosDesdeBD()
        {
            // Liberar imágenes de los controles actuales
            foreach (Control control in flpLibros.Controls)
            {
                if (control is LibroControl libroControl)
                {
                    libroControl.LiberarImagen();
                }
            }

            flpLibros.Controls.Clear();

            try
            {
                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    // Decion de que contenido de libro se observara para no crear otra pagina
                    string query = "";
                    if (_tipoContenidoActual == TipoContenido.Libros)
                    {
                        query = "SELECT id, nombre, documento, portada FROM libros";
                    }
                    else
                    {
                        query = "SELECT id, nombre, documento, portada FROM traducciones";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Libro libro = new Libro
                            {
                                Id = reader.GetInt32("id"),
                                Nombre = reader.GetString("nombre"),
                                RutaRelativa = reader.GetString("documento"),
                                PortadaRelativa = reader.IsDBNull(reader.GetOrdinal("portada")) ? null : reader.GetString("portada")
                            };

                            // Crear control de libro
                            LibroControl libroControl = new LibroControl();
                            libroControl.SetLibro(libro);
                            libroControl.LibroSeleccionado += (sender, libroSel) => {
                                AbrirVisualizador(libroSel);
                            };

                            // Eliminar un libro
                            libroControl.LibroAEliminar += (sender, libroAEliminar) => {
                                DialogResult confirm = MessageBox.Show(
                                    $"¿Eliminar permanentemente '{libroAEliminar.Nombre}'?",
                                    "Confirmar",
                                    MessageBoxButtons.YesNo,
                                    MessageBoxIcon.Warning);

                                if (confirm == DialogResult.Yes)
                                {
                                    EliminarLibroDesdeBD(libroAEliminar, _tipoContenidoActual);
                                    CargarLibrosDesdeBD();
                                }
                            };

                            flpLibros.Controls.Add(libroControl);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar libros: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        //Metodo para agregar el libro
        private void btAgregarPdf_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos PDF (*.pdf)|*.pdf";
            openFileDialog.Multiselect = true;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                // Ruta para los archivos
                string rutaRelativaBase = Path.Combine("recursos", "libro");
                string rutaAbsolutaBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaBase);

                // Ruta para las portadas
                string rutaRelativaPortadaBase = Path.Combine("recursos", "portada");
                string rutaAbsolutaPortadaBase = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortadaBase);

                Directory.CreateDirectory(rutaAbsolutaBase);
                Directory.CreateDirectory(rutaAbsolutaPortadaBase);

                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    foreach (string rutaOrigen in openFileDialog.FileNames)
                    {
                        try
                        {
                            string nombreArchivo = Path.GetFileName(rutaOrigen);
                            string nombreSinExtension = Path.GetFileNameWithoutExtension(rutaOrigen);

                            // Se hace que cada archivo tenga un nombre unico agregando la fecha de su creacion
                            string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                            string nombreUnico = $"{nombreSinExtension}_{timestamp}{Path.GetExtension(rutaOrigen)}";

                            string rutaRelativa = Path.Combine(rutaRelativaBase, nombreUnico);
                            string rutaAbsoluta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativa);

                            // Copiar archivo PDF a la carpeta de recursos
                            File.Copy(rutaOrigen, rutaAbsoluta, false);

                            // Generacion de la portada
                            string nombrePortada = $"{nombreSinExtension}_portada_{timestamp}.jpg";
                            string rutaRelativaPortada = Path.Combine(rutaRelativaPortadaBase, nombrePortada);
                            string rutaAbsolutaPortada = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortada);

                            // Intentar extraer portada del PDF
                            bool portadaExtraida = PortadaManager.ExtraerPortada(rutaAbsoluta, rutaAbsolutaPortada);

                            // Si no se pudo extraer, crear una imagen por defecto
                            if (!portadaExtraida)
                            {
                                PortadaManager.CrearImagenPorDefecto(rutaAbsolutaPortada, nombreSinExtension);
                            }

                            // Query Base de datos
                            string query = @"INSERT INTO libros (nombre, documento, portada) 
                                           VALUES (@nombre, @documento, @portada)";

                            using (MySqlCommand cmd = new MySqlCommand(query, conexion))
                            {
                                cmd.Parameters.AddWithValue("@nombre", nombreSinExtension);
                                cmd.Parameters.AddWithValue("@documento", rutaRelativa);
                                cmd.Parameters.AddWithValue("@portada", rutaRelativaPortada);
                                cmd.ExecuteNonQuery();
                            }

                            MessageBox.Show($"Archivo '{nombreArchivo}' guardado exitosamente.", "Éxito",
                                          MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Error al guardar '{Path.GetFileName(rutaOrigen)}': {ex.Message}",
                                          "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }

                CargarLibrosDesdeBD();
            }
        }

        // Método para eliminar libro de la base de datos
        private void EliminarLibroDesdeBD(Libro libro, TipoContenido tipo)
        {
            try
            {
                // Forzar la liberación de recursos de los controles
                foreach (Control control in flpLibros.Controls)
                {
                    if (control is LibroControl libroControl && libroControl.Tag == libro) // Asumiendo que guardas el libro en el Tag
                    {
                        libroControl.LiberarImagen();
                        break;
                    }
                }

                // 1. Primero forzar la recolección de basura para liberar recursos
                GC.Collect();
                GC.WaitForPendingFinalizers();

                // 2. Esperar un momento
                System.Threading.Thread.Sleep(500);

                using (MySqlConnection conexion = ConexionBD.ObtenerConexion())
                {
                    conexion.Open();

                    // 3. Obtener rutas
                    string querySelect = tipo == TipoContenido.Libros ?
                        "SELECT documento, portada FROM libros WHERE id = @id" :
                        "SELECT documento, portada FROM traducciones WHERE id = @id";

                    string rutaAbsolutaPDF = null;
                    string rutaAbsolutaPortada = null;

                    using (MySqlCommand cmdSelect = new MySqlCommand(querySelect, conexion))
                    {
                        cmdSelect.Parameters.AddWithValue("@id", libro.Id);

                        using (MySqlDataReader reader = cmdSelect.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string rutaRelativaPDF = reader.GetString("documento");
                                string rutaRelativaPortada = reader.IsDBNull(1) ? null : reader.GetString("portada");

                                // Obtener rutas absolutas
                                if (!string.IsNullOrEmpty(rutaRelativaPDF))
                                    rutaAbsolutaPDF = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPDF);

                                if (!string.IsNullOrEmpty(rutaRelativaPortada))
                                    rutaAbsolutaPortada = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, rutaRelativaPortada);
                            }
                        }
                    }

                    // Eliminar archivo PDF
                    if (!string.IsNullOrEmpty(rutaAbsolutaPDF) && File.Exists(rutaAbsolutaPDF))
                    {
                        File.Delete(rutaAbsolutaPDF);
                    }

                    // Eliminar archivo de portada
                    if (!string.IsNullOrEmpty(rutaAbsolutaPortada) && File.Exists(rutaAbsolutaPortada))
                    {
                        File.Delete(rutaAbsolutaPortada);
                    }

                    // 5. Eliminar registro de la base de datos
                    string queryDelete = tipo == TipoContenido.Libros ?
                        "DELETE FROM libros WHERE id = @id" :
                        "DELETE FROM traducciones WHERE id = @id";

                    using (MySqlCommand cmdDelete = new MySqlCommand(queryDelete, conexion))
                    {
                        cmdDelete.Parameters.AddWithValue("@id", libro.Id);
                        int rowsAffected = cmdDelete.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            string tipoStr = tipo == TipoContenido.Libros ? "Libro" : "Traducción";
                            MessageBox.Show($"{tipoStr} '{libro.Nombre}' eliminado correctamente.",
                                          "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al eliminar libro: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Método auxiliar para eliminar archivos con reintentos
        /*
        private void EliminarArchivoConReintentos(string rutaArchivo)
        {
            if (string.IsNullOrEmpty(rutaArchivo) || !File.Exists(rutaArchivo))
                return;

            int intentos = 3;
            for (int i = 0; i < intentos; i++)
            {
                try
                {
                    File.Delete(rutaArchivo);
                    break; // Si se eliminó, salir del bucle
                }
                catch (IOException)
                {
                    if (i == intentos - 1) // Último intento
                        throw;

                    // Esperar antes de reintentar
                    System.Threading.Thread.Sleep(300);

                    // Forzar recolección de basura
                    GC.Collect();
                    GC.WaitForPendingFinalizers();
                }
            }
        }
        */
        // Metodo para abrir el libro
        private void AbrirVisualizador(Libro libro)
        {
            if (libro != null)
            {
                this.Hide();
                // Determinar si el libro es una traducción basado en el tipo de contenido actual
                bool esTraduccion = (_tipoContenidoActual == TipoContenido.Traducciones);
                Visualizar formVisualizar = new Visualizar(libro, esTraduccion);
                formVisualizar.ShowDialog();
            }
            else
            {
                MessageBox.Show("Libro no disponible.", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // Metodo para salir por completo
        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close(); // Esto cierra la Ventana C

            // Indica al entorno de ejecución que termine todos los hilos y salga del programa.
            Application.Exit();
        }

        private void btnLibros_Click(object sender, EventArgs e)
        {
            btAgregarPdf.Visible = true;
 
            _tipoContenidoActual = TipoContenido.Libros;
            CargarLibrosDesdeBD();
            ActualizarEstadoBotones();
            btAgregarPdf.Enabled = true;
            btAgregarPdf.Text = "➕ Agregar Libro";
        }

        private void btnTraducciones_Click(object sender, EventArgs e)
        {
            _tipoContenidoActual = TipoContenido.Traducciones;
            CargarLibrosDesdeBD();
            ActualizarEstadoBotones();
            btAgregarPdf.Enabled = false; // No se pueden agregar traducciones manualmente
            btAgregarPdf.Visible = false;
        }

        private void ActualizarEstadoBotones()
        {
            // Cambiar apariencia de los botones para indicar cuál está activo
            if (_tipoContenidoActual == TipoContenido.Libros)
            {
                btnLibros.BackColor = Color.SteelBlue;
                btnLibros.ForeColor = Color.White;
                btnTraducciones.BackColor = Color.LightGray;
                btnTraducciones.ForeColor = Color.Black;
            }
            else
            {
                btnTraducciones.BackColor = Color.SteelBlue;
                btnTraducciones.ForeColor = Color.White;
                btnLibros.BackColor = Color.LightGray;
                btnLibros.ForeColor = Color.Black;
            }
        }
    }
}