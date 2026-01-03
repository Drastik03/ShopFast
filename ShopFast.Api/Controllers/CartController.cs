using FluentResults.Extensions.AspNetCore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ShopFast.Api.Utils;
using ShopFast.Application.DTOs;
using ShopFast.Application.UseCases.AddCart.Request.Command;
using ShopFast.Application.UseCases.AddCart.Request.Query;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace ShopFast.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly IMediator _mediator;

        public CartController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GET: api/Cart
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<CartDTO>> Get()
        {
            var query = new ProductsCartQuery();
            var result = await _mediator.Send(query);
            return result.ToActionResult();
        }


        // POST api/<CartController>
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Post([FromBody] AddCartDto addCartDto)
        {
            var command = new AddProductToCartCommand { AddCartDto = addCartDto };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return Created();
        }

        // PUT api/<CartController>/5
        [HttpPut("{id}")]
        public Task<ActionResult> Put(int id, [FromBody] string value)
        {
            return Task.FromResult<ActionResult>(NoContent());
        }

        // DELETE api/<CartController>/5
        [HttpDelete("clear")]
        public async Task<ActionResult> Delete()
        {
            var command = new ClearCartaItemsQuery();
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return NoContent();
        }
        [HttpDelete("remove-item/{cartId}/{cartItemId}")]
        public async Task<ActionResult> RemoveItemFromCart(long cartId, Guid cartItemId)
        {
            var command = new RemoveItemCartQuery { CartId = cartId, CartItemId = cartItemId };
            var result = await _mediator.Send(command);
            if (result.IsFailed)
            {
                return result.ToActionResult();
            }
            return NoContent();
        }
    }
}
