using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThueNha.DTO
{
    public class User
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }

        public User() { }

        public User(System.Data.DataRow row)
        {
            Username = row["username"].ToString();
            Password = row["password"].ToString();
            FullName = row["full_name"].ToString();
            Role = row["role"].ToString();
        }
    }
}
