using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using TANDJLibrary.Ordering.Application.DTOs;

using TANDJLibrary.Ordering.Application.Services;

using TANDJLibrary.Shared.Exceptions;



namespace TANDJLibrary.Ordering.WebApi.Controllers;



[ApiController]

[Route("api/cart")]

[Authorize]

[Produces("application/json")]

public class CartController(OrderService orderService) : ControllerBase

{

    /// <summary>Gets the shopping cart for the current user (one cart per user, created on first use)</summary>

    /// <param name="ct">Cancellation token</param>

    [HttpGet]

    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<CartDto>> GetCart(CancellationToken ct) =>

        Ok(await orderService.GetCartAsync(User.GetUserId(), ct));



    /// <summary>Adds a book to the cart; repeat POST with the same bookId increases quantity</summary>

    /// <param name="request">Book id and quantity</param>

    /// <param name="ct">Cancellation token</param>

    [HttpPost]

    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<CartDto>> AddToCart([FromBody] AddToCartRequest request, CancellationToken ct) =>

        Ok(await orderService.AddToCartAsync(User.GetUserId(), request, ct));



    /// <summary>Removes a book from the shopping cart</summary>

    /// <param name="bookId">Book id to remove</param>

    /// <param name="ct">Cancellation token</param>

    [HttpDelete("{bookId:guid}")]

    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<CartDto>> RemoveFromCart(Guid bookId, CancellationToken ct) =>

        Ok(await orderService.RemoveFromCartAsync(User.GetUserId(), bookId, ct));

}

