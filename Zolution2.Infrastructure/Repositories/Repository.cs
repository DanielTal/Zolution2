namespace Zolution2.Infrastructure.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using System.Collections.Generic;
    using Zolution2.Application.Interfaces;
    using Zolution2.Domain.Entities;
    using Zolution2.Infrastructure.Persistence;

    public class Repository<T> : IRepository<T> where T : BaseEntity
    {
        private readonly YuvalEducationprodContext dbContext;
        private readonly static int PageSize = 50;

        public Repository(YuvalEducationprodContext context)
        {
            this.dbContext = context;
        }

        public async Task<IReadOnlyList<T>> ListAllAsync(int lastId, CancellationToken cancellationToken = default)
        {
            if (typeof(T) == typeof(Budget))
            {
                var dbBudgets = await dbContext.Budgets.AsNoTracking().Where(p => p.Id > lastId).OrderBy(x => x.Id).Take(PageSize).ToListAsync(cancellationToken);
                var domainBudgets = dbBudgets.Select(p => p.ToDomain()).Cast<T>().ToList().AsReadOnly();
                return domainBudgets;
            }
            throw new NotImplementedException("Mapping not yet implemented for this entity type");
        }
    }
}