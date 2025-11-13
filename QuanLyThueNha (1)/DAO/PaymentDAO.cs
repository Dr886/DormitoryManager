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
    public class PaymentDAO
    {
        private static PaymentDAO instance;
        public static PaymentDAO Instance
        {
            get { if (instance == null) instance = new PaymentDAO(); return instance; }
            private set { instance = value; }
        }

        private PaymentDAO() { }

        public List<PaymentDTO> LoadPaymentList()
        {
            List<PaymentDTO> list = new List<PaymentDTO>();
            string query = "SELECT * FROM Payment";
            DataTable data = DataProvider.Instance.ExecuteQuery(query);
            foreach (DataRow item in data.Rows)
                list.Add(new PaymentDTO(item));
            return list;
        }

        public bool InsertPayment(PaymentDTO p)
        {
            string query = @"INSERT INTO Payment (payment_id, contract_id, month, rent_amount, elec_fee, water_fee, parking_fee, paid_amount, status)
                             VALUES (@id, @contract, @month, @rent, @elec, @water, @park, @paid, @status)";
            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", p.PaymentId),
                new SqlParameter("@contract", p.ContractId),
                new SqlParameter("@month", p.Month),
                new SqlParameter("@rent", p.RentAmount),
                new SqlParameter("@elec", p.ElecFee),
                new SqlParameter("@water", p.WaterFee),
                new SqlParameter("@park", p.ParkingFee),
                new SqlParameter("@paid", p.PaidAmount),
                new SqlParameter("@status", p.Status)
            ) > 0;
        }

        public bool UpdatePayment(PaymentDTO p)
        {
            string query = @"UPDATE Payment SET contract_id=@contract, month=@month, rent_amount=@rent, elec_fee=@elec,
                             water_fee=@water, parking_fee=@park, paid_amount=@paid, status=@status WHERE payment_id=@id";
            return DataProvider.Instance.ExecuteNonQuery(query,
                new SqlParameter("@id", p.PaymentId),
                new SqlParameter("@contract", p.ContractId),
                new SqlParameter("@month", p.Month),
                new SqlParameter("@rent", p.RentAmount),
                new SqlParameter("@elec", p.ElecFee),
                new SqlParameter("@water", p.WaterFee),
                new SqlParameter("@park", p.ParkingFee),
                new SqlParameter("@paid", p.PaidAmount),
                new SqlParameter("@status", p.Status)
            ) > 0;
        }

        public bool DeletePayment(string id)
        {
            string query = "DELETE FROM Payment WHERE payment_id=@id";
            return DataProvider.Instance.ExecuteNonQuery(query, new SqlParameter("@id", id)) > 0;
        }

        public List<PaymentDTO> SearchPayment(string keyword)
        {
            string query = "SELECT * FROM Payment WHERE contract_id LIKE @keyword OR payment_id LIKE @keyword";
            DataTable data = DataProvider.Instance.ExecuteQuery(query, new SqlParameter("@keyword", "%" + keyword + "%"));

            List<PaymentDTO> list = new List<PaymentDTO>();
            foreach (DataRow row in data.Rows)
            {
                list.Add(new PaymentDTO(row));
            }
            return list;
        }

    }
}
