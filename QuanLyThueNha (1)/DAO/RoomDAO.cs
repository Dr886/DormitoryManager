using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyThueNha.DTO;

namespace QuanLyThueNha.DAO
{
    public class RoomDAO
    {
        private static RoomDAO instance;
        public static RoomDAO Instance
        {
            get { if (instance == null) instance = new RoomDAO(); return instance; }
            private set { instance = value; }
        }

        private RoomDAO() { }

        public bool CheckRoomExists(string roomId)
        {
            string query = "SELECT COUNT(*) FROM Room WHERE room_id = @room_id";
            object result = DataProvider.Instance.ExecuteScalar(query, new SqlParameter("@room_id", roomId));
            return Convert.ToInt32(result) > 0;
        }


        public List<RoomDTO> GetRoomList()
        {
            List<RoomDTO> list = new List<RoomDTO>();
            string query = "SELECT * FROM Room";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
                list.Add(new RoomDTO(item));
            return list;
        }

        public bool InsertRoom(RoomDTO room)
        {
            string query = @"INSERT INTO Room (room_id, room_name, price, area, bonus_fee, note, quantity, status, room_type)
                             VALUES (@id, @name, @price, @area, @bonus, @note, @qty, @status, @type)";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", room.RoomId),
                new SqlParameter("@name", room.RoomName),
                new SqlParameter("@price", room.Price),
                new SqlParameter("@area", room.Area),
                new SqlParameter("@bonus", room.BonusFee),
                new SqlParameter("@note", room.Note),
                new SqlParameter("@qty", room.Quantity),
                new SqlParameter("@status", room.Status),
                new SqlParameter("@type", room.RoomType));
            return result > 0;
        }

        public bool UpdateRoom(RoomDTO room)
        {
            string query = @"UPDATE Room SET 
                                room_name=@name, price=@price, area=@area, bonus_fee=@bonus, 
                                note=@note, quantity=@qty, status=@status, room_type=@type
                             WHERE room_id=@id";
            int result = DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", room.RoomId),
                new SqlParameter("@name", room.RoomName),
                new SqlParameter("@price", room.Price),
                new SqlParameter("@area", room.Area),
                new SqlParameter("@bonus", room.BonusFee),
                new SqlParameter("@note", room.Note),
                new SqlParameter("@qty", room.Quantity),
                new SqlParameter("@status", room.Status),
                new SqlParameter("@type", room.RoomType));
            return result > 0;
        }

        public bool DeleteRoom(string roomId)
        {
            if (HasActiveContract(roomId))
            {
                MessageBox.Show("Không thể xóa phòng khi khách chưa hết hạn hợp đồng!", "Cảnh báo");
                return false;
            }

            string query = "DELETE FROM Room WHERE room_id = @roomId";
            int result = DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@roomId", roomId));
            return result > 0;
        }


        public List<RoomDTO> SearchRoom(string keyword)
        {
            List<RoomDTO> list = new List<RoomDTO>();
            string query = "SELECT * FROM Room WHERE room_name LIKE @kw OR room_id LIKE @kw";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@kw", "%" + keyword + "%"));

            foreach (DataRow row in data.Rows)
            {
                list.Add(new RoomDTO(row));
            }

            return list;
        }

        public bool HasActiveContract(string roomId)
        {
            string query = "SELECT COUNT(*) FROM Contract WHERE room_id = @roomId AND end_date > GETDATE() AND status = N'Hiệu lực'";
            object result = DataProvider.Instance.ExecuteScalar(query, new SqlParameter("@roomId", roomId));
            return Convert.ToInt32(result) > 0;
        }

    }
}
