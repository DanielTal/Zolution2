namespace Zolution2.Domain.Entities
{
    using System.Collections.Generic;
    using System.Linq;
    public class Budget : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal AllocatedAmount { get; set; }
        public ICollection<Teacher> Teachers { get; private set; } = new List<Teacher>();
        public decimal TotalCostOfTeachers => Teachers.Sum(t => t.Cost);
        public decimal RemainingBudget => AllocatedAmount - TotalCostOfTeachers;
        public decimal PercentUsage
        {
            get
            {
                if (AllocatedAmount == 0)
                {
                    return 0; // Avoid divide-by-zero
                }
                return (TotalCostOfTeachers / AllocatedAmount) * 100;
            }
        }
    }
}