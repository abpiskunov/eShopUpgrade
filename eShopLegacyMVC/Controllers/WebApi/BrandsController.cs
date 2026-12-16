using System.Collections.Generic;
using System.Linq;
using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace eShopLegacyMVC.Controllers.WebApi
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandsController : ControllerBase
    {
        private ICatalogService _service;

        public BrandsController(ICatalogService service)
        {
            _service = service;
        }

        // GET api/<controller> or api/<controller>/5 or api/<controller>?id=5
        [HttpGet("{id?}")]
        public IActionResult Get(int? id, [FromQuery(Name = "id")] int? queryId)
        {
            id = queryId ?? id;
            var brands = _service.GetCatalogBrands();
            if (id == null) return Ok(brands);

            var brand = brands.FirstOrDefault(x => x.Id == id);
            if (brand == null) return NotFound();

            return Ok(brand);
        }
        // DELETE api/<controller>/5
        [HttpDelete("{id?}")]
        public IActionResult Delete(int? id, [FromQuery(Name = "id")] int? queryId)
        {
            id = queryId ?? id;
            if (id == null)
            {
                Response.Headers["Allow"] = "GET";
                return StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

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
