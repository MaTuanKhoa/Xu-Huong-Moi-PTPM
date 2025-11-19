namespace SharedModels.Models;

public class TemperatureReading
{
    public int Id { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public double Value { get; set; }
}
