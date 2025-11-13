using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class TenantDTO
    {
        public string TenantId { get; set; }
        public string CIN { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }

        public TenantDTO() { }

        public TenantDTO(DataRow row)
        {
            TenantId = row["tenant_id"].ToString();
            CIN = row["CIN"].ToString();
            FullName = row["fullname"].ToString();
            Phone = row["phone"].ToString();
            StartDate = row["start_date"] != DBNull.Value ? Convert.ToDateTime(row["start_date"]) : DateTime.MinValue;
            EndDate = row["end_date"] != DBNull.Value ? Convert.ToDateTime(row["end_date"]) : DateTime.MinValue;
            Status = row["status"].ToString();
        }
    }
}
