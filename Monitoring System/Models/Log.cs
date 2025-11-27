using System;

namespace MonitoringSystem.Models
{
    public class Log
    {
        public int LogID { get; set; }
        public int UserID { get; set; }
        public int SensorID { get; set; }
        public DateTime LogTime { get; set; } = DateTime.Now;
        public string Value { get; set; }
    }
}
