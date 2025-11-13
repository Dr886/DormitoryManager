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
    public class CostDAO
    {
        private static CostDAO instance;
        public static CostDAO Instance
        {
            get { if (instance == null) instance = new CostDAO(); return instance; }
            private set { instance = value; }
        }

        private CostDAO() { }

        public List<CostDTO> LoadCostList()
        {
            List<CostDTO> list = new List<CostDTO>();
            string query = "SELECT * FROM Cost";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
                list.Add(new CostDTO(item));
            return list;
        }

        public bool InsertCost(CostDTO c)
        {
            string query = @"INSERT INTO Cost (expense_id, room_id, type, date, quantity, unit_price, note)
                             VALUES (@id, @room, @type, @date, @qty, @price, @note)";
            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", c.ExpenseId),
                new SqlParameter("@room", c.RoomId),
                new SqlParameter("@type", c.Type),
                new SqlParameter("@date", c.Date),
                new SqlParameter("@qty", c.Quantity),
                new SqlParameter("@price", c.UnitPrice),
                new SqlParameter("@note", c.Note)
            ) > 0;
        }

        public bool UpdateCost(CostDTO c)
        {
            string query = @"UPDATE Cost SET room_id=@room, type=@type, date=@date, quantity=@qty, 
                             unit_price=@price, note=@note WHERE expense_id=@id";
            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", c.ExpenseId),
                new SqlParameter("@room", c.RoomId),
                new SqlParameter("@type", c.Type),
                new SqlParameter("@date", c.Date),
                new SqlParameter("@qty", c.Quantity),
                new SqlParameter("@price", c.UnitPrice),
                new SqlParameter("@note", c.Note)
            ) > 0;
        }

        public bool DeleteCost(string id)
        {
            string query = "DELETE FROM Cost WHERE expense_id=@id";
            return DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@id", id)) > 0;
        }

        public List<CostDTO> SearchCost(string keyword)
        {
            List<CostDTO> list = new List<CostDTO>();
            string query = "SELECT * FROM Cost WHERE type LIKE @kw OR room_id LIKE @kw";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@kw", "%" + keyword + "%"));
            foreach (DataRow item in data.Rows)
                list.Add(new CostDTO(item));
            return list;
        }

    }
}
