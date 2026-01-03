using Azure;
using Azure.Core;
using FluentResults;
using FluentResults.Extensions.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore.Metadata;
using ShopFast.Api.Extensions;
using ShopFast.Api.Request;
using ShopFast.Api.Utils;
using ShopFast.Application.DTOs;
using ShopFast.Application.DTOs.Product;
using ShopFast.Application.Filters;
using ShopFast.Application.UseCases.Product.Request.Command;
using ShopFast.Application.UseCases.Product.Request.Query;
using System.Dynamic;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShopFast.Api.Controllers
{
    /// <summary>
    /// Controller for managing products in the ShopFast application.
    /// Handles operations such as retrieving, creating, updating, and deleting products.
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class ProductController : ControllerBase
    {
        private readonly ILogger<ProductController> _logger;
        private readonly IMediator _mediator;
        private readonly IOutputCacheStore _outputCacheStore;
        private const string cache = "ProductCache";
        /// <summary>
        /// Constructor for ProductController.
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="mediator"></param>
        public ProductController(
                 ILogger<ProductController> logger,
                 IMediator mediator,
                 IOutputCacheStore outputCacheStore
             )
        {
            _logger = logger;
            _mediator = mediator;
            _outputCacheStore = outputCacheStore;
        }

        // GET: api/<ProductController>
        /// <summary>
        /// Retrieve a list of all products.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to retrieve a comprehensive list of all products available in the system
        /// </remarks>
        /// <response code="200">
        /// The request was successful, and the list of products is returned in the response body.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <returns>
        /// A list of products, each represented by a ProductDTO containing its ID, title, description, SKU, price, associated categories, and image URLs.
        /// </returns>
        [HttpGet]
        [OutputCache(Tags = [cache])]
        [AllowAnonymous]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<List<ProductDTO>>> Get([FromQuery] FilterProduct filterProduct)
        {
            var products = await _mediator.Send(new GetProductsQuery()
            {
                FilterProduct = filterProduct
            });
            HttpContext.InsertTotalRecordInHeader(products.Total);
            return Ok(products);
        }

        // GET api/<ProductController>/5
        /// <summary>
        /// Retrieve a product by its unique identifier.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to retrieve detailed information about a specific product using its unique identifier (ID). The ID should be provided as a path parameter in the URL. The response will include all relevant details about the product
        /// </remarks>
        /// <response code="200">
        /// The product was successfully retrieved.
        /// </response>
        /// <response code="404">
        /// The specified product was not found.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="slug"></param>
        /// <returns>
        /// A detailed representation of the product, including its ID, title, description, SKU, price, associated categories, and image URLs.
        /// </returns>
        [HttpGet("{slug}", Name = "GetProductSlug")]
        [AllowAnonymous]
        [OutputCache(Tags = [cache])]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductDTO>> Get(string slug)
        {
            var result = await _mediator.Send(new GetProductQuery()
            {
                Slug = slug
            });
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);
        }

        /// <summary>
        /// Create a new product with associated categories and images.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to create a new product by providing details
        /// </remarks>
        /// <response code="201">
        /// The product was successfully created.
        /// </response>
        /// <response code="400">
        /// The request data is invalid or incomplete.
        /// </response>
        /// <response code="404">
        /// The specified categories were not found.
        /// </response>
        /// <response code="403">
        /// The user is not authorized to create a product.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> Post([FromBody] CreateProductDTO request)
        {

            var command = new CreateProductCommand { CreateProductDTO = request };
            var result = await _mediator.Send(command);


            if (result.IsFailed)
                return result.ToActionResult();
            await _outputCacheStore.EvictByTagAsync(cache,default);
            return CreatedAtRoute("GetProductSlug", new { slug = result.Value.Slug }, result.Value);
        }

        /// <summary>
        /// Upload an image for a specific product.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to upload an image file for a specific product identified by its unique identifier (ID). The image file should be provided as a form-data parameter in the request. The response will indicate whether the upload was successful or if there were any issues.
        /// </remarks>
        /// <response code="204">
        /// The image was successfully uploaded.
        /// </response>
        /// <response code="400">
        /// The request data is invalid or incomplete.
        /// </response>
        /// <response code="404">
        /// The specified product was not found.
        /// </response>
        /// <response code="403">
        /// The user is not authorized to upload an image for the product.
        /// </response>
        /// <response code="401">
        /// The user is not authenticated.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="id"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        [HttpPost("{id:guid}/image")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> ProductImage(Guid id, List<IFormFile> file)
        {

            var command = new UploadProductImageCommand
            {
                ProductId = id,
                FileDto = file.Select(file => new FileUploadDTO
                {
                    FileName = file.FileName,
                    Content = file.OpenReadStream()
                }).ToList()
            };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
                return result.ToActionResult();
            await _outputCacheStore.EvictByTagAsync(cache, default);

            return NoContent();
        }


        // PATCH api/<ProductController>/5
        /// <summary>
        /// Update an existing product's details.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to update the details of an existing product by providing its unique identifier (ID) and the updated information. The ID should be provided as a path parameter in the URL, and the updated details should be included in the request body. The response will indicate whether the update was successful or if there were any issues.
        /// </remarks>
        /// <response code="204">
        /// The product was successfully updated.
        /// </response>
        /// <response code="400">
        /// The request data is invalid or incomplete.
        /// </response>
        /// <response code="404">
        /// The specified product was not found.
        /// </response>
        /// <response code="403">
        /// The user is not authorized to update the product.
        /// </response>
        /// <param name="id"></param>
        /// <param name="value"></param>
        [HttpPatch("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> Patch(
            Guid id,
            [FromBody] JsonPatchDocument<UpdateProductDto> patchDoc)
                {
                    if (patchDoc == null)
                        return BadRequest();

                    var command = new UpdateProductCommand
                    {
                        ProductId = id,
                        PatchDoc = patchDoc
                    };

                    var result = await _mediator.Send(command);

                    if (result.IsFailed)
                        return result.ToActionResult();

                    return NoContent();
        }


        // DELETE api/<ProductController>/5
        /// <summary>
        /// Delete a product by its unique identifier.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to delete a specific product from the system using its unique identifier (ID).
        /// </remarks>
        /// <response code="204">
        /// The product was successfully deleted.
        /// </response>
        /// <response code="404">
        /// The specified product was not found.
        /// </response>
        /// <response code="401">
        /// The user is not authenticated.
        /// </response>
        /// <response code="403">
        /// The user is not authorized to delete the product.
        /// </response>
        /// <response code="500">
        /// There was an internal server error while processing the request.
        /// </response>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status403Forbidden)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Delete(Guid id)
        {
            var command = new DeleteProductCommand() { Id = id };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            await _outputCacheStore.EvictByTagAsync(cache, default);
            return NoContent();
        }
    }
}