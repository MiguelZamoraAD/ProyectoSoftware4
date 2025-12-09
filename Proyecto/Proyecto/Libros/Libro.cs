using System;
using System.IO;

namespace Proyecto
{
    public class Libro
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string RutaRelativa { get; set; } 
        public string PortadaRelativa { get; set; }

        // Propiedad calculada para obtener la ruta absoluta
        public string RutaAbsoluta
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RutaRelativa);
            }
        }

        // Propiedad calculada para obtener la ruta absoluta de la portada
        public string PortadaAbsoluta
        {
            get
            {
                if (string.IsNullOrEmpty(PortadaRelativa))
                    return null;
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PortadaRelativa);
            }
        }

        // Constructor vacío
        public Libro() { }

        // Constructor con parámetros
        public Libro(int id, string nombre, string rutaRelativa, string portadaRelativa)
        {
            Id = id;
            Nombre = nombre;
            RutaRelativa = rutaRelativa;
            PortadaRelativa = portadaRelativa;
        }

        // Esto es lo que se mostrará en el ListBox
        public override string ToString()
        {
            return Nombre;
        }
    }
}