namespace NZWalkUI.Models
{
    public class Walk
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Difficulty { get; set; } = string.Empty;
        public double LengthKm { get; set; }
        public DateTime Date { get; set; }
    }
}
