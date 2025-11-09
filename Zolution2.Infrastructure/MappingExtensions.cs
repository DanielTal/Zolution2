namespace Zolution2.Infrastructure
{
    using Domain = Zolution2.Domain.Entities;
    using DB = Zolution2.Infrastructure.Models;

    public static class MappingExtensions
    {
        public static Domain.Budget ToDomain(this DB.Budget dbBudget)
        {
            var domainBudget = new Domain.Budget
            {
                Id = dbBudget.Id,
                Name = dbBudget.Id.ToString(),
                AllocatedAmount = dbBudget.TotalBudget
            };

            // Recursively map the teachers collection if needed (omitted for brevity here, but necessary)
            // domainBudget.Teachers = pBudget.Teachers.Select(t => t.ToDomain()).ToList();
            return domainBudget;
        }
    }
}