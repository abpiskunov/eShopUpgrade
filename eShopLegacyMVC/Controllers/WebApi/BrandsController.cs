using eShopLegacyMVC.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace eShopLegacyMVC.Controllers.WebApi
{
    [Route("api/brands")]
    public class BrandsController : ControllerBase
    {
        private ICatalogService _service;

        public BrandsController(ICatalogService service)
        {
            _service = service;
        }

        // GET api/<controller> and api/<controller>/5 or api/<controller>?id=5
        [HttpGet("{id:int?}")]
        public IActionResult Get(int? id)
        {
            var brands = _service.GetCatalogBrands();
            if (id == null) return Ok(brands);

            var brand = brands.FirstOrDefault(x => x.Id == id);
            if (brand == null) return NotFound();

            return Ok(brand);
        }

        // DELETE api/<controller>/5 or api/<controller>?id=5
        [HttpDelete("{id:int?}")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                // Web API answered 405 with only GET allowed when DELETE had no id
                Response.Headers.Allow = "GET";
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
