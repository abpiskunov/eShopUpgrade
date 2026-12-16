using System;
using System.Collections.Generic;
using System.ComponentModel;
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
        public IActionResult Get(string id)
        {
            if (!TryResolveId(id, out var brandId)) return BadRequest();
            var brands = _service.GetCatalogBrands();
            if (brandId == null) return Ok(brands);

            var brand = brands.FirstOrDefault(x => x.Id == brandId);
            if (brand == null) return NotFound();

            return Ok(brand);
        }
        // A supplied query "id" wins over the route value (even if blank); only the winning value is converted,
        // with the Int32 type converter as Web API 2 did (so "0x3" works). Absent in both places gives null.
        private bool TryResolveId(string routeId, out int? id)
        {
            id = null;
            string raw;
            if (Request.Query.TryGetValue("id", out var q)) raw = q[0];
            else if (!string.IsNullOrEmpty(routeId)) raw = routeId;
            else return true;

            if (string.IsNullOrWhiteSpace(raw)) return false;
            var converter = TypeDescriptor.GetConverter(typeof(int));
            try
            {
                id = (int)converter.ConvertFromInvariantString(raw.Trim());
                return true;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException)
            {
                return false;
            }
        }

        // DELETE api/<controller>/5
        [HttpDelete("{id?}")]
        public IActionResult Delete(string id)
        {
            if (!TryResolveId(id, out var brandId)) return BadRequest();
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
