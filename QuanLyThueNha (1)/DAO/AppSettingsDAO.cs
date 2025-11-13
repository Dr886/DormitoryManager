using System.Data;
using System.Data.SqlClient;

namespace QuanLyThueNha.DAO
{
    public class AppSettingsDAO
    {
        private static AppSettingsDAO instance;
        public static AppSettingsDAO Instance
        {
            get { if (instance == null) instance = new AppSettingsDAO(); return instance; }
        }

        private AppSettingsDAO() { }

        public string GetValue(string key)
        {
            string query = "SELECT setting_value FROM AppSettings WHERE setting_key = @key";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@key", key));

            if (data.Rows.Count > 0)
                return data.Rows[0]["setting_value"].ToString();
            return "";
        }

        public bool SetValue(string key, string value)
        {
            string query = "UPDATE AppSettings SET setting_value = @value WHERE setting_key = @key";
            int result = DataProvider.Instance.ExecuteNonQuery( query,new SqlParameter("@value", value), new SqlParameter("@key", key));
            return result > 0;
        }
    }
}
