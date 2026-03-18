using Microsoft.AspNetCore.Mvc;
using NuGetPokemonJOR.Models;
using NuGetPokemonJOR.Repositories;

namespace MvcCoreTestingPokemon.Controllers
{
    public class PokemonController : Controller
    {
        private readonly RepositoryPokemons pokemonRepository;

        public PokemonController(RepositoryPokemons pokemonsRepository)
        {
            this.pokemonRepository = pokemonsRepository;
        }

        public IActionResult Index()
        {
            List<Carta> pokemons = this.pokemonRepository.GetListaCartas();
            return View(pokemons);
        }

        [HttpPost]
        public IActionResult Index(string nombre)
        {
            List<Carta> pokemons = new List<Carta>();
            if (nombre == null)
            {
                pokemons = this.pokemonRepository.GetListaCartas();
            }
            else
            {
                Carta pokemon = this.pokemonRepository.FindCartaByNombre(nombre);
                if (pokemon != null)
                {
                    pokemons.Add(pokemon);
                }
                else
                {
                    ViewData["mensaje"] = "No se ha encontrado ningún Pokémon con ese nombre. Mostrando toda la lista.";
                    pokemons = this.pokemonRepository.GetListaCartas();
                }
            }

            return View(pokemons);
        }
    }
}
