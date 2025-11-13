using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThueNha.DTO;

namespace QuanLyThueNha.DAO
{
    public class ContractDAO
    {
        private static ContractDAO instance;
        public static ContractDAO Instance
        {
            get { if (instance == null) instance = new ContractDAO(); return instance; }
            private set { instance = value; }
        }

        private ContractDAO() { }

        
        public List<ContractDTO> GetAllContracts()
        {
            List<ContractDTO> list = new List<ContractDTO>();
            string query = "SELECT * FROM Contract";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
                list.Add(new ContractDTO(row));

            return list;
        }

        
        public bool InsertContract(ContractDTO contract)
        {
            // 🔹 Kiểm tra hợp đồng tối thiểu 6 tháng
            if (!Utils.IsValidContractDuration(contract.StartDate, contract.EndDate))
            {
                MessageBox.Show("Hợp đồng tối thiểu 6 tháng!", "Lỗi");
                return false;
            }

            // 🔹 Kiểm tra phòng có hợp đồng hiệu lực chưa
            if (RoomHasActiveContract(contract.RoomId))
            {
                MessageBox.Show("Phòng này đang có hợp đồng hiệu lực!", "Cảnh báo");
                return false;
            }

            // 🔹 Tự sinh mã hợp đồng (Cxxx)
            string newId = Utils.GenerateId("C");

            // 🔹 Gán lại mã sinh tự động
            contract.ContractId = newId;

            // 🔹 Mặc định trạng thái = “Cọc” nếu chưa nhập
            if (string.IsNullOrEmpty(contract.Status))
                contract.Status = "Cọc";

            // 🔹 Lệnh thêm hợp đồng
            string query = @"
        INSERT INTO Contract (contract_id, room_id, start_date, end_date, deposit, note, status)
        VALUES (@id, @room, @start, @end, @deposit, @note, @status)";

            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", contract.ContractId),
                new SqlParameter("@room", contract.RoomId),
                new SqlParameter("@start", contract.StartDate),
                new SqlParameter("@end", contract.EndDate),
                new SqlParameter("@deposit", contract.Deposit),
                new SqlParameter("@note", (object)contract.Note ?? DBNull.Value),
                new SqlParameter("@status", contract.Status));

            return result > 0;
        }

        public bool UpdateContract(ContractDTO c)
        {
            string query = @"UPDATE Contract 
                             SET room_id=@room, start_date=@start, end_date=@end, 
                                 deposit=@deposit, note=@note, status=@status
                             WHERE contract_id=@id";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", c.ContractId),
                new SqlParameter("@room", c.RoomId),
                new SqlParameter("@start", c.StartDate),
                new SqlParameter("@end", c.EndDate),
                new SqlParameter("@deposit", c.Deposit),
                new SqlParameter("@note", c.Note),
                new SqlParameter("@status", c.Status));

            return result > 0;
        }

        public bool DeleteContract(string id)
        {
            string query = "DELETE FROM Contract WHERE contract_id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", id));
            return result > 0;
        }

        public List<ContractDTO> SearchContract(string keyword)
        {
            List<ContractDTO> list = new List<ContractDTO>();
            string query = @"SELECT * FROM Contract 
                             WHERE contract_id LIKE @kw OR room_id LIKE @kw OR note LIKE @kw";
            DataTable data = DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@kw", "%" + keyword + "%"));

            foreach (DataRow row in data.Rows)
                list.Add(new ContractDTO(row));

            return list;
        }

        public DataTable GetExpiringContracts()
        {
            string query = @"SELECT * FROM Contract 
                             WHERE DATEDIFF(day, GETDATE(), end_date) BETWEEN 0 AND 30 
                             AND status = N'Hieu luc'";
            return DataProvider.Instance.ExecuteQuery(query);
        }

        public bool RoomHasActiveContract(string roomId)
        {
            string query = "SELECT COUNT(*) FROM Contract WHERE room_id = @roomId AND status = N'Hiệu lực'";
            object result = DataProvider.Instance.ExecuteScalar(query, new SqlParameter("@roomId", roomId));
            return Convert.ToInt32(result) > 0;
        }
        public DataTable GetContractById(string id)
        {
            string query = "SELECT * FROM Contract WHERE contract_id = @id";
            return DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@id", id));
        }

    }
}
