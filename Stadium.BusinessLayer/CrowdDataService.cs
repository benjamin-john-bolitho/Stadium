using Microsoft.Extensions.Logging;
using Stadium.BusinessLayer.DTO;
using Stadium.BusinessLayer.Interfaces;
using Stadium.DataLayer.Interfaces;

namespace Stadium.BusinessLayer
{
    public class CrowdDataService : ICrowdDataService
    {
        private readonly ILogger<CrowdDataService> _logger;
        private readonly ICrowdDataRepository _crowdDataRepository;

        public CrowdDataService(ILogger<CrowdDataService> logger, ICrowdDataRepository crowdDataRepository)
        {
            _logger = logger;
            _crowdDataRepository = crowdDataRepository;
        }

        public async Task<IEnumerable<CrowdDataDTO>> GetCrowdDataAsync(string correlationId, string? gate, string? type, DateTime? startTime, DateTime? endTime)
        {
            try
            {
                var crowdData = await _crowdDataRepository.GetCrowdDataAsync(correlationId, gate, type, startTime, endTime);

                var groupedCrowdData = crowdData
                    .GroupBy(cd => new { cd.Gate, cd.Type })
                    .Select(g => new CrowdDataDTO
                    {
                        Gate = g.Key.Gate,
                        Type = g.Key.Type,
                        NumberOfPeople = g.Sum(cd => cd.NumberOfPeople)
                    })
                    .ToList();

                return groupedCrowdData;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Service GetCrowdDataAsync: correlationId={CorrelationId}, gate={Gate}, type={Type}, startTime={StartTime}, endTime={EndTime}", correlationId, gate, type, startTime, endTime);
                throw new ApplicationException("An error occurred while retrieving crowd data from the service layer.", ex);
            }
        }
    }
}
