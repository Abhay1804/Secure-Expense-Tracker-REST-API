using ExpenseTrackerAPI.Data;
using ExpenseTrackerAPI.DTOs;
using ExpenseTrackerAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Controllers
{
    [ApiController]
    [Route("api/expenses")]
    [Authorize]
    public class ExpensesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ExpensesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult AddExpense(ExpenseDto dto)
        {
            var expense = new Expense
            {
                Title = dto.Title,
                Amount = dto.Amount,
                CategoryId = dto.CategoryId,
                Date = DateTime.Now,
                UserId = 1
            };

            _context.Expenses.Add(expense);
            _context.SaveChanges();

            return Ok(expense);
        }

        [HttpGet("monthly")]
        public IActionResult GetMonthlyExpenses()
        {
            var month = DateTime.Now.Month;

            var expenses = _context.Expenses
                .Include(e => e.Category)
                .Include(e => e.User)
                .Where(e => e.Date.Month == month)
                .ToList();

            return Ok(expenses);
        }

        [HttpGet("report/summary")]
        public IActionResult GetSummary()
        {
            var totalExpenses = _context.Expenses.Sum(e => (decimal?)e.Amount) ?? 0;

            var totalCategories = _context.Categories.Count();

            var currentMonth = DateTime.Now.Month;

            var monthlyExpense = _context.Expenses
                .Where(e => e.Date.Month == currentMonth)
                .Sum(e => (decimal?)e.Amount) ?? 0;

            return Ok(new
            {
                totalExpenses,
                totalCategories,
                monthlyExpense
            });
        }
    }
}