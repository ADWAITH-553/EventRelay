
using EventRelay.Application.Customers.DTOs;
using MediatR;

namespace EventRelay.Application.Customers.Queries.GetCustomer;

public record GetCustomerQuery(
    Guid Id
) : IRequest<CustomerDto?>;
