using Afmis.Application.Common.Dtos;
using Afmis.Domain.Repositories;
using MediatR;
using Afmis.Application.customerDetails.commands;

namespace Afmis.Application.customerDetails.handlers
{
    public class DeleteCustomerDetailsCommandHandler : IRequestHandler<DeleteCustomerDetailsCommand, ResponseDto<bool>>
    {
        private readonly ICustomerDetailsRepository _repo;
        public DeleteCustomerDetailsCommandHandler(ICustomerDetailsRepository repo)
        {
            _repo = repo;
        }

        public Task<ResponseDto<bool>> Handle(DeleteCustomerDetailsCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var entity = _repo.GetById(request.Id);
                if (entity == null)
                {
                    return Task.FromResult(new ResponseDto<bool>
                    {
                        Success = false,
                        Message = "CustomerDetails not found"
                    });
                }

                var result = _repo.Delete(entity);
                return Task.FromResult(new ResponseDto<bool>
                {
                    Success = result,
                    Message = result ? "Deleted successfully" : "Delete failed",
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