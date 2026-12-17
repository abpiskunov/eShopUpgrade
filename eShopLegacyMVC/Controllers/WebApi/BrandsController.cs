using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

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

        // GET api/<controller>, api/<controller>/5 or api/<controller>?id=5
        [HttpGet("{id?}")]
        public IActionResult Get(string id)
        {
            var brands = _service.GetCatalogBrands();
            if (!TryGetId(id, out var brandId, out var invalid))
            {
                return invalid ? BadRequest() : Ok(brands);
            }

            var brand = brands.FirstOrDefault(x => x.Id == brandId);
            if (brand == null) return NotFound();

            return Ok(brand);
        }

        // DELETE api/<controller>/5 or api/<controller>?id=5
        [HttpDelete("{id?}")]
        public IActionResult Delete(string id)
        {
            if (!TryGetId(id, out var brandId, out var invalid))
            {
                return invalid ? BadRequest() : StatusCode(StatusCodes.Status405MethodNotAllowed);
            }

            var brandToDelete = _service.GetCatalogBrands().FirstOrDefault(x => x.Id == brandId);
            if (brandToDelete == null)
            {
                return NotFound();
            }

            // demo only - don't actually delete
            return Ok();
        }

        // The id comes from the route segment or the query string; a supplied but non-numeric id is invalid.
        private bool TryGetId(string routeId, out int id, out bool invalid)
        {
            var raw = routeId;
            if (raw == null && Request.Query.TryGetValue("id", out var queryId))
            {
                raw = queryId.ToString();
            }

            id = 0;
            invalid = false;
            if (raw == null) return false;

            if (int.TryParse(raw, out id)) return true;

            invalid = true;
            return false;
        }
    }
}
