using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using PeliculasAPI_vs.Entidades;

namespace PeliculasAPI_vs.Controllers
{
    [Route("api/generos")]
    [ApiController]
    public class GenerosController: ControllerBase
    {
        // campo donde voy a guardar el repositorio
        private readonly IOutputCacheStore outputCacheStore;
        private const string cacheTag = "generos";

        // Constructor donde inyecto la dependencia RepositorioEnMemoria
        public GenerosController(IOutputCacheStore outputCacheStore
            )
        {
            this.outputCacheStore = outputCacheStore;
        }

        [HttpGet] // api/generos
        [OutputCache(Tags = [cacheTag])]
        public List<Genero> Get()
        {
            return new List<Genero>() { new Genero { Id = 1, Nombre = "Comedia"}, new Genero { Id = 2, Nombre = "Acción"} };
        }

        [HttpGet("{id:int}")] // api/generos/500
        [OutputCache(Tags = [cacheTag])]
        public async Task<ActionResult<Genero>> Get(int id)
        {
            throw new NotImplementedException();
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] Genero genero)
        {
            throw new NotImplementedException();
        }

        [HttpPut]
        public void Put() 
        {
            throw new NotImplementedException();
        }

        [HttpDelete]
        public void Delete() 
        {
            throw new NotImplementedException();
        }
    }
}
