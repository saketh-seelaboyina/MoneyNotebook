using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoneyNotebookWeb.Data;
using MoneyNotebookWeb.Models.Entities;

namespace MoneyNotebookWeb.Controllers
{
    public class MoneyEntriesController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public MoneyEntriesController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public IActionResult Index()
        {
            return View();
        }

        // LIST: /MoneyEntries/MoneyEntryList
        [HttpGet]
        public async Task<IActionResult> MoneyEntryList(string? range = "today")
        {
            var (start, end, label) = GetRange(DateTime.Now, range ?? "today");

            //if (range == "custom" && startDate.HasValue && endDate.HasValue)
            //{
            //    start = startDate.Value.Date;
            //    end = endDate.Value.Date;
            //    label = $"Custom ({start:dd-MM-yyyy} to {end:dd-MM-yyyy})";
            //}

            IQueryable<MoneyEntry> query = dbContext.MoneyEntries;

            if(start is not null && end is not null)
            {
                var startDo = DateOnly.FromDateTime(start.Value.Date);
                var endDo = DateOnly.FromDateTime(end.Value.Date);

                query = query.Where(x => x.Date >= startDo && x.Date <= endDo);
            }

            var items = await query
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.Time)
                .ToListAsync();

            // Calculate total
            ViewBag.TotalAmount = items.Sum(x => x.Amount);

            ViewBag.Range = label;
            ViewBag.RangeKey = range;
            //ViewBag.StartDate = startDate?.ToString("dd-MM-yyyy");
            //ViewBag.EndDate = endDate?.ToString("dd-MM-yyyy");

            return View(items);
        }

        private static (DateTime? start, DateTime? end, string label) GetRange(DateTime now, string range)
        {
            // Strip time; we only compare by Date
            var today = now.Date;

            // Week start = Monday
            int deltaToMonday = ((int)today.DayOfWeek + 6) % 7; // Monday=0, Sunday=6
            var weekStart = today.AddDays(-deltaToMonday);
            var weekEnd = weekStart.AddDays(6);

            // This month
            var monthStart = new DateTime(today.Year, today.Month, 1);
            var monthEnd = monthStart.AddMonths(1).AddDays(-1);

            // This year
            var yearStart = new DateTime(today.Year, 1, 1);
            var yearEnd = new DateTime(today.Year, 12, 31);

            switch ((range ?? "").Trim().ToLowerInvariant())
            {
                case "today":
                default:
                    return (today, today, "Today");

                case "yesterday":
                    var y = today.AddDays(-1);
                    return (y, y, "Yesterday");

                case "week":
                    return (weekStart, weekEnd, "This Week");

                case "month":
                    return (monthStart, monthEnd, "This Month");

                case "year":
                    return (yearStart, yearEnd, "This Year");

                case "prevweek":
                    var prevWeekEnd = weekStart.AddDays(-1);
                    var prevWeekStart = prevWeekEnd.AddDays(-6);
                    return (prevWeekStart, prevWeekEnd, "Previous Week");

                case "prevmonth":
                    var prevMonthEnd = monthStart.AddDays(-1);
                    var prevMonthStart = new DateTime(prevMonthEnd.Year, prevMonthEnd.Month, 1);
                    return (prevMonthStart, prevMonthEnd, "Previous Month");

                case "prevyear":
                    var prevYear = today.Year - 1;
                    var pYearStart = new DateTime(prevYear, 1, 1);
                    var pYearEnd = new DateTime(prevYear, 12, 31);
                    return (pYearStart, pYearEnd, "Previous Year");

                case "all":
                    return (null, null, "All");
            }
        
        }

            // ============ CREATE ============
            // GET: /MoneyEntries/CreateMoneyEntry
            [HttpGet]
        public IActionResult CreateMoneyEntry()
        {
            // Pre-fill today's date/time
            var vm = new MoneyEntry
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                Time = TimeOnly.FromDateTime(DateTime.Now)
            };
            return View(vm);
        }

        // POST: /MoneyEntries/CreateMoneyEntry
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateMoneyEntry(MoneyEntry model)
        {
            if (!ModelState.IsValid)
                return View(model); // redisplay form with validation errors

            dbContext.MoneyEntries.Add(model);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(MoneyEntryList));
        }

        // ============ EDIT ============
        // GET: /MoneyEntries/EditMoneyEntry/5
        [HttpGet]
        public async Task<IActionResult> EditMoneyEntry(int id)
        {
            var entity = await dbContext.MoneyEntries.FindAsync(id);
            if (entity == null) return NotFound();

            return View(entity);
        }

        // POST: /MoneyEntries/EditMoneyEntry
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditMoneyEntry(MoneyEntry model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Track and update the row
            dbContext.MoneyEntries.Update(model);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(MoneyEntryList));
        }

        // GET: /MoneyEntries/DeleteMoneyEntry/5
        [HttpGet]
        public async Task<IActionResult> DeleteMoneyEntry(int id)
        {
            var entity = await dbContext.MoneyEntries.FindAsync(id);
            if (entity == null) return NotFound();

            dbContext.MoneyEntries.Remove(entity);
            await dbContext.SaveChangesAsync();

            return RedirectToAction(nameof(MoneyEntryList));
        }
    }
}
