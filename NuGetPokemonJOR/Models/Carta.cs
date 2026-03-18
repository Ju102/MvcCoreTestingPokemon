using System;
using System.Collections.Generic;
using System.Text;

namespace NuGetPokemonJOR.Models
{
    public class Carta
    {
        public string Nombre { get; set; }

        public string AnteriorEvolucion { get; set; }
        public string Evolucion { get; set; }
        public string TipoPrincipal { get; set; }
        public int Puntuacion { get; set; }
        public string Tipo { get; set; }

        public string Rareza { get; set; }
        public string ImagenUrl { get; set; }
    }
}
