using NuGetPokemonJOR.Models;
using System.Xml.Linq;

namespace NuGetPokemonJOR.Repositories
{
    public class RepositoryPokemons
    {
        private readonly XDocument document;

        public RepositoryPokemons()
        {
            string resourceName = "NuGetPokemonJOR.pokemon.xml";

            Stream stream = this.GetType().Assembly.GetManifestResourceStream(resourceName);

            this.document = XDocument.Load(stream);
        }

        public List<Carta> GetListaCartas()
        {
            var consulta = from datos in this.document.Descendants("card") select datos;

            List<Carta> cartas = new List<Carta>();

            foreach (var tag in consulta)
            {
                Carta carta = new Carta();

                // 2. Buscamos el nodo <set> que contiene la imagen (picURL)
                var setConImagen = tag.Elements("set").FirstOrDefault(s => s.Attribute("picURL") != null);

                // 3. Buscamos el nodo <set> que contiene la rareza
                var setConRareza = tag.Elements("set").FirstOrDefault(s => s.Attribute("rarity") != null);

                carta.Nombre = tag.Element("name")?.Value ?? "Sin Nombre";
                var propNode = tag.Element("prop");
                carta.AnteriorEvolucion = propNode.Element("Evolves_From")?.Value ?? "Primera Evolución";
                carta.Evolucion = propNode.Element("Evolves_To")?.Value ?? "Máxima Evolución";
                carta.TipoPrincipal = propNode.Element("maintype")?.Value ?? "Sin Puntuación";
                carta.Puntuacion = int.Parse(propNode.Element("pt")?.Value ?? "0");
                carta.Tipo = propNode.Element("type")?.Value ?? "Sin Tipo";

                carta.Rareza = setConRareza.Attribute("rarity")?.Value ?? "Sin Rareza";
                carta.ImagenUrl = setConImagen.Attribute("picURL")?.Value ?? "Sin Imagen";

                cartas.Add(carta);
            }

            return cartas;
        }

        public Carta FindCartaByNombre(string nombre)
        {
            List<Carta> cartas = this.GetListaCartas();
            Carta carta = cartas.FirstOrDefault(c => c.Nombre.Contains(nombre));
            return carta;
        }
    }
}
