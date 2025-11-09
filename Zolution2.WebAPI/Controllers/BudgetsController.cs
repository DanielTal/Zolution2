namespace Zolution2.WebAPI.Controllers
{
    using MediatR;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Zolution2.Application.Features;
    using Zolution2.Domain.Entities;

    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]
    public class BudgetsController : ControllerBase
    {
        // Inject the MediatR mediator, which is registered in the Application layer
        private readonly IMediator _mediator;

        public BudgetsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Budget>>> Get()
        {
            // We simply send the Query defined in the Application layer
            var query = new GetBudgetListQuery();
            var budgets = await _mediator.Send(query);
            return Ok(budgets);
        }
    }
}