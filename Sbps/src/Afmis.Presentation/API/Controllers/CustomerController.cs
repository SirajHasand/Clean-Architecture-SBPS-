using Microsoft.AspNetCore.Mvc;
using MediatR;
using Afmis.Application.Common.Dtos;
using Afmis.Application.customer.Dtos;
using Afmis.Application.customer.commands;
using Afmis.Domain.Entities;
using Afmis.Presentation.API.Controllers.commands;
namespace Afmis.Presentation.API.Controllers
{
    // /customer
    [ApiController]
    [Route("[controller]")]

    public class CustomerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetCustomerListQuery());
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _mediator.Send(new GetCustomerByIdQuery { Id = id });
            if (!result.Success)
                return NotFound(result);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<ResponseDto<Customer>>> CreateCustomer([FromBody] CreateCustomerDto createCustomerDto)
        {
            var command = new CreateCustomerCommand
            {
                Name = createCustomerDto.Name,
                Email = createCustomerDto.Email,
            };
            var result = await _mediator.Send(command);
            if (result.Success)
            {
                return Ok(result);
            }
            else
            {
                return BadRequest(result);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCustomerDto dto)
        {
            var command = new UpdateCustomerCommand
            {
                Id = id,
                Name = dto.Name,
                Email = dto.Email,
                IsDeleted = dto.IsDeleted
            };
            var result = await _mediator.Send(command);
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _mediator.Send(new DeleteCustomerCommand { Id = id });
            if (result.Success)
                return Ok(result);
            return BadRequest(result);
        }
    }}