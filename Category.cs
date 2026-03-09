using System.Collections.Generic;

namespace ExpenseTrackerAPI.Models
{
    public class Category
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public List<Expense>? Expenses { get; set; }
    }
}