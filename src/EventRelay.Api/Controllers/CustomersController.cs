
using EventRelay.Application.Customers.Commands.CreateCustomer;
using EventRelay.Application.Customers.Queries.GetCustomer;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EventRelay.Api.Controllers;

[ApiController]
[Route("api/customers")]
public class CustomersController : ControllerBase
{
    private readonly ISender _sender;

    public CustomersController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost]
    public async Task<IActionResult> CreateCustomer(
        [FromBody] CreateCustomerCommand command,
        CancellationToken cancellationToken)
    {
        var customerId = await _sender.Send(
            command, cancellationToken);

        return CreatedAtAction(
            nameof(GetCustomer),
            new { id = customerId },
            new { id = customerId });
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetCustomer(
        Guid id,
        CancellationToken cancellationToken)
    {
        var customer = await _sender.Send(
            new GetCustomerQuery(id),
            cancellationToken);

        if (customer is null)
            return NotFound();

        return Ok(customer);
    }
}
