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
    public class MaintenanceDAO
    {
        private static MaintenanceDAO instance;
        public static MaintenanceDAO Instance
        {
            get { if (instance == null) instance = new MaintenanceDAO(); return instance; }
            private set { instance = value; }
        }

        private MaintenanceDAO() { }

        public List<MaintenanceDTO> LoadMaintenanceList()
        {
            string query = "SELECT * FROM Maintenance";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            List<MaintenanceDTO> list = new List<MaintenanceDTO>();
            foreach (DataRow row in data.Rows)
                list.Add(new MaintenanceDTO(row));
            return list;
        }

        public bool InsertMaintenance(MaintenanceDTO m)
        {
            string query = @"INSERT INTO Maintenance (maintenance_id, room_id, report, description, status, created_at, updated_at)
                             VALUES (@id, @room, @report, @desc, @status, @create, @update)";
            SqlParameter[] parameters = {
                new SqlParameter("@id", m.MaintenanceId),
                new SqlParameter("@room", m.RoomId),
                new SqlParameter("@report", m.Report),
                new SqlParameter("@desc", m.Description),
                new SqlParameter("@status", m.Status),
                new SqlParameter("@create", m.CreatedAt),
                new SqlParameter("@update", m.UpdatedAt)
            };
            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateMaintenance(MaintenanceDTO m)
        {
            string query = @"UPDATE Maintenance SET 
                             room_id=@room, report=@report, description=@desc, status=@status, 
                             updated_at=@update WHERE maintenance_id=@id";
            SqlParameter[] parameters = {
                new SqlParameter("@id", m.MaintenanceId),
                new SqlParameter("@room", m.RoomId),
                new SqlParameter("@report", m.Report),
                new SqlParameter("@desc", m.Description),
                new SqlParameter("@status", m.Status),
                new SqlParameter("@update", m.UpdatedAt)
            };
            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool DeleteMaintenance(string id)
        {
            string query = "DELETE FROM Maintenance WHERE maintenance_id=@id";
            SqlParameter[] parameters = { new SqlParameter("@id", id) };
            return DataProvider.Instance.ExecuteNonQuery(query, parameters) > 0;
        }

        public List<MaintenanceDTO> SearchMaintenance(string keyword)
        {
            string query = "SELECT * FROM Maintenance WHERE room_id LIKE @keyword OR status LIKE @keyword";
            SqlParameter[] parameters = { new SqlParameter("@keyword", "%" + keyword + "%") };
            DataTable data = DataProvider.Instance.ExecuteQuery(query, parameters);
            List<MaintenanceDTO> list = new List<MaintenanceDTO>();
            foreach (DataRow row in data.Rows)
                list.Add(new MaintenanceDTO(row));
            return list;
        }

        public DataTable GetOverdueMaintenances()
        {
            string query = "SELECT room_id, report, DATEDIFF(DAY, created_at, GETDATE()) AS DaysPending FROM Maintenance WHERE status != N'Hoàn thành' AND DATEDIFF(DAY, created_at, GETDATE()) > 2";
            return DataProvider.Instance.ExecuteQuery(query);
        }

    }
}
