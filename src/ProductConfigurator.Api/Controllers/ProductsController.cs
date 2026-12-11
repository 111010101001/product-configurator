using System.ComponentModel.DataAnnotations;
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using ProductConfigurator.Api.Dtos;
using ProductConfigurator.Api.Services;

namespace ProductConfigurator.Api.Controllers
{
    [Produces("application/json")]
    [ApiController]
    [Route("api/products")]
    [ApiVersion("1.0", Deprecated = true)]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/products")]
    public class ProductsController(ProductService products) : ControllerBase
    {
        [HttpGet, MapToApiVersion("1.0")]
        public async Task<IReadOnlyList<ProductSummaryResponse>> GetAll(CancellationToken ct)
        {
            return await products.GetAllAsync(ct);
        }

        [HttpGet, MapToApiVersion("2.0")]
        [ProducesResponseType<PagedResponse<ProductSummaryResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
        public async Task<PagedResponse<ProductSummaryResponse>> GetPage(
            [FromQuery, Range(1, 10_000)] int page = 1,
            [FromQuery, Range(1, 100)] int pageSize = 20,
            CancellationToken ct = default)
            => await products.GetPageAsync(page, pageSize, ct);

        [ProducesResponseType<ProductDetailsResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [HttpGet("{productId:int}")]
        public async Task<ActionResult<ProductDetailsResponse>> GetById(int productId, CancellationToken ct)
        {
            var product = await products.GetByIdAsync(productId, ct);
            if (product is null)
                return NotFound();

            return product;
        }

        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProductDetailsResponse>(StatusCodes.Status201Created)]
        [HttpPost]
        public async Task<ActionResult<ProductDetailsResponse>> Create(ProductRequest request, CancellationToken ct)
        {
            var created = await products.CreateAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { productId = created.Id }, created);
        }


        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> Update(int productId, ProductRequest request, CancellationToken ct)
        {
            var result = await products.UpdateAsync(productId, request, ct);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
        [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
        [HttpDelete("{productId:int}")]
        public async Task<IActionResult> Delete(int productId, CancellationToken ct)
        {
            var result = await products.DeleteAsync(productId, ct);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
