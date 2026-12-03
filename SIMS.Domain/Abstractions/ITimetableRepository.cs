using SIMS.Domain.Entities;

namespace SIMS.Domain.Abstractions
{
    public interface ITimetableRepository : IRepository<TimetableEntry>, IRangeRepository<TimetableEntry>
    {
    }
}
