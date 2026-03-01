using Stadium.Entities;

namespace Stadium.DataLayer.Interfaces
{
    public interface ICrowdDataRepository
    {
        Task<IEnumerable<CrowdData>> GetCrowdDataAsync(string correlationId, string? gate, string? type, DateTime? startTime, DateTime? endTime);
    }
}
