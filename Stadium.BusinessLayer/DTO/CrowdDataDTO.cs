
namespace Stadium.BusinessLayer.DTO
{
    public class CrowdDataDTO
    {
        public required string Gate { get; set; }

        public required string Type { get; set; }

        public int NumberOfPeople { get; set; }
    }
}
