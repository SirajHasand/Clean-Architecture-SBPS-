using Afmis.Application.Common.Dtos;
using Afmis.Application.customer.commands;
using Afmis.Domain.Entities;
using Afmis.Domain.Repositories;
using MediatR;

namespace Afmis.Application.customer.handlers
{
    public class DeleteCustomerCommandHandler : IRequestHandler<DeleteCustomerCommand, ResponseDto<bool>>
    {
        private readonly ICustomerRepository _repo;
        public DeleteCustomerCommandHandler(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<bool>> Handle(DeleteCustomerCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _repo.GetById(request.Id);
                if (entity == null)
                {
                    return Task.FromResult(new ResponseDto<bool>
                    {
                        Success = false,
                        Message = "Customer not found"
                    });
                }

                var result = _repo.Delete(entity);
                return Task.FromResult(new ResponseDto<bool>
                {
                    Success = result,
                    Message = result ? "Customer deleted successfully" : "Delete failed",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return Task.FromResult(new ResponseDto<bool>
                {
                    Success = false,
                    Message = $"Delete error: {ex.Message}"
                });
            }
        }
    }
}