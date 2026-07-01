using ACM101LoggerUI.Models;

namespace ACM101LoggerUI.Bluetooth;

public static class Decoder
{
    public static Measurement Decode(byte[] data)
    {
        var m = new Measurement();

        m.Timestamp = DateTime.Now;

        if (data == null || data.Length < 14)
            return m;

        ushort meta = (ushort)((data[1] << 8) | data[0]);
        ushort value = (ushort)((data[4] << 8) | data[3]);

        int function = (meta >> 6) & 0x0F;
        int scale = (meta >> 3) & 0x03;
        int decimals = meta & 0x07;

        bool negative = (data[5] & 0x80) != 0;

        double measurement = value;

        if (negative)
            measurement *= -1;

        measurement /= Math.Pow(10, decimals);

        switch (function)
        {
            case 0:
                if ((meta & 0x20) == 0)
                {
                    m.Mode = "DC mV";
                    measurement *= 0.001;
                    m.Unit = "V";
                }
                else
                {
                    m.Mode = "DC Voltage";
                    m.Unit = "V";
                }
                break;

            case 1:
                if ((meta & 0x20) == 0)
                {
                    m.Mode = "AC mV";
                    measurement *= 0.001;
                    m.Unit = "V";
                }
                else
                {
                    m.Mode = "AC Voltage";
                    m.Unit = "V";
                }
                break;

            case 2:
                m.Mode = "DC Current";
                m.Unit = "A";
                break;

            case 3:
                m.Mode = "AC Current";
                m.Unit = "A";
                break;

            case 4:
                m.Mode = "Resistance";
                measurement *= Math.Pow(1000, scale);
                m.Unit = "Ω";
                break;

            case 5:
                m.Mode = "Capacitance";
                measurement *= Math.Pow(1000, scale - 1);
                measurement *= 1e-9;
                m.Unit = "F";
                break;

            case 6:
                m.Mode = "Frequency";
                measurement *= Math.Pow(1000, scale);
                m.Unit = "Hz";
                break;

            case 10:
                m.Mode = "Diode";
                m.Unit = "V";
                break;

            case 11:
                m.Mode = "Continuity";
                m.Unit = "Ω";
                break;

            case 13:
                m.Mode = "NCV";
                break;

            case 14:
                m.Mode = "Scope Voltage";
                break;

            case 15:
                m.Mode = "Scope Current";
                break;

            default:
                m.Mode = "Unknown";
                break;
        }

        m.Value = measurement;

        if (function == 11 && value > 8000)
            m.Overload = true;

        if (function == 6 && value >= 20000)
            m.Overload = true;

        if (value >= 21000)
            m.Overload = true;

        return m;
    }
}