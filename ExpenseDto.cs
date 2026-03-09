namespace ExpenseTrackerAPI.DTOs
{
    public class ExpenseDto
    {
        public required string Title { get; set; }

        public decimal Amount { get; set; }

        public int CategoryId { get; set; }
    }
}