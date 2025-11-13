using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QuanLyThueNha.DTO;

namespace QuanLyThueNha.DAO
{
    public class UserDAO
    {
        private static UserDAO instance;
        public static UserDAO Instance => instance ?? (instance = new UserDAO());
        private UserDAO() { }

        public bool Login(string username, string password)
        {
            string query = "SELECT * FROM AppUser WHERE username = @username AND password = @password";

            DataTable result = DataProvider.Instance.ExecuteQuery(query,
                new SqlParameter("@username", username),
                new SqlParameter("@password", password));

            return result.Rows.Count > 0;
        }

        public bool ChangePassword(string username, string oldPass, string newPass)
        {
            string query = "UPDATE AppUser SET password = @newPass WHERE username = @username AND password = @oldPass";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new System.Data.SqlClient.SqlParameter("@username", username),
                new System.Data.SqlClient.SqlParameter("@oldPass", oldPass),
                new System.Data.SqlClient.SqlParameter("@newPass", newPass));

            return result > 0;
        }


    }
}
