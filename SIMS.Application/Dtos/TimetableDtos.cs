namespace SIMS.Application.Dtos
{
    public sealed class TimetableEntryDto
    {
        public TimetableEntryDto()
        {
        }

        public TimetableEntryDto(
            int id,
            string courseCode,
            string courseName,
            string dayOfWeek,
            string startTime,
            string endTime,
            string room,
            string instructor,
            string sessionType,
            string term)
        {
            Id = id;
            CourseCode = courseCode;
            CourseName = courseName;
            DayOfWeek = dayOfWeek;
            StartTime = startTime;
            EndTime = endTime;
            Room = room;
            Instructor = instructor;
            SessionType = sessionType;
            Term = term;
        }

        public int Id { get; set; }

        public string CourseCode { get; set; } = string.Empty;

        public string CourseName { get; set; } = string.Empty;

        public string DayOfWeek { get; set; } = string.Empty;

        public string StartTime { get; set; } = string.Empty;

        public string EndTime { get; set; } = string.Empty;

        public string Room { get; set; } = string.Empty;

        public string Instructor { get; set; } = string.Empty;

        public string SessionType { get; set; } = string.Empty;

        public string Term { get; set; } = string.Empty;
    }
}
