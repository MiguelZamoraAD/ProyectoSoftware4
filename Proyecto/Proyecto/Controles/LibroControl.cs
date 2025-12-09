using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Proyecto
{
    public partial class LibroControl : UserControl
    {
        public event EventHandler<Libro> LibroSeleccionado;
        public event EventHandler<Libro> LibroAEliminar;
        private Libro _libro;

        public LibroControl()
        {
            InitializeComponent();

            // Configurar eventos
            this.btnVer.Click += (s, e) => AbrirLibro();
            this.pbPortada.Click += (s, e) => AbrirLibro();
            this.lblTitulo.Click += (s, e) => AbrirLibro();

            // Eventos para efecto hover
            this.MouseEnter += LibroControl_MouseEnter;
            this.MouseLeave += LibroControl_MouseLeave;
        }

        public void SetLibro(Libro libro)
        {
            _libro = libro;
            lblTitulo.Text = libro.Nombre;

            // Cargar imagen por defecto
            CargarImagenPortada(libro);
        }

        private void CargarImagenPortada(Libro libro)
        {
            try
            {
                // PRIMERO: Liberar la imagen anterior si existe
                if (pbPortada.Image != null)
                {
                    var oldImage = pbPortada.Image;
                    pbPortada.Image = null;
                    oldImage.Dispose();
                }

                // Primero intentar cargar la portada específica del libro
                if (!string.IsNullOrEmpty(libro.PortadaAbsoluta) && File.Exists(libro.PortadaAbsoluta))
                {
                    // Cargar la imagen usando una copia para no bloquear el archivo
                    using (var fs = new FileStream(libro.PortadaAbsoluta, FileMode.Open, FileAccess.Read))
                    {
                        var image = Image.FromStream(fs);
                        pbPortada.Image = (Image)image.Clone();
                        image.Dispose();
                    }
                    return;
                }

                // Si no tiene portada, cargar imagen por defecto
                CargarImagenPorDefecto();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar portada: {ex.Message}");
                CargarImagenPorDefecto();
            }
        }

        private void CargarImagenPorDefecto()
        {
            // Liberar imagen anterior si existe
            if (pbPortada.Image != null)
            {
                var oldImage = pbPortada.Image;
                pbPortada.Image = null;
                oldImage.Dispose();
            }

            // Intentar cargar imagen por defecto de recursos
            if (Properties.Resources.ResourceManager.GetObject("DefaultBook") is Image imagen)
            {
                pbPortada.Image = (Image)imagen.Clone();
                return;
            }

            // Si no hay en recursos, crear una imagen simple
            pbPortada.BackColor = Color.LightGray;
            pbPortada.Image = null;

            // Opcional: Dibujar texto en la PictureBox
            using (Graphics g = pbPortada.CreateGraphics())
            using (Font font = new Font("Arial", 8))
            {
                g.DrawString("Sin Portada", font, Brushes.Black,
                             new PointF(10, pbPortada.Height / 2));
            }
        }

        public void LiberarImagen()
        {
            if (pbPortada.Image != null)
            {
                pbPortada.Image.Dispose();
                pbPortada.Image = null;
            }
        }

        private void AbrirLibro()
        {
            if (_libro != null)
            {
                LibroSeleccionado?.Invoke(this, _libro);
            }
        }

        private void LibroControl_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.Cursor = Cursors.Hand;
        }

        private void LibroControl_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
            this.Cursor = Cursors.Default;
        }

        private void btnEliminarLibro_Click(object sender, EventArgs e)
        {
           LibroAEliminar?.Invoke(this, _libro);
        }
    }
}