namespace Zolution2.Application.Features
{
    using MediatR;
    using Zolution2.Application.Interfaces;
    using Zolution2.Domain.Entities;

    public record GetBudgetListQuery : IRequest<IReadOnlyList<Budget>>;
    internal class GetBudgetListQueryHandler : IRequestHandler<GetBudgetListQuery, IReadOnlyList<Budget>>
    {
        private readonly IRepository<Budget> budgetRepository = null!;
        public GetBudgetListQueryHandler(IRepository<Budget> budgetRepository)
        {
            this.budgetRepository = budgetRepository;
        }

        public async Task<IReadOnlyList<Budget>> Handle(GetBudgetListQuery request, CancellationToken cancellationToken)
        {
            // This is the use case logic: simply fetch all budgets
            var budgets = await budgetRepository.ListAllAsync(0, cancellationToken);
            return budgets;
        }
    }
}
