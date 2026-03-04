
using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using Afmis.Presentation.API.Controllers.commands;
using MediatR;

namespace Afmis.Application.customer.handlers
{
    public class CreateCustomerCommandHandler : IRequestHandler<CreateCustomerCommand, ResponseDto<Customer>>
    {
        private readonly ICustomerRepository _customerRepository;
        public CreateCustomerCommandHandler(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository;
        }
        public Task<ResponseDto<Customer>> Handle(CreateCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var customer = new Customer
                {
                    Name = request.Name,
                    Email = request.Email,
                };
                var createdCustomer = _customerRepository.Insert(customer);
                if (createdCustomer == null)
                {
                    // repository should throw on failure; this is a fallback
                    throw new Exception("Repository returned null when inserting customer.");
                }

                var responseDto = new ResponseDto<Customer>
                {
                   Id = createdCustomer.Id.ToString(),
                    Success = true,
                    Message = "Customer created successfully",
                    Data = createdCustomer
                };
                return Task.FromResult(responseDto);
            }
            catch (Exception ex)
            {
                var failedResponse = new ResponseDto<Customer>
                {
                    Success = false,
                    Message = $"Failed to create customer: {ex.Message}",
                };
                return Task.FromResult(failedResponse);
            }
        }
    }
}