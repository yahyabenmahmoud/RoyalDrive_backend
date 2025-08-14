using Application.Features.CarsFeature.Commands;
using Application.Features.CarsFeature.Queries;
using Application.Features.CarsFeature.Validators;
using Application.Setting;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace API.Controllers
{
    [Route("api/car")]
    [ApiController]
    public class CarController : ControllerBase
    { 
        private readonly IMediator mediator;

        public CarController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult> Add(AddCarCommand cmd)
        {
            try
            {
                ResponseHttp AddCustomerResult;
                AddCarCommandValidator validator = new();

                AddCustomerResult = validator.Validate(new ValidationContext<AddCarCommand>(cmd));

                if (AddCustomerResult.Status == StatusCodes.Status400BadRequest)
                {
                    return BadRequest(AddCustomerResult);
                }

                AddCustomerResult = await this.mediator.Send(cmd);

                return Ok(AddCustomerResult);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPut("")]
        public async Task<ActionResult> Update([FromBody] UpdateCarCommand cmd)
        {
            try
            {
                // Check if model binding succeeded
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                        );
                    return BadRequest(new { ModelState = errors });
                }

                ResponseHttp updateCustomerResult;
                UpdateCarCommandValidator validator = new();

                updateCustomerResult = validator.Validate(new ValidationContext<UpdateCarCommand>(cmd));

                if (updateCustomerResult.Status == StatusCodes.Status400BadRequest)
                {
                    return BadRequest(updateCustomerResult);
                }

                updateCustomerResult = await this.mediator.Send(cmd);

                return Ok(updateCustomerResult);
            }
            catch (JsonException jsonEx)
            {
                return BadRequest($"JSON parsing error: {jsonEx.Message}");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(Guid id)
        {
            var result = await this.mediator.Send(new DeleteCarCommand(id));
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> Get(Guid id)
        {
            GetCarByIdNewQuery qr = new(id);
            var result = await this.mediator.Send(qr);

            return Ok(result);
        }
        [HttpGet("")]
        public async Task<ActionResult> Get(int? pageNumber, int? pageSize)
        {
            ResponseHttp result = await this.mediator.Send(new GetAllCarsQuery(pageNumber, pageSize));

            return Ok(result);
        }
    }
}
