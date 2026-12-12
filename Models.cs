using System;

namespace rentacarproyekt
{
    public class Car
    {
        public int Id { get; set; }
        public string LicensePlate { get; set; }
        public string BrandModel { get; set; }
        public decimal DailyPrice { get; set; }
        public bool IsAvailable { get; set; }
        public string Status => IsAvailable ? "Boşdadır" : "İcarədədir";
        public string DisplayText => $"{LicensePlate} - {BrandModel} ({DailyPrice} AZN/gün)";
    }

    public class Customer
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DriverLicense { get; set; }
        public string DisplayText => $"{FullName} ({DriverLicense})";
    }

    public class RentalView
    {
        public int Id { get; set; }
        public int CarId { get; set; }
        public string CustomerName { get; set; }
        public string CarInfo { get; set; }
        public int Days { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime RentDate { get; set; }
        public bool IsReturned { get; set; }
    }
}
