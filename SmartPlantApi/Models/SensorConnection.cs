using System;

namespace SmartPlantApi.Models
{
    public class SensorConnection
    {
        public DateTime? LastReceivedAt { get; set; }

        public bool IsConnected(DateTime now)
        {
            if (LastReceivedAt == null)
            {
                return false;
            }

            return (now - LastReceivedAt.Value).TotalSeconds <= 60;
        }
    }
}