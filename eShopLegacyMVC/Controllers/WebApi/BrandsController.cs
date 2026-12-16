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
        public IActionResult Get(string id, [FromQuery(Name = "id")] int? queryId)
        {
            if (!TryResolveId(id, queryId, out var brandId)) return BadRequest();
            var brands = _service.GetCatalogBrands();
            if (brandId == null) return Ok(brands);

            var brand = brands.FirstOrDefault(x => x.Id == brandId);
            if (brand == null) return NotFound();

            return Ok(brand);
        }
        // The query value wins over the route value, and the route value is only parsed when it is needed.
        private static bool TryResolveId(string routeId, int? queryId, out int? id)
        {
            id = queryId;
            if (queryId != null || string.IsNullOrEmpty(routeId)) return true;
            if (!int.TryParse(routeId, out var parsed)) return false;
            id = parsed;
            return true;
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id?}")]
        public IActionResult Delete(string id, [FromQuery(Name = "id")] int? queryId)
        {
            if (!TryResolveId(id, queryId, out var brandId)) return BadRequest();
            if (brandId == null)
            {
                Response.Headers["Allow"] = "GET";
                return StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

            var brandToDelete = _service.GetCatalogBrands().FirstOrDefault(x => x.Id == brandId);
            if (brandToDelete == null)
            {
                return NotFound();
            }

            // demo only - don't actually delete
            return Ok();
        }
    }
}
