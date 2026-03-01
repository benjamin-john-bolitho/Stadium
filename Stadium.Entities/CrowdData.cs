namespace Stadium.Entities
{
    public class CrowdData
    {
        public int CrowdDataId { get; set; }

        public required string Gate { get; set; }

        public DateTime TimeStamp { get; set; }

        public int NumberOfPeople { get; set; }

        public required string Type { get; set; }
    }
}
