using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class ServiceFeeDTO
    {
        public int FeeId { get; set; }
        public string FeeName { get; set; }
        public decimal Amount { get; set; }

        public ServiceFeeDTO(int feeId, string feeName, decimal amount)
        {
            FeeId = feeId;
            FeeName = feeName;
            Amount = amount;
        }

        public ServiceFeeDTO(System.Data.DataRow row)
        {
            FeeId = (int)row["fee_id"];
            FeeName = row["fee_name"].ToString();
            Amount = row["amount"] != DBNull.Value ? (decimal)row["amount"] : 0;
        }
    }
}
