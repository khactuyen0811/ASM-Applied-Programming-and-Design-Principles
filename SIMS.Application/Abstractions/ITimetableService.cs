using SIMS.Application.Dtos;

namespace SIMS.Application.Abstractions
{
    public interface ITimetableService
    {
        Task<IReadOnlyList<TimetableEntryDto>> GetAsync(
            string? term,
            string? sessionType,
            CancellationToken cancellationToken = default);

        Task<IReadOnlyList<string>> GetTermsAsync(CancellationToken cancellationToken = default);
    }
}
