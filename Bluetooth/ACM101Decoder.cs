using ACM101Logger.Models;

namespace ACM101Logger.Bluetooth;

public static class ACM101Decoder
{
    public static Measurement Decode(byte[] data)
    {
        if (data == null || data.Length < 14)
            throw new ArgumentException("Ungültiges Datenpaket.");

        ushort meta = (ushort)((data[1] << 8) | data[0]);
        ushort raw = (ushort)((data[4] << 8) | data[3]);

        int function = (meta >> 6) & 0x0F;
        int scale = (meta >> 3) & 0x03;
        int decimals = meta & 0x07;

        bool negative = (data[5] & 0x80) != 0;

        double value = raw;

        if (negative)
            value *= -1;

        value /= Math.Pow(10, decimals);

        string mode = "";
        string unit = "";

        switch (function)
        {
            case 0:
                mode = "DC Volt";
                unit = "V";

                if ((meta & 0x20) == 0)
                {
                    value *= 0.001;
                    mode = "DC mV";
                }
                break;

            case 1:
                mode = "AC Volt";
                unit = "V";

                if ((meta & 0x20) == 0)
                {
                    value *= 0.001;
                    mode = "AC mV";
                }
                break;

            case 2:
                mode = "DC Strom";
                unit = "A";
                break;

            case 3:
                mode = "AC Strom";
                unit = "A";
                break;

            case 4:
                mode = "Widerstand";
                unit = "Ω";
                value *= Math.Pow(1000, scale);
                break;

            case 5:
                mode = "Kapazität";
                unit = "F";
                value *= Math.Pow(1000, scale - 1) * 1e-9;
                break;

            case 6:
                mode = "Frequenz";
                unit = "Hz";
                value *= Math.Pow(1000, scale);
                break;

            case 10:
                mode = "Diodentest";
                unit = "V";
                break;

            case 11:
                mode = "Durchgang";
                unit = "Ω";
                break;

            case 13:
                mode = "NCV";
                break;

            case 14:
                mode = "Scope V";
                break;

            case 15:
                mode = "Scope A";
                break;

            default:
                mode = "Unbekannt";
                break;
        }

        return new Measurement
        {
            Timestamp = DateTime.Now,
            RawData = data,
            Mode = mode,
            Unit = unit,
            Value = value
        };
    }
}