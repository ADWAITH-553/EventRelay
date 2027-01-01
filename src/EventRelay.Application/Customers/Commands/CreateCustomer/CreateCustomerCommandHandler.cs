
using EventRelay.Application.Common.Interfaces;
using EventRelay.Domain.Customers;
using MediatR;

namespace EventRelay.Application.Customers.Commands.CreateCustomer;

public class CreateCustomerCommandHandler
    : IRequestHandler<CreateCustomerCommand, Guid>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateCustomerCommandHandler(
        IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(
        CreateCustomerCommand request,
        CancellationToken cancellationToken)
    {
        var customer = new Customer(
            request.Name,
            request.Email);

        await _unitOfWork.RunSaveAsync(
            customer,
            cancellationToken);

        return customer.Id;
    }
}
