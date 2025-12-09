// Traduccion.cs
using System;
using System.IO;

namespace Proyecto
{
    public class Traduccion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string RutaRelativa { get; set; }
        public string PortadaRelativa { get; set; }

        public string RutaAbsoluta
        {
            get
            {
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RutaRelativa);
            }
        }

        public string PortadaAbsoluta
        {
            get
            {
                if (string.IsNullOrEmpty(PortadaRelativa))
                    return null;
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PortadaRelativa);
            }
        }

        public override string ToString()
        {
            return Nombre;
        }
    }
}