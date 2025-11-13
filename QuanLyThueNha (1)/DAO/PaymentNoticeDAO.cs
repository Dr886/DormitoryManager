using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DAO
{
    public class PaymentNoticeDAO
    {
        private static PaymentNoticeDAO instance;
        public static PaymentNoticeDAO Instance
        {
            get { if (instance == null) instance = new PaymentNoticeDAO(); return instance; }
        }

        private PaymentNoticeDAO() { }

        // Lấy số điện thoại theo tên phòng
        public string GetTenantPhoneByRoomName(string roomName)
        {
            string query = @"
                SELECT TOP 1 t.phone
                FROM Room r
                JOIN Contract c ON c.room_id = r.room_id
                JOIN Contract_Tenant ct ON ct.contract_id = c.contract_id
                JOIN Tenant t ON t.tenant_id = ct.tenant_id
                WHERE UPPER(r.room_name) = UPPER(@roomName)
                  AND c.status = N'Hiệu lực'";

            DataTable dt = DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@roomName", roomName));
            if (dt.Rows.Count > 0)
                return dt.Rows[0]["phone"].ToString();

            return "";
        }
    }
}

