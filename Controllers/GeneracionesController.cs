using Ein.Dtos;
using Ein.Entidades;
using EinRedMesh.Data.DataContext;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using Microsoft.Identity.Client;
using System.ComponentModel;

namespace EinRedMesh.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GeneracionesController : ControllerBase
    {
        private readonly EinDataContext _context;
        public GeneracionesController(EinDataContext newobj)
        {
            _context = newobj;
        }

        [HttpGet]
        public IActionResult Get()
        {
            try
            {
                var lista = _context.Generacion
               .Select(x => new GeneracionGetDto(x))
               .ToList();

                if (lista.Count == 0)
                    return NoContent();
                return Ok(lista);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
            
         
        }
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var generacion = _context.Generacion.Find(id);

                if (generacion == null)
                    return NotFound();

                var obj = new GeneracionGetDto(generacion);
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Post([FromBody] GeneracionSetDto newobj)
        {
            try
            {
                if (ModelState.IsValid)
                    return BadRequest();

                var obj = new GeneracionEntity(newobj);
                _context.Generacion.Add(obj);
                _context.SaveChanges();
                return Ok(obj);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            try
            {
                var generacion = _context.Generacion.Find(id);
                if (generacion == null)
                    return NotFound();

                _context.Generacion.Remove(generacion);
                _context.SaveChanges();
                return Ok($"Se elimino correctamente Id:{id }");
            }
            catch(Exception ex )
            {
                return BadRequest(ex.Message);
            }
            }
           
        
        [HttpPut]
        public IActionResult Edit(int id,GeneracionSetDto Obj)
        {
            try
            {
                if (ModelState.IsValid)
                    return BadRequest();

                var generacion = _context.Generacion.Find(id);
                if (generacion == null)
                    return NotFound();

                generacion.Nombre = Obj.Nombre;


                _context.Generacion.Update(generacion);
                _context.SaveChanges();
                return Ok("Actulizado correctamente");
            }
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }

        [HttpPatch]
        public IActionResult Patch(int id, [FromBody] GeneracionEntity updateobj)
        {
            return Ok("Actulizado correctamente");
        }
    }
}