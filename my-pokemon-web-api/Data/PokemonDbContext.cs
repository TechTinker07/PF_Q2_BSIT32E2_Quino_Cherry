using Microsoft.EntityFrameworkCore;
using my_pokemon_web_api.Models;
using my_pokemon_web_api.Data;

namespace my_pokemon_web_api.Data
{
    public class PokemonDbContext : DbContext
    {
        public PokemonDbContext(DbContextOptions<PokemonDbContext> options) : base(options)
        {
        }

    }
}
 
