using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using my_pokemon_web_api.Models;
using my_pokemon_web_api.Data;

namespace my_pokemon_web_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokemonController : ControllerBase
    {
        private readonly PokemonDbContext _dbContext;

        public PokemonController(PokemonDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/pokemon
        [HttpGet]
        public async Task<IActionResult> GetAllPokemonAsync()
        {
            var query = "SELECT Id, Name, Height, Weight, Sprite FROM Pokemon";
            var result = await _dbContext.Database
                .SqlQueryRaw<Pokemon>(query)
                .ToListAsync();

            return Ok(result);
        }

        // GET: api/pokemon/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Pokemon>> GetPokemonByIdAsync(int id)
        {
            var query = "SELECT Id, Name, Height, Weight, Sprite FROM Pokemon WHERE Id = {0}";
            var pokemon = await _dbContext.Database
                .SqlQueryRaw<Pokemon>(query, id)
                .FirstOrDefaultAsync();

            if (pokemon == null)
                return NotFound();

            return Ok(pokemon);
        }

        // GET: api/pokemon/name/{name}
        [HttpGet("name/{name}")]
        public async Task<ActionResult<Pokemon>> GetPokemonByNameAsync(string name)
        {
            var query = "SELECT Id, Name, Height, Weight, Sprite FROM Pokemon WHERE Name = {0}";
            var pokemon = await _dbContext.Database
                .SqlQueryRaw<Pokemon>(query, name)
                .FirstOrDefaultAsync();

            if (pokemon == null)
                return NotFound();

            return Ok(pokemon);
        }
    }
}