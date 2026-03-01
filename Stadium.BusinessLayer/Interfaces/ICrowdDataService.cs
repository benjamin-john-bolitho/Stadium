using Stadium.BusinessLayer.DTO;

namespace Stadium.BusinessLayer.Interfaces
{
    public interface ICrowdDataService
    {
        Task<IEnumerable<CrowdDataDTO>> GetCrowdDataAsync(string correlationId, string? gate, string? type, DateTime? startTime, DateTime? endTime);
    }
}
