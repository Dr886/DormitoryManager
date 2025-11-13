using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class PaymentDTO
    {
        public string PaymentId { get; set; }
        public string ContractId { get; set; }
        public string Month { get; set; }
        public decimal RentAmount { get; set; }
        public decimal ElecFee { get; set; }
        public decimal WaterFee { get; set; }
        public decimal ParkingFee { get; set; }
        public decimal PaidAmount { get; set; }
        public string Status { get; set; }

        public PaymentDTO() { }

        public PaymentDTO(DataRow row)
        {
            PaymentId = row["payment_id"].ToString();
            ContractId = row["contract_id"].ToString();
            Month = row["month"].ToString();
            RentAmount = row["rent_amount"] != DBNull.Value ? Convert.ToDecimal(row["rent_amount"]) : 0;
            ElecFee = row["elec_fee"] != DBNull.Value ? Convert.ToDecimal(row["elec_fee"]) : 0;
            WaterFee = row["water_fee"] != DBNull.Value ? Convert.ToDecimal(row["water_fee"]) : 0;
            ParkingFee = row["parking_fee"] != DBNull.Value ? Convert.ToDecimal(row["parking_fee"]) : 0;
            PaidAmount = row["paid_amount"] != DBNull.Value ? Convert.ToDecimal(row["paid_amount"]) : 0;
            Status = row["status"].ToString();
        }

        public decimal Total => RentAmount + ElecFee + WaterFee + ParkingFee;
        public decimal Debt => Total - PaidAmount;
    }
}
