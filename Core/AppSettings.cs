namespace MyPcPlc.Core
{
    public class AppSettings
    {
        public string ComPort { get; set; } = "COM1";
        public int BaudRate { get; set; } = 9600;
        public int DataBits { get; set; } = 8;
        public string Parity { get; set; } = "None";
        public string StopBits { get; set; } = "One";
        public string Stx { get; set; } = "02"; // Hex string (e.g., 02 for STX)
        public string Etx { get; set; } = "03"; // Hex string (e.g., 03 for ETX)
        public string IpAddress { get; set; } = "192.168.1.100";
        public int TcpPort { get; set; } = 502;
    }
}