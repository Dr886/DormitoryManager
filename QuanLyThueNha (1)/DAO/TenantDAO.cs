using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyThueNha.DTO;

namespace QuanLyThueNha.DAO
{
    public class TenantDAO
    {
        private static TenantDAO instance;
        public static TenantDAO Instance
        {
            get { if (instance == null) instance = new TenantDAO(); return instance; }
            private set { instance = value; }
        }

        private TenantDAO() { }

       
        public List<TenantDTO> LoadTenantList()
        {
            List<TenantDTO> list = new List<TenantDTO>();
            string query = "SELECT * FROM Tenant";

            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow row in data.Rows)
            {
                list.Add(new TenantDTO(row));
            }
            return list;
        }

        public bool InsertTenant(TenantDTO t)
        {
            string query = @"INSERT INTO Tenant (tenant_id, CIN, fullname, phone, start_date, end_date, status)
                             VALUES (@id, @cin, @name, @phone, @start, @end, @status)";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", t.TenantId),
                new SqlParameter("@cin", t.CIN),
                new SqlParameter("@name", t.FullName),
                new SqlParameter("@phone", t.Phone),
                new SqlParameter("@start", t.StartDate),
                new SqlParameter("@end", t.EndDate),
                new SqlParameter("@status", t.Status));

            return result > 0;
        }

       
        public bool UpdateTenant(TenantDTO t)
        {
            string query = @"UPDATE Tenant
                             SET CIN = @cin, fullname = @name, phone = @phone, 
                                 start_date = @start, end_date = @end, status = @status
                             WHERE tenant_id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", t.TenantId),
                new SqlParameter("@cin", t.CIN),
                new SqlParameter("@name", t.FullName),
                new SqlParameter("@phone", t.Phone),
                new SqlParameter("@start", t.StartDate),
                new SqlParameter("@end", t.EndDate),
                new SqlParameter("@status", t.Status));

            return result > 0;
        }

        public bool DeleteTenant(string id)
        {
            string query = "DELETE FROM Tenant WHERE tenant_id = @id";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", id));
            return result > 0;
        }

       
        public List<TenantDTO> SearchTenant(string keyword)
        {
            List<TenantDTO> list = new List<TenantDTO>();
            string query = @"SELECT * FROM Tenant 
                             WHERE tenant_id LIKE @kw OR fullname LIKE @kw OR phone LIKE @kw";
            DataTable data = DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@kw", "%" + keyword + "%"));

            foreach (DataRow row in data.Rows)
            {
                list.Add(new TenantDTO(row));
            }
            return list;
        }
    }
}
