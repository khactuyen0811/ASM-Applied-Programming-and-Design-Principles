using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SIMS.Application.Abstractions;
using SIMS.Application.Dtos;

namespace SIMS.Controllers
{
    [Authorize]
    public class TimetableController : Controller
    {
        private readonly ITimetableService _timetableService;

        public TimetableController(ITimetableService timetableService)
        {
            _timetableService = timetableService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(
            string? term,
            string? type,
            CancellationToken cancellationToken = default)
        {
            var terms = await _timetableService.GetTermsAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(term))
            {
                term = terms.FirstOrDefault();
            }

            var sessionType = string.IsNullOrWhiteSpace(type) ? "all" : type.Trim();
            var entries = await _timetableService.GetAsync(term, sessionType, cancellationToken);

            ViewData["Terms"] = terms;
            ViewData["SelectedTerm"] = term;
            ViewData["SessionType"] = sessionType;
            ViewData["SessionCount"] = entries.Count;
            ViewData["WeeklyHours"] = CalculateWeeklyHours(entries);
            ViewData["CourseCount"] = entries
                .Select(e => e.CourseCode)
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Count();
            ViewData["ConflictCount"] = CountConflicts(entries);
            ViewData["NextClass"] = entries.FirstOrDefault();

            return View(entries);
        }

        private static double CalculateWeeklyHours(IReadOnlyList<TimetableEntryDto> entries)
        {
            var total = 0d;
            foreach (var entry in entries)
            {
                if (TryParseTime(entry.StartTime, out var start) && TryParseTime(entry.EndTime, out var end) && end > start)
                {
                    total += (end - start).TotalHours;
                }
            }

            return Math.Round(total, 1);
        }

        private static int CountConflicts(IReadOnlyList<TimetableEntryDto> entries)
        {
            var conflicts = 0;

            foreach (var group in entries.GroupBy(e => e.DayOfWeek, StringComparer.OrdinalIgnoreCase))
            {
                var sessions = group.ToList();
                for (var i = 0; i < sessions.Count; i++)
                {
                    if (!TryParseTime(sessions[i].StartTime, out var start) || !TryParseTime(sessions[i].EndTime, out var end))
                    {
                        continue;
                    }

                    for (var j = i + 1; j < sessions.Count; j++)
                    {
                        if (!TryParseTime(sessions[j].StartTime, out var otherStart) || !TryParseTime(sessions[j].EndTime, out var otherEnd))
                        {
                            continue;
                        }

                        if (start < otherEnd && otherStart < end)
                        {
                            conflicts++;
                        }
                    }
                }
            }

            return conflicts;
        }

        private static bool TryParseTime(string value, out TimeSpan time)
        {
            return TimeSpan.TryParse(value, out time);
        }
    }
}
