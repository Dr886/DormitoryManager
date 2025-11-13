using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class ContractDTO
    {
        public string ContractId { get; set; }
        public string RoomId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Deposit { get; set; }
        public string Note { get; set; }
        public string Status { get; set; }

        public ContractDTO() { }

        public ContractDTO(DataRow row)
        {
            ContractId = row["contract_id"].ToString();
            RoomId = row["room_id"].ToString();
            StartDate = Convert.ToDateTime(row["start_date"]);
            EndDate = Convert.ToDateTime(row["end_date"]);
            Deposit = row["deposit"] != DBNull.Value ? Convert.ToDecimal(row["deposit"]) : 0;
            Note = row["note"].ToString();
            Status = row["status"].ToString();
        }
    }
}
