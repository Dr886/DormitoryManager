using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DAO
{
    public class ReportDAO
    {
        private static ReportDAO instance;
        public static ReportDAO Instance
        {
            get { if (instance == null) instance = new ReportDAO(); return instance; }
        }

        private ReportDAO() { }

        // === Doanh thu tháng ===
        public DataTable GetRevenueByDateRange(DateTime from, DateTime to)
        {
            string query = @"
                SELECT 
                    r.room_name AS [Phòng],
                    t.fullname AS [Người thuê],
                    p.month AS [Tháng],
                    (p.rent_amount + p.elec_fee + p.water_fee + p.parking_fee) AS [Tổng tiền],
                    p.paid_amount AS [Đã thanh toán],
                    ((p.rent_amount + p.elec_fee + p.water_fee + p.parking_fee) - p.paid_amount) AS [Còn nợ],
                    p.status AS [Trạng thái]
                FROM Payment p
                JOIN Contract c ON p.contract_id = c.contract_id
                JOIN Room r ON c.room_id = r.room_id
                LEFT JOIN Contract_Tenant ct ON ct.contract_id = c.contract_id
                LEFT JOIN Tenant t ON ct.tenant_id = t.tenant_id
                WHERE TRY_CONVERT(DATE, '01/' + p.month, 103) 
                      BETWEEN @from AND @to
                ORDER BY TRY_CONVERT(DATE, '01/' + p.month, 103), r.room_name;
            ";

            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@from", from),
                new SqlParameter("@to", to));
        }

        // === Chi phí tháng ===
        public DataTable GetCostByDateRange(DateTime from, DateTime to)
        {
            string query = @"
                SELECT 
                    FORMAT(c.date, 'MM/yyyy') AS [Tháng],
                    ISNULL(r.room_name, 'Chung') AS [Phòng],
                    c.type AS [Loại chi phí],
                    c.quantity AS [Số lượng],
                    c.unit_price AS [Đơn giá],
                    (c.quantity * c.unit_price) AS [Tổng tiền],
                    c.note AS [Ghi chú]
                FROM Cost c
                LEFT JOIN Room r ON c.room_id = r.room_id
                WHERE c.date BETWEEN @from AND @to
                ORDER BY c.date DESC;
            ";
            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@from", from),
                new SqlParameter("@to", to));
        }

        // === Lợi nhuận tháng ===
        public DataTable GetProfitByDateRange(DateTime from, DateTime to)
        {
            string query = @"
                SELECT 
                    ISNULL(p.month, c.Thang) AS [Tháng],
                    ISNULL(SUM(p.paid_amount), 0) AS [Tổng thu],
                    ISNULL(SUM(c.TongChi), 0) AS [Tổng chi],
                    (ISNULL(SUM(p.paid_amount), 0) - ISNULL(SUM(c.TongChi), 0)) AS [Lợi nhuận]
                FROM Payment p
                FULL JOIN (
                    SELECT FORMAT(date, 'MM/yyyy') AS Thang, SUM(quantity * unit_price) AS TongChi
                    FROM Cost
                    WHERE date BETWEEN @from AND @to
                    GROUP BY FORMAT(date, 'MM/yyyy')
                ) c ON p.month = c.Thang
                WHERE TRY_CONVERT(DATE, '01/' + ISNULL(p.month, c.Thang), 103)
                      BETWEEN @from AND @to
                GROUP BY p.month, c.Thang
                ORDER BY TRY_CONVERT(DATE, '01/' + ISNULL(p.month, c.Thang), 103);
            ";
            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@from", from),
                new SqlParameter("@to", to));
        }


        // === Tình trạng phòng ===
        public DataTable GetRoomStatus()
        {
            string query = @"
                SELECT 
                    room_id AS [Mã phòng],
                    room_name AS [Tên phòng],
                    room_type AS [Loại phòng],
                    area AS [Diện tích (m²)],
                    price AS [Giá thuê (VNĐ)],
                    status AS [Trạng thái]
                FROM Room
                ORDER BY status, room_name;
            ";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // === Công nợ ===
        public DataTable GetDebtsByDateRange(DateTime from, DateTime to)
        {
            string query = @"
                SELECT 
                    r.room_name AS [Phòng],
                    t.fullname AS [Người thuê],
                    p.month AS [Tháng],
                    (p.rent_amount + p.elec_fee + p.water_fee + p.parking_fee) AS [Tổng tiền],
                    p.paid_amount AS [Đã trả],
                    ((p.rent_amount + p.elec_fee + p.water_fee + p.parking_fee) - p.paid_amount) AS [Còn nợ],
                    p.status AS [Trạng thái]
                FROM Payment p
                JOIN Contract c ON p.contract_id = c.contract_id
                JOIN Room r ON c.room_id = r.room_id
                LEFT JOIN Contract_Tenant ct ON ct.contract_id = c.contract_id
                LEFT JOIN Tenant t ON ct.tenant_id = t.tenant_id
                WHERE (p.rent_amount + p.elec_fee + p.water_fee + p.parking_fee) > p.paid_amount
                      AND TRY_CONVERT(DATE, '01/' + p.month, 103)
                          BETWEEN @from AND @to
                ORDER BY TRY_CONVERT(DATE, '01/' + p.month, 103), r.room_name;
            ";
            return DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@from", from),
                new SqlParameter("@to", to));
        }

        public DataTable GetRecentRevenue()
        {
            string query = @"
                SELECT TOP 5 
                    month AS [Tháng],
                    SUM(paid_amount) AS [Đã thu],
                    SUM(rent_amount + elec_fee + water_fee + parking_fee) AS [Phải thu]
                FROM Payment
                GROUP BY month
                ORDER BY TRY_CONVERT(DATE, '01/' + month, 103) DESC;";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // === Các công nợ chưa thanh toán ===
        public DataTable GetCurrentDebts()
        {
            string query = @"
                SELECT TOP 10 
                    contract_id AS [Mã HĐ],
                    month AS [Tháng],
                    (rent_amount + elec_fee + water_fee + parking_fee) - paid_amount AS [Còn nợ],
                    status AS [Trạng thái]
                FROM Payment
                WHERE (rent_amount + elec_fee + water_fee + parking_fee) > paid_amount
                ORDER BY TRY_CONVERT(DATE, '01/' + month, 103) DESC;";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        // === Thông báo (Hợp đồng sắp hết hạn hoặc bảo trì đang xử lý) ===
        public DataTable GetNotifications()
        {
            string query = @"
                SELECT TOP 10 
                    'Hợp đồng ' + contract_id + ' sắp hết hạn vào ' + 
                    CONVERT(NVARCHAR, end_date, 103) AS [Nội dung]
                FROM Contract
                WHERE DATEDIFF(DAY, GETDATE(), end_date) BETWEEN 0 AND 30

                UNION ALL

                SELECT 
                    'Phòng ' + room_id + ' đang bảo trì: ' + report AS [Nội dung]
                FROM Maintenance
                WHERE status <> N'Hoàn thành'

                ORDER BY [Nội dung];";
            return DataProvider.Instance.ExecuteQuery(query);
        }
    }
}
