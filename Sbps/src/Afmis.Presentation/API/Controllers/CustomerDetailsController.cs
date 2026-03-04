using Microsoft.AspNetCore.Mvc;
using MediatR;
using System.Threading.Tasks;
using Afmis.Application.customerDetails.Dtos;
using Afmis.Application.customerDetails.commands;
using Afmis.Application.Common.Dtos;
using Afmis.Domain.Entities;

namespace Afmis.Presentation.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CustomerDetailsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerDetailsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetCustomerDetailsListQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetCustomerDetailsByIdQuery { Id = id });
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpGet("customer/{customerId}")]
        public async Task<IActionResult> GetByCustomer(int customerId)
        {
            var result = await _mediator.Send(new GetCustomerDetailsByCustomerIdQuery { CustomerId = customerId });
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateCustomerDetailsDto dto)
        {
            var command = new CreateCustomerDetailsCommand
            {
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                CustomerId = dto.CustomerId
            };
            var result = await _mediator.Send(command);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDetailsDto dto)
        {
            var command = new UpdateCustomerDetailsCommand
            {
                Id = id,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                CustomerId = dto.CustomerId
            };
            var result = await _mediator.Send(command);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCustomerDetailsCommand { Id = id });
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }
}