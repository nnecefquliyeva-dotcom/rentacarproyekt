using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace rentacarproyekt
{
    public partial class Form1 : Form
    {
        private readonly DatabaseHelper _db = new DatabaseHelper();
        private List<Car> _cars = new List<Car>();
        private List<Customer> _customers = new List<Customer>();
        private List<RentalView> _rentals = new List<RentalView>();

        public Form1()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            try
            {
                _cars = _db.GetAllCars();
                _customers = _db.GetAllCustomers();
                _rentals = _db.GetAllRentals();

                // 1. Avtomobillər cədvəli
                dgvCars.DataSource = null;
                dgvCars.DataSource = _cars.Select(c => new
                {
                    ID = c.Id,
                    Nömrə = c.LicensePlate,
                    Model = c.BrandModel,
                    Günlük_Qiymət = $"{c.DailyPrice} AZN",
                    Vəziyyət = c.Status
                }).ToList();

                // 2. Müştərilər cədvəli
                dgvCustomers.DataSource = null;
                dgvCustomers.DataSource = _customers.Select(c => new
                {
                    ID = c.Id,
                    Ad_Soyad = c.FullName,
                    Telefon = c.Phone,
                    Vəsiqə_Nömrəsi = c.DriverLicense
                }).ToList();

                // 3. İcarə ComboBox və cədvəli
                cmbCustomers.DataSource = null;
                cmbCustomers.DataSource = _customers;
                cmbCustomers.DisplayMember = "DisplayText";
                cmbCustomers.ValueMember = "Id";

                cmbCars.DataSource = null;
                cmbCars.DataSource = _cars.Where(c => c.IsAvailable).ToList();
                cmbCars.DisplayMember = "DisplayText";
                cmbCars.ValueMember = "Id";

                dgvRentals.DataSource = null;
                dgvRentals.DataSource = _rentals.Select(r => new
                {
                    ID = r.Id,
                    Müştəri = r.CustomerName,
                    Avtomobil = r.CarInfo,
                    Gün = r.Days,
                    Məbləğ = $"{r.TotalAmount} AZN",
                    Tarix = r.RentDate.ToString("dd.MM.yyyy HH:mm"),
                    Status = r.IsReturned ? "Təhvil verilib" : "Aktiv"
                }).ToList();

                // 4. Statistika
                lblStatTotalCars.Text = $"Ümumi Avtomobil Sayı: {_cars.Count}";
                lblStatAvailableCars.Text = $"Boşda Olan Avtomobillər: {_cars.Count(c => c.IsAvailable)}";
                lblStatRentedCars.Text = $"İcarədə Olan Avtomobillər: {_cars.Count(c => !c.IsAvailable)}";
                lblStatCustomers.Text = $"Qeydiyyatlı Müştəri Sayı: {_customers.Count}";
                lblStatRevenue.Text = $"Ümumi İcarə Gəliri: {_rentals.Sum(r => r.TotalAmount)} AZN";

                CalculateTotal(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("SQL Baza xətası:\n" + ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- AVTOMOBİL ƏMƏLİYYATLARI ---
        private void btnAddCar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPlate.Text) || string.IsNullOrWhiteSpace(txtModel.Text))
            {
                MessageBox.Show("Nömrə və model xanalarını doldurun.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _db.AddCar(txtPlate.Text.Trim().ToUpper(), txtModel.Text.Trim(), numPrice.Value);
                txtPlate.Clear();
                txtModel.Clear();
                LoadAllData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Bu dövlət nömrəsi artıq bazada var.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.CurrentRow == null) return;
            int id = (int)dgvCars.CurrentRow.Cells["ID"].Value;

            try
            {
                _db.DeleteCar(id);
                LoadAllData();
            }
            catch (SqlException)
            {
                MessageBox.Show("Bu avtomobil icarə tarixçəsində olduğu üçün silinə bilməz.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- MÜŞTƏRİ ƏMƏLİYYATLARI ---
        private void btnAddCustomer_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustName.Text) || string.IsNullOrWhiteSpace(txtCustPhone.Text) || string.IsNullOrWhiteSpace(txtCustLicense.Text))
            {
                MessageBox.Show("Bütün müştəri xanalarını doldurun.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _db.AddCustomer(txtCustName.Text.Trim(), txtCustPhone.Text.Trim(), txtCustLicense.Text.Trim().ToUpper());
                txtCustName.Clear();
                txtCustPhone.Clear();
                txtCustLicense.Clear();
                LoadAllData();
            }
            catch (SqlException ex) when (ex.Number == 2627)
            {
                MessageBox.Show("Bu sürücülük vəsiqəsi artıq qeydiyyatdadır.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDeleteCustomer_Click(object sender, EventArgs e)
        {
            if (dgvCustomers.CurrentRow == null) return;
            int id = (int)dgvCustomers.CurrentRow.Cells["ID"].Value;

            try
            {
                _db.DeleteCustomer(id);
                LoadAllData();
            }
            catch (SqlException)
            {
                MessageBox.Show("Bu müştərinin icarə tarixçəsi olduğu üçün silinə bilməz.", "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- İCARƏ ƏMƏLİYYATLARI ---
        private void CalculateTotal(object sender, EventArgs e)
        {
            if (cmbCars.SelectedItem is Car selectedCar)
                lblTotal.Text = $"Yekun Məbləğ: {selectedCar.DailyPrice * numDays.Value} AZN";
            else
                lblTotal.Text = "Yekun Məbləğ: 0 AZN";
        }

        private void btnRent_Click(object sender, EventArgs e)
        {
            if (cmbCustomers.SelectedItem is not Customer customer || cmbCars.SelectedItem is not Car car)
            {
                MessageBox.Show("Müştəri və boş avtomobil seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int days = (int)numDays.Value;
            decimal total = car.DailyPrice * days;

            _db.CreateRental(customer.Id, car.Id, days, total);
            numDays.Value = 1;
            LoadAllData();
            MessageBox.Show("İcarə müqaviləsi yaradıldı!", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dgvRentals.CurrentRow == null) return;
            int rentalId = (int)dgvRentals.CurrentRow.Cells["ID"].Value;
            var rental = _rentals.FirstOrDefault(r => r.Id == rentalId);

            if (rental == null || rental.IsReturned)
            {
                MessageBox.Show("Bu müqavilə artıq bağlanıb.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _db.ReturnRental(rental.Id, rental.CarId);
            LoadAllData();
            MessageBox.Show("Avtomobil təhvil alındı.", "Uğurlu", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefreshAll_Click(object sender, EventArgs e)
        {
            LoadAllData();
        }
    }
}
