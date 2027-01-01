
using MediatR;

namespace EventRelay.Application.Customers.Commands.CreateCustomer;

public record CreateCustomerCommand(
    string Name,
    string Email
) : IRequest<Guid>;
