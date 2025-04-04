using CleanArchDapper.Application.Interfaces;
using CleanArchDapper.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchDapper.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProdutoController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> Get()
        {
            return Ok(await _productService.ObtemSistema());
        }
    }
}
