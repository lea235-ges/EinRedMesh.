using EinRedMesh.Data.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EinRedMesh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GruposController : ControllerBase
    {
        private readonly EinDataContext context;
        
        public GruposController(EinDataContext context)
        {
            _context = context; 
        }
    }
}
