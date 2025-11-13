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
    public class ServiceFeeDAO
    {
        private static ServiceFeeDAO instance;
        public static ServiceFeeDAO Instance
        {
            get { if (instance == null) instance = new ServiceFeeDAO(); return instance; }
        }

        private ServiceFeeDAO() { }

        public List<ServiceFeeDTO> GetAll()
        {
            List<ServiceFeeDTO> list = new List<ServiceFeeDTO>();
            string query = "SELECT * FROM ServiceFee";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);

            foreach (DataRow row in data.Rows)
            {
                list.Add(new ServiceFeeDTO(row));
            }

            return list;
        }

        public bool UpdateFee(string feeName, decimal amount)
        {
            string query = "UPDATE ServiceFee SET amount = @amount WHERE fee_name = @name";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@feename", feeName), new SqlParameter("@amount", amount));
            return result > 0;
        }
    }
}
