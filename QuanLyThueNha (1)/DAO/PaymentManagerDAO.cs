using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThueNha.DTO;

namespace QuanLyThueNha.DAO
{
    public class PaymentManagerDAO
    {
        private static PaymentManagerDAO instance;
        public static PaymentManagerDAO Instance
        {
            get { if (instance == null) instance = new PaymentManagerDAO(); return instance; }
        }

        private PaymentManagerDAO() { }

        // Lấy toàn bộ danh sách thanh toán
        public DataTable GetPaymentSummary()
        {
            string query = @"
                SELECT 
                    r.room_name AS [Phòng],
                    r.price AS [Tổng thu],
                    r.bonus_fee AS [Phí phát sinh],
                    (r.price + ISNULL(r.bonus_fee,0)) AS [Tổng phải trả],
                    CASE 
                        WHEN p.status IS NULL THEN N'Chưa trả'
                        ELSE p.status 
                    END AS [Trạng thái]
                FROM Room r
                LEFT JOIN Payment p ON p.contract_id IN (
                    SELECT contract_id FROM Contract WHERE room_id = r.room_id
                )";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // Thêm mới
        public bool InsertPaymentRecord(string room, decimal revenue, decimal extra, string status)
        {
            string query = @"INSERT INTO Room (room_name, price, bonus_fee, status)
                             VALUES (@room, @revenue, @extra, @status)";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@room", room),
                new SqlParameter("@revenue", revenue),
                new SqlParameter("@extra", extra),
                new SqlParameter("@status", status));
            return result > 0;
        }

        // Cập nhật
        public bool UpdatePaymentRecord(string room, decimal revenue, decimal extra, string status)
        {
            string query = @"UPDATE Room 
                             SET price=@revenue, bonus_fee=@extra, status=@status
                             WHERE room_name=@room";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@revenue", revenue),
                new SqlParameter("@extra", extra),
                new SqlParameter("@status", status),
                new SqlParameter("@room", room));
            return result > 0;
        }

        // Xóa
        public bool DeletePaymentRecord(string room)
        {
            string query = "DELETE FROM Room WHERE room_name=@room";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@room", room));
            return result > 0;
        }

        // Tìm kiếm theo tên phòng hoặc trạng thái
        public DataTable SearchPayment(string keyword)
        {
            string query = @"
                SELECT 
                    r.room_name AS [Phòng],
                    r.price AS [Tổng thu],
                    r.bonus_fee AS [Phí phát sinh],
                    (r.price + ISNULL(r.bonus_fee,0)) AS [Tổng phải trả],
                    CASE 
                        WHEN p.status IS NULL THEN N'Chưa trả'
                        ELSE p.status 
                    END AS [Trạng thái]
                FROM Room r
                LEFT JOIN Payment p ON p.contract_id IN (
                    SELECT contract_id FROM Contract WHERE room_id = r.room_id
                )
                WHERE r.room_name LIKE @kw OR p.status LIKE @kw";
            return DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@kw", "%" + keyword + "%"));
        }
    }
}
