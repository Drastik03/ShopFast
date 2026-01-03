using FluentResults.Extensions.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopFast.Application.DTOs.Favorites;
using ShopFast.Application.UseCases.Favorites.Handler.Command;
using ShopFast.Application.UseCases.Favorites.Request.Command;
using ShopFast.Application.UseCases.Favorites.Request.Query;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShopFast.Api.Controllers
{
    /// <summary>
    /// API controller for managing user favorites.
    /// This controller provides endpoints to add, remove, and retrieve favorite items for users.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class FavoriteController : ControllerBase
    {
        private readonly IMediator _mediator;
        /// <summary>
        /// Constructor for FavoriteController
        /// </summary>
        /// <param name="mediator"></param>
        public FavoriteController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/<FavoriteController>
        /// <summary>
        /// Retrieves a list of favorite items.
        /// </summary>
        /// <remarks>
        /// This endpoint allows you to retrieve a comprehensive list of all products available in the system
        /// </remarks>
        /// <response code="200">Returns the list of favorite items.</response>
        /// <response code="403">If the user is not authorized to access this resource.</response>
        /// <reponse code="401">If the user is unauthorized.</reponse>
        /// <response code="500">If there was an internal server error.</response>
        /// <returns>A list of favorite item identifiers.</returns>
        [HttpGet]
        public async Task<ActionResult<List<FavoriteDto>>> Get()
        {
            var query = new FavoriteProductQuery();
            var result = await _mediator.Send(query);
            if(!result.IsSuccess)
            {
                return result.ToActionResult();
            }
            return Ok(result.Value);

        }

        // POST api/<FavoriteController>
        /// <summary>
        /// Adds a new item to the user's favorites.
        /// </summary>
        /// <remarks>
        /// This endpoint allows users to add a new item to their list of favorites by providing the necessary details in the request body.
        /// </remarks>
        /// <resonse code="201">Indicates that the favorite item was successfully added.</response>
        /// <response code="400">If the request body is invalid or missing required fields.</response>
        /// <response code="403">If the user is not authorized to access this resource.</response>
        /// <response code="401">If the user is unauthorized.</response>
        /// <response code="500">If there was an internal server error.</response>
        /// <param name="favoriteDTO"></param>
        /// <returns>
        /// An ActionResult indicating the outcome of the operation.
        /// </returns>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Post([FromBody] CreateFavoriteDTO favoriteDTO)
        {
            var command = new AddFavoriteCommand { FavoriteDTO = favoriteDTO };
            var result = await _mediator.Send(command);
            if(!result.IsSuccess)
            {
                return BadRequest(result.Errors);
            }
            return Ok();
        }

        // DELETE api/<FavoriteController>/5
        /// <summary>
        /// Removes an item from the user's favorites by its identifier. 
        /// </summary>
        /// <remarks>
        /// This endpoint allows users to remove a specific item from their list of favorites by providing the item's identifier in the URL.
        /// </remarks>
        /// <response code="204">Indicates that the favorite item was successfully removed.</response>
        /// <response code="403">If the user is not authorized to access this resource.</response>
        /// <response code="401">If the user is unauthorized.</response>
        /// <response code="500">If there was an internal server error.</response>
        /// <param name="id">
        /// The identifier of the favorite item to be removed.
        /// </param>
        /// <returns></returns>
        [HttpDelete("{id:guid}")]
        public async Task<ActionResult> Delete(Guid id)
        {
            var command = new DeleteFavoriteProductCommand { ProductId = id };
            var result = await _mediator.Send(command);
            if(!result.IsSuccess)
            {
                return result.ToActionResult();
            }
            return NoContent();
        }
    }
}
