using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class RoomDTO
    {
        [DisplayName("Mã Phòng")]
        public string RoomId { get; set; }
        [DisplayName("Tên Phòng")]
        public string RoomName { get; set; }
        [DisplayName("Giá Thuê")]
        public decimal Price { get; set; }
        [DisplayName("Diện Tích")]
        public decimal Area { get; set; }
        [DisplayName("Phí Thêm")]
        public decimal BonusFee { get; set; }
        [DisplayName("Ghi Chú")]
        public string Note { get; set; }
        [DisplayName("Số Lượng")]
        public int Quantity { get; set; }
        [DisplayName("Trạng Thái")]
        public string Status { get; set; }
        [DisplayName("Kiểu")]
        public string RoomType { get; set; }

        public RoomDTO() { }

        public RoomDTO(DataRow row)
        {
            RoomId = row["room_id"].ToString();
            RoomName = row["room_name"].ToString();
            Price = row["price"] != DBNull.Value ? Convert.ToDecimal(row["price"]) : 0;
            Area = row["area"] != DBNull.Value ? Convert.ToDecimal(row["area"]) : 0;
            BonusFee = row["bonus_fee"] != DBNull.Value ? Convert.ToDecimal(row["bonus_fee"]) : 0;
            Note = row["note"].ToString();
            Quantity = row["quantity"] != DBNull.Value ? Convert.ToInt32(row["quantity"]) : 0;
            Status = row["status"].ToString();
            RoomType = row["room_type"].ToString();
        }
    }
}
