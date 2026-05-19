using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;

using TANDJLibrary.Ordering.Application.DTOs;

using TANDJLibrary.Ordering.Application.Services;

using TANDJLibrary.Shared.Exceptions;



namespace TANDJLibrary.Ordering.WebApi.Controllers;



[ApiController]

[Route("api/orders")]

[Authorize]

[Produces("application/json")]

public class OrdersController(OrderService orderService) : ControllerBase

{

    /// <summary>Places a new order with explicit lines (book id, quantity, price from catalog)</summary>

    /// <param name="request">Order lines with book id, quantity and price</param>

    /// <param name="ct">Cancellation token</param>

    [HttpPost]

    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<OrderDto>> PlaceOrder([FromBody] PlaceOrderRequest request, CancellationToken ct)

    {

        var order = await orderService.PlaceOrderAsync(User.GetUserId(), request, ct);

        return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);

    }



    /// <summary>Places an order from the current user cart (prices loaded from catalog; cart is cleared)</summary>

    /// <param name="ct">Cancellation token</param>

    [HttpPost("from-cart")]

    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status201Created)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status400BadRequest)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<OrderDto>> PlaceOrderFromCart(CancellationToken ct)

    {

        var order = await orderService.PlaceOrderFromCartAsync(User.GetUserId(), ct);

        return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);

    }



    /// <summary>Gets an order by id</summary>

    /// <param name="id">Order id</param>

    /// <param name="ct">Cancellation token</param>

    [HttpGet("{id:guid}")]

    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken ct)

    {

        var order = await orderService.GetOrderByIdAsync(id, ct);

        return Ok(order);

    }



    /// <summary>Gets all orders for the current user</summary>

    /// <param name="ct">Cancellation token</param>

    [HttpGet]

    [ProducesResponseType(typeof(IEnumerable<OrderDto>), StatusCodes.Status200OK)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<IEnumerable<OrderDto>>> GetUserOrders(CancellationToken ct)

    {

        var orders = await orderService.GetUserOrdersAsync(User.GetUserId(), ct);

        return Ok(orders);

    }



    /// <summary>Gets order line items for an order</summary>

    /// <param name="id">Order id</param>

    /// <param name="ct">Cancellation token</param>

    [HttpGet("{id:guid}/lines")]

    [ProducesResponseType(typeof(IEnumerable<OrderLineDto>), StatusCodes.Status200OK)]

    [ProducesResponseType(typeof(ErrorResponse), StatusCodes.Status404NotFound)]

    [ProducesResponseType(StatusCodes.Status401Unauthorized)]

    public async Task<ActionResult<IEnumerable<OrderLineDto>>> GetLines(Guid id, CancellationToken ct)

    {

        var order = await orderService.GetOrderByIdAsync(id, ct);

        return Ok(order.Lines);

    }

}

