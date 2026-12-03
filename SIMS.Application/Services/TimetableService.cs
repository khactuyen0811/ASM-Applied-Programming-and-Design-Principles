using SIMS.Application.Abstractions;
using SIMS.Application.Dtos;
using SIMS.Domain.Abstractions;
using SIMS.Domain.Entities;

namespace SIMS.Application.Services
{
    public sealed class TimetableService : ITimetableService
    {
        private static readonly string[] DayOrder =
        {
            "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday"
        };

        private readonly ITimetableRepository _timetable;

        public TimetableService(ITimetableRepository timetable)
        {
            _timetable = timetable;
        }

        public async Task<IReadOnlyList<TimetableEntryDto>> GetAsync(
            string? term,
            string? sessionType,
            CancellationToken cancellationToken = default)
        {
            var all = await _timetable.GetAllAsync(cancellationToken);

            IEnumerable<TimetableEntry> query = all;

            if (!string.IsNullOrWhiteSpace(term))
            {
                query = query.Where(e => string.Equals(e.Term, term.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrWhiteSpace(sessionType) && !string.Equals(sessionType, "all", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(e => string.Equals(e.SessionType, sessionType.Trim(), StringComparison.OrdinalIgnoreCase));
            }

            return query
                .OrderBy(e => DayIndex(e.DayOfWeek))
                .ThenBy(e => ParseTime(e.StartTime))
                .ThenBy(e => e.CourseCode, StringComparer.OrdinalIgnoreCase)
                .Select(Map)
                .ToList();
        }

        public async Task<IReadOnlyList<string>> GetTermsAsync(CancellationToken cancellationToken = default)
        {
            var all = await _timetable.GetAllAsync(cancellationToken);

            return all
                .Select(e => e.Term)
                .Where(t => !string.IsNullOrWhiteSpace(t))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderByDescending(t => t, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }

        private static TimetableEntryDto Map(TimetableEntry entry)
        {
            return new TimetableEntryDto(
                entry.Id,
                entry.CourseCode,
                entry.CourseName,
                entry.DayOfWeek,
                entry.StartTime,
                entry.EndTime,
                entry.Room,
                entry.Instructor,
                entry.SessionType,
                entry.Term);
        }

        private static int DayIndex(string day)
        {
            var index = Array.FindIndex(DayOrder, d => string.Equals(d, day, StringComparison.OrdinalIgnoreCase));
            return index < 0 ? int.MaxValue : index;
        }

        private static TimeSpan ParseTime(string value)
        {
            return TimeSpan.TryParse(value, out var time) ? time : TimeSpan.MaxValue;
        }
    }
}
