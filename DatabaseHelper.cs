using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace rentacarproyekt
{
    public class DatabaseHelper
    {
        private readonly string _connectionString = 
            "Server=.\\SQLEXPRESS;Database=RentACarDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Car> GetAllCars()
        {
            var list = new List<Car>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, LicensePlate, BrandModel, DailyPrice, IsAvailable FROM Cars ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Car
                {
                    Id = r.GetInt32(0),
                    LicensePlate = r.GetString(1),
                    BrandModel = r.GetString(2),
                    DailyPrice = r.GetDecimal(3),
                    IsAvailable = r.GetBoolean(4)
                });
            }
            return list;
        }

        public void AddCar(string plate, string model, decimal price)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO Cars (LicensePlate, BrandModel, DailyPrice, IsAvailable) VALUES (@p, @m, @pr, 1)", conn);
            cmd.Parameters.AddWithValue("@p", plate);
            cmd.Parameters.AddWithValue("@m", model);
            cmd.Parameters.AddWithValue("@pr", price);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCar(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Cars WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<Customer> GetAllCustomers()
        {
            var list = new List<Customer>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT Id, FullName, Phone, DriverLicense FROM Customers ORDER BY Id", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Customer
                {
                    Id = r.GetInt32(0),
                    FullName = r.GetString(1),
                    Phone = r.GetString(2),
                    DriverLicense = r.GetString(3)
                });
            }
            return list;
        }

        public void AddCustomer(string fullName, string phone, string license)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("INSERT INTO Customers (FullName, Phone, DriverLicense) VALUES (@n, @p, @l)", conn);
            cmd.Parameters.AddWithValue("@n", fullName);
            cmd.Parameters.AddWithValue("@p", phone);
            cmd.Parameters.AddWithValue("@l", license);
            cmd.ExecuteNonQuery();
        }

        public void DeleteCustomer(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var cmd = new SqlCommand("DELETE FROM Customers WHERE Id = @id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public List<RentalView> GetAllRentals()
        {
            var list = new List<RentalView>();
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            string sql = @"SELECT r.Id, r.CarId, c.FullName, (car.LicensePlate + ' - ' + car.BrandModel) AS CarInfo, 
                                  r.Days, r.TotalAmount, r.RentDate, r.IsReturned
                           FROM Rentals r
                           JOIN Customers c ON r.CustomerId = c.Id
                           JOIN Cars car ON r.CarId = car.Id
                           ORDER BY r.Id DESC";
            using var cmd = new SqlCommand(sql, conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new RentalView
                {
                    Id = r.GetInt32(0),
                    CarId = r.GetInt32(1),
                    CustomerName = r.GetString(2),
                    CarInfo = r.GetString(3),
                    Days = r.GetInt32(4),
                    TotalAmount = r.GetDecimal(5),
                    RentDate = r.GetDateTime(6),
                    IsReturned = r.GetBoolean(7)
                });
            }
            return list;
        }

        public void CreateRental(int customerId, int carId, int days, decimal total)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd1 = new SqlCommand("INSERT INTO Rentals (CustomerId, CarId, Days, TotalAmount, RentDate, IsReturned) VALUES (@cid, @carid, @d, @t, GETDATE(), 0)", conn, tx))
                {
                    cmd1.Parameters.AddWithValue("@cid", customerId);
                    cmd1.Parameters.AddWithValue("@carid", carId);
                    cmd1.Parameters.AddWithValue("@d", days);
                    cmd1.Parameters.AddWithValue("@t", total);
                    cmd1.ExecuteNonQuery();
                }

                using (var cmd2 = new SqlCommand("UPDATE Cars SET IsAvailable = 0 WHERE Id = @carid", conn, tx))
                {
                    cmd2.Parameters.AddWithValue("@carid", carId);
                    cmd2.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public void ReturnRental(int rentalId, int carId)
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();
            try
            {
                using (var cmd1 = new SqlCommand("UPDATE Rentals SET IsReturned = 1 WHERE Id = @rid", conn, tx))
                {
                    cmd1.Parameters.AddWithValue("@rid", rentalId);
                    cmd1.ExecuteNonQuery();
                }

                using (var cmd2 = new SqlCommand("UPDATE Cars SET IsAvailable = 1 WHERE Id = @carid", conn, tx))
                {
                    cmd2.Parameters.AddWithValue("@carid", carId);
                    cmd2.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }
    }
}
