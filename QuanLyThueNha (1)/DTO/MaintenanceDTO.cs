using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class MaintenanceDTO
    {
        public string MaintenanceId { get; set; }
        public string RoomId { get; set; }
        public string Report { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public MaintenanceDTO() { }

        public MaintenanceDTO(DataRow row)
        {
            MaintenanceId = row["maintenance_id"].ToString();
            RoomId = row["room_id"].ToString();
            Report = row["report"].ToString();
            Description = row["description"].ToString();
            Status = row["status"].ToString();
            CreatedAt = row["created_at"] != DBNull.Value ? Convert.ToDateTime(row["created_at"]) : DateTime.MinValue;
            UpdatedAt = row["updated_at"] != DBNull.Value ? Convert.ToDateTime(row["updated_at"]) : DateTime.MinValue;
        }
    }
}
