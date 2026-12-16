using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace eShopLegacyMVC.Controllers.WebApi
{
    [ApiController]
    [Route("api/brands")]
    public class BrandsController : ControllerBase
    {
        private ICatalogService _service;

        public BrandsController(ICatalogService service)
        {
            _service = service;
        }

        // GET api/<controller>
        [HttpGet]
        public IActionResult Get([FromQuery] int? id = null)
        {
            // Web API 2 also bound the id from the query string (api/brands?id=1).
            if (id.HasValue) return Get(id.Value);

            return Ok(_service.GetCatalogBrands());
        }

        // GET api/<controller>/5
        [HttpGet("{id:int}")]
        public IActionResult Get(int id)
        {
            var brands = _service.GetCatalogBrands();
            var brand = brands.FirstOrDefault(x => x.Id == id);
            if (brand == null) return NotFound();

            return Ok(brand);
        }

        // DELETE api/<controller>?id=5
        [HttpDelete]
        public IActionResult DeleteByQuery([FromQuery] int? id)
        {
            // Web API 2 answered 405 (Allow: GET) when DELETE came without an id.
            if (!id.HasValue)
            {
                Response.Headers["Allow"] = "GET";
                return StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

            return Delete(id.Value);
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var brandToDelete = _service.GetCatalogBrands().FirstOrDefault(x => x.Id == id);
            if (brandToDelete == null)
            {
                return NotFound();
            }

            // demo only - don't actually delete
            return Ok();
        }
    }
}