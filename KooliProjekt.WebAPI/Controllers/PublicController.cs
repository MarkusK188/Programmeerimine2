using KooliProjekt.Application.Features.Public;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace KooliProjekt.WebAPI.Controllers
{
    public class PublicController : ApiControllerBase
    {
        private readonly IMediator _mediator;

        public PublicController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("my-worklogs")]
        public async Task<IActionResult> MyWorkLogs()
        {
            var query = new MyWorkLogsQuery();
            var result = await _mediator.Send(query);

            return Result(result);
        }
        [HttpPost("my-worklogs")]
        public async Task<IActionResult> AddMyWorkLog(
     [FromBody] AddMyWorkLogCommand command)
        {
            var result = await _mediator.Send(command);

            return Result(result);
        }
        [HttpDelete("my-worklogs/{id}")]
        public async Task<IActionResult> DeleteMyWorkLog(int id)
        {
            var command = new DeleteMyWorkLogCommand
            {
                Id = id
            };

            var result = await _mediator.Send(command);

            return Result(result);
        }
        [HttpPut("my-worklogs/{id}")]
        public async Task<IActionResult> EditMyWorkLog(
    int id,
    [FromBody] EditMyWorkLogCommand command)
        {
            command.Id = id;

            var result = await _mediator.Send(command);

            return Result(result);
        }
        [HttpGet("my-assignments")]
        public async Task<IActionResult> MyAssignments(
    [FromQuery] int page = 1,
    [FromQuery] int pageSize = 10)
        {
            var query = new MyAssignmentsQuery
            {
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(query);
            return Result(result);
        }
    }
}
