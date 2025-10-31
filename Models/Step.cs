namespace WaterJugAPI.Models
{
    public class Step
    {
        public int StepNumber { get; set; }
        public int BucketX { get; set; }
        public int BucketY { get; set; }
        public string Action { get; set; } = "";
        public string? Status { get; set; } = null;
    }
}
