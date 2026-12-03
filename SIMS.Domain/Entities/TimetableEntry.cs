using System.ComponentModel.DataAnnotations;

namespace SIMS.Domain.Entities
{
    public class TimetableEntry
    {
        public int Id { get; set; }

        [Required, StringLength(20)]
        public string CourseCode { get; set; } = string.Empty;

        [Required, StringLength(150)]
        public string CourseName { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string DayOfWeek { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string StartTime { get; set; } = string.Empty;

        [Required, StringLength(10)]
        public string EndTime { get; set; } = string.Empty;

        [StringLength(120)]
        public string Room { get; set; } = string.Empty;

        [StringLength(120)]
        public string Instructor { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string SessionType { get; set; } = "Lecture";

        [StringLength(40)]
        public string Term { get; set; } = "Fall 2026";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
