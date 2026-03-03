using Microsoft.AspNetCore.Mvc;
using MediatR;
using Afmis.Application.Common.Dtos;
using afmis.Application.customer.Dtos;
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
        public IActionResult Get()
        {
            return Ok("Customer API is working!");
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
    }}