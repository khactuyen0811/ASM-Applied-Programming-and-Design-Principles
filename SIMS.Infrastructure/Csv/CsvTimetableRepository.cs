using SIMS.Domain.Abstractions;
using SIMS.Domain.Entities;
using SIMS.Infrastructure.Options;

namespace SIMS.Infrastructure.Csv
{
    public sealed class CsvTimetableRepository : CsvRepository<TimetableEntry>, ITimetableRepository
    {
        public CsvTimetableRepository(CsvOptions options)
            : base(options, CsvFileNames.Timetable)
        {
        }
    }
}
