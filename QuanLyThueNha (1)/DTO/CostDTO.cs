using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class CostDTO
    {
        public string ExpenseId { get; set; }
        public string RoomId { get; set; }
        public string Type { get; set; }
        public DateTime Date { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }

        public string Note { get; set; }
        public decimal Total => Quantity * UnitPrice;

        public CostDTO() { }

        public CostDTO(DataRow row)
        {
            ExpenseId = row["expense_id"].ToString();
            RoomId = row["room_id"].ToString();
            Type = row["type"].ToString();
            Date = Convert.ToDateTime(row["date"]);
            Quantity = row["quantity"] != DBNull.Value ? Convert.ToInt32(row["quantity"]) : 0;
            UnitPrice = row["unit_price"] != DBNull.Value ? Convert.ToDecimal(row["unit_price"]) : 0;
            Note = row["note"].ToString();
        }
    }
}
