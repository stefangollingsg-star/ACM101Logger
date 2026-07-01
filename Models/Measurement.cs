namespace ACM101Logger.Models;

public class Measurement
{
    public DateTime Timestamp { get; set; }

    public string Mode { get; set; } = "";

    public string Unit { get; set; } = "";

    public double Value { get; set; }

    public byte[] RawData { get; set; } = Array.Empty<byte>();

    public string Hex =>
        BitConverter.ToString(RawData).Replace("-", " ");
}