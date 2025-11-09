namespace Zolution2.Domain.Entities
{
    public class Teacher : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public decimal Cost { get; set; }
        public int BudgetId { get; set; }
        public Budget Budget { get; set; } = null!;
    }
}