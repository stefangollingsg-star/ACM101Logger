namespace ACM101LoggerUI.Models;

public class Measurement
{
    public DateTime Timestamp { get; set; }

    public string Mode { get; set; } = "";

    public string Unit { get; set; } = "";

    public double Value { get; set; }

    public bool Overload { get; set; }
}