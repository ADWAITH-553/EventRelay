
using EventRelay.Application.Common.Interfaces;
using EventRelay.Application.Customers.DTOs;
using EventRelay.Domain.Customers.Repositories;
using MediatR;

namespace EventRelay.Application.Customers.Queries.GetCustomer;

public class GetCustomerQueryHandler
    : IRequestHandler<GetCustomerQuery, CustomerDto?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerQueryHandler(
        IUnitOfWork unitOfWork,
        ICustomerRepository customerRepository)
    {
        _unitOfWork = unitOfWork;
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> Handle(
        GetCustomerQuery request,
        CancellationToken cancellationToken)
    {
        return await _unitOfWork.RunQueryAsync<CustomerDto?>(
            async ct =>
            {
                var customer = await _customerRepository
                    .GetByIdAsync(request.Id, ct);

                if (customer is null)
                    return null;

                return new CustomerDto(
                    customer.Id,
                    customer.Name,
                    customer.Email,
                    customer.IsActive,
                    customer.CreatedAt,
                    customer.UpdatedAt);
            },
            cancellationToken);
    }
}
