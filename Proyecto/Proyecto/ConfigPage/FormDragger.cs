using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Proyecto.Helpers
{
    public static class FormDragger
    {
        // Constantes de la API de Windows para mover ventana
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        /// <summary>
        /// Permite arrastrar el formulario cuando se hace clic y arrastra en cualquier control
        /// </summary>
        public static void DragForm(Form form)
        {
            ReleaseCapture();
            SendMessage(form.Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
        }
    }
}