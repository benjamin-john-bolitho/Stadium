using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Stadium.DataLayer.Interfaces;
using Stadium.Entities;

namespace Stadium.DataLayer
{
    public class CrowdDataRepository : ICrowdDataRepository
    {
        private readonly ILogger<CrowdDataRepository> _logger;

        public CrowdDataRepository(ILogger<CrowdDataRepository> logger)
        {
            _logger = logger;
        }

        public async Task<IEnumerable<CrowdData>> GetCrowdDataAsync(string correlationId, string? gate, string? type, DateTime? startTime, DateTime? endTime)
        {
            try
            {
                using (var context = new StadiumContext())
                {
                    var query = context.CrowdData.AsQueryable();
                    if (!string.IsNullOrEmpty(gate))
                    {
                        query = query.Where(cd => cd.Gate.ToLower() == gate.ToLower());
                    }
                    if (!string.IsNullOrEmpty(type))
                    {
                        query = query.Where(cd => cd.Type.ToLower() == type.ToLower());
                    }
                    if (startTime.HasValue)
                    {
                        query = query.Where(cd => cd.TimeStamp >= startTime.Value);
                    }
                    if (endTime.HasValue)
                    {
                        query = query.Where(cd => cd.TimeStamp <= endTime.Value);
                    }
                    return await query.ToListAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Repository GetCrowdDataAsync: correlationId={CorrelationId}, gate={Gate}, type={Type}, startTime={StartTime}, endTime={EndTime}", correlationId, gate, type, startTime, endTime);
                throw new ApplicationException("An error occured while retrieving crowd data from the database.", ex);
            }
        }
    }

}
