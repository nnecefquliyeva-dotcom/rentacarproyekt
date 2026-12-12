namespace rentacarproyekt
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabCars;
        private System.Windows.Forms.TabPage tabCustomers;
        private System.Windows.Forms.TabPage tabRentals;
        private System.Windows.Forms.TabPage tabReport;

        // Tab 1: Avtomobillər
        private System.Windows.Forms.GroupBox grpAddCar;
        private System.Windows.Forms.Label lblPlate;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.Button btnAddCar;
        private System.Windows.Forms.DataGridView dgvCars;
        private System.Windows.Forms.Button btnDeleteCar;

        // Tab 2: Müştərilər
        private System.Windows.Forms.GroupBox grpAddCustomer;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.TextBox txtCustName;
        private System.Windows.Forms.Label lblCustPhone;
        private System.Windows.Forms.TextBox txtCustPhone;
        private System.Windows.Forms.Label lblCustLicense;
        private System.Windows.Forms.TextBox txtCustLicense;
        private System.Windows.Forms.Button btnAddCustomer;
        private System.Windows.Forms.DataGridView dgvCustomers;
        private System.Windows.Forms.Button btnDeleteCustomer;

        // Tab 3: İcarə
        private System.Windows.Forms.GroupBox grpRent;
        private System.Windows.Forms.Label lblSelCustomer;
        private System.Windows.Forms.ComboBox cmbCustomers;
        private System.Windows.Forms.Label lblSelCar;
        private System.Windows.Forms.ComboBox cmbCars;
        private System.Windows.Forms.Label lblDays;
        private System.Windows.Forms.NumericUpDown numDays;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnRent;
        private System.Windows.Forms.DataGridView dgvRentals;
        private System.Windows.Forms.Button btnReturn;

        // Tab 4: Statistika
        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.Label lblStatTotalCars;
        private System.Windows.Forms.Label lblStatAvailableCars;
        private System.Windows.Forms.Label lblStatRentedCars;
        private System.Windows.Forms.Label lblStatCustomers;
        private System.Windows.Forms.Label lblStatRevenue;
        private System.Windows.Forms.Button btnRefreshAll;

        private void InitializeComponent()
        {
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabCars = new System.Windows.Forms.TabPage();
            this.tabCustomers = new System.Windows.Forms.TabPage();
            this.tabRentals = new System.Windows.Forms.TabPage();
            this.tabReport = new System.Windows.Forms.TabPage();

            this.grpAddCar = new System.Windows.Forms.GroupBox();
            this.lblPlate = new System.Windows.Forms.Label();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.btnAddCar = new System.Windows.Forms.Button();
            this.dgvCars = new System.Windows.Forms.DataGridView();
            this.btnDeleteCar = new System.Windows.Forms.Button();

            this.grpAddCustomer = new System.Windows.Forms.GroupBox();
            this.lblCustName = new System.Windows.Forms.Label();
            this.txtCustName = new System.Windows.Forms.TextBox();
            this.lblCustPhone = new System.Windows.Forms.Label();
            this.txtCustPhone = new System.Windows.Forms.TextBox();
            this.lblCustLicense = new System.Windows.Forms.Label();
            this.txtCustLicense = new System.Windows.Forms.TextBox();
            this.btnAddCustomer = new System.Windows.Forms.Button();
            this.dgvCustomers = new System.Windows.Forms.DataGridView();
            this.btnDeleteCustomer = new System.Windows.Forms.Button();

            this.grpRent = new System.Windows.Forms.GroupBox();
            this.lblSelCustomer = new System.Windows.Forms.Label();
            this.cmbCustomers = new System.Windows.Forms.ComboBox();
            this.lblSelCar = new System.Windows.Forms.Label();
            this.cmbCars = new System.Windows.Forms.ComboBox();
            this.lblDays = new System.Windows.Forms.Label();
            this.numDays = new System.Windows.Forms.NumericUpDown();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnRent = new System.Windows.Forms.Button();
            this.dgvRentals = new System.Windows.Forms.DataGridView();
            this.btnReturn = new System.Windows.Forms.Button();

            this.grpStats = new System.Windows.Forms.GroupBox();
            this.lblStatTotalCars = new System.Windows.Forms.Label();
            this.lblStatAvailableCars = new System.Windows.Forms.Label();
            this.lblStatRentedCars = new System.Windows.Forms.Label();
            this.lblStatCustomers = new System.Windows.Forms.Label();
            this.lblStatRevenue = new System.Windows.Forms.Label();
            this.btnRefreshAll = new System.Windows.Forms.Button();

            this.tabControlMain.SuspendLayout();
            this.tabCars.SuspendLayout();
            this.tabCustomers.SuspendLayout();
            this.tabRentals.SuspendLayout();
            this.tabReport.SuspendLayout();
            this.grpAddCar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).BeginInit();
            this.grpAddCustomer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).BeginInit();
            this.grpRent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.grpStats.SuspendLayout();
            this.SuspendLayout();

            // tabControlMain
            this.tabControlMain.Controls.Add(this.tabCars);
            this.tabControlMain.Controls.Add(this.tabCustomers);
            this.tabControlMain.Controls.Add(this.tabRentals);
            this.tabControlMain.Controls.Add(this.tabReport);
            this.tabControlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControlMain.Location = new System.Drawing.Point(0, 0);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(780, 480);

            // ================= TAB 1: AVTOMOBİLLƏR =================
            this.tabCars.Controls.Add(this.grpAddCar);
            this.tabCars.Controls.Add(this.dgvCars);
            this.tabCars.Controls.Add(this.btnDeleteCar);
            this.tabCars.Location = new System.Drawing.Point(4, 24);
            this.tabCars.Name = "tabCars";
            this.tabCars.Padding = new System.Windows.Forms.Padding(3);
            this.tabCars.Size = new System.Drawing.Size(772, 452);
            this.tabCars.Text = "1. Avtomobillər";
            this.tabCars.UseVisualStyleBackColor = true;

            this.grpAddCar.Controls.Add(this.lblPlate);
            this.grpAddCar.Controls.Add(this.txtPlate);
            this.grpAddCar.Controls.Add(this.lblModel);
            this.grpAddCar.Controls.Add(this.txtModel);
            this.grpAddCar.Controls.Add(this.lblPrice);
            this.grpAddCar.Controls.Add(this.numPrice);
            this.grpAddCar.Controls.Add(this.btnAddCar);
            this.grpAddCar.Location = new System.Drawing.Point(15, 12);
            this.grpAddCar.Size = new System.Drawing.Size(740, 80);
            this.grpAddCar.TabStop = false;
            this.grpAddCar.Text = "Yeni Avtomobil Əlavə Et";

            this.lblPlate.AutoSize = true;
            this.lblPlate.Location = new System.Drawing.Point(15, 22);
            this.lblPlate.Text = "Dövlət Nömrəsi:";

            this.txtPlate.Location = new System.Drawing.Point(15, 42);
            this.txtPlate.Size = new System.Drawing.Size(130, 23);

            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(160, 22);
            this.lblModel.Text = "Marka / Model:";

            this.txtModel.Location = new System.Drawing.Point(160, 42);
            this.txtModel.Size = new System.Drawing.Size(260, 23);

            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(435, 22);
            this.lblPrice.Text = "Günlük (AZN):";

            this.numPrice.Location = new System.Drawing.Point(435, 42);
            this.numPrice.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numPrice.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numPrice.Size = new System.Drawing.Size(110, 23);
            this.numPrice.Value = new decimal(new int[] { 50, 0, 0, 0 });

            this.btnAddCar.Location = new System.Drawing.Point(565, 40);
            this.btnAddCar.Size = new System.Drawing.Size(155, 26);
            this.btnAddCar.Text = "Əlavə Et";
            this.btnAddCar.UseVisualStyleBackColor = true;
            this.btnAddCar.Click += new System.EventHandler(this.btnAddCar_Click);

            this.dgvCars.AllowUserToAddRows = false;
            this.dgvCars.AllowUserToDeleteRows = false;
            this.dgvCars.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCars.Location = new System.Drawing.Point(15, 104);
            this.dgvCars.MultiSelect = false;
            this.dgvCars.ReadOnly = true;
            this.dgvCars.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCars.Size = new System.Drawing.Size(740, 290);

            this.btnDeleteCar.Location = new System.Drawing.Point(600, 405);
            this.btnDeleteCar.Size = new System.Drawing.Size(155, 32);
            this.btnDeleteCar.Text = "Seçilini Sil";
            this.btnDeleteCar.UseVisualStyleBackColor = true;
            this.btnDeleteCar.Click += new System.EventHandler(this.btnDeleteCar_Click);

            // ================= TAB 2: MÜŞTƏRİLƏR =================
            this.tabCustomers.Controls.Add(this.grpAddCustomer);
            this.tabCustomers.Controls.Add(this.dgvCustomers);
            this.tabCustomers.Controls.Add(this.btnDeleteCustomer);
            this.tabCustomers.Location = new System.Drawing.Point(4, 24);
            this.tabCustomers.Name = "tabCustomers";
            this.tabCustomers.Padding = new System.Windows.Forms.Padding(3);
            this.tabCustomers.Size = new System.Drawing.Size(772, 452);
            this.tabCustomers.Text = "2. Müştərilər";
            this.tabCustomers.UseVisualStyleBackColor = true;

            this.grpAddCustomer.Controls.Add(this.lblCustName);
            this.grpAddCustomer.Controls.Add(this.txtCustName);
            this.grpAddCustomer.Controls.Add(this.lblCustPhone);
            this.grpAddCustomer.Controls.Add(this.txtCustPhone);
            this.grpAddCustomer.Controls.Add(this.lblCustLicense);
            this.grpAddCustomer.Controls.Add(this.txtCustLicense);
            this.grpAddCustomer.Controls.Add(this.btnAddCustomer);
            this.grpAddCustomer.Location = new System.Drawing.Point(15, 12);
            this.grpAddCustomer.Size = new System.Drawing.Size(740, 80);
            this.grpAddCustomer.TabStop = false;
            this.grpAddCustomer.Text = "Yeni Müştəri Qeydiyyatı";

            this.lblCustName.AutoSize = true;
            this.lblCustName.Location = new System.Drawing.Point(15, 22);
            this.lblCustName.Text = "Ad və Soyad:";

            this.txtCustName.Location = new System.Drawing.Point(15, 42);
            this.txtCustName.Size = new System.Drawing.Size(220, 23);

            this.lblCustPhone.AutoSize = true;
            this.lblCustPhone.Location = new System.Drawing.Point(250, 22);
            this.lblCustPhone.Text = "Telefon:";

            this.txtCustPhone.Location = new System.Drawing.Point(250, 42);
            this.txtCustPhone.Size = new System.Drawing.Size(145, 23);

            this.lblCustLicense.AutoSize = true;
            this.lblCustLicense.Location = new System.Drawing.Point(410, 22);
            this.lblCustLicense.Text = "Sürücülük Vəsiqəsi:";

            this.txtCustLicense.Location = new System.Drawing.Point(410, 42);
            this.txtCustLicense.Size = new System.Drawing.Size(140, 23);

            this.btnAddCustomer.Location = new System.Drawing.Point(565, 40);
            this.btnAddCustomer.Size = new System.Drawing.Size(155, 26);
            this.btnAddCustomer.Text = "Əlavə Et";
            this.btnAddCustomer.UseVisualStyleBackColor = true;
            this.btnAddCustomer.Click += new System.EventHandler(this.btnAddCustomer_Click);

            this.dgvCustomers.AllowUserToAddRows = false;
            this.dgvCustomers.AllowUserToDeleteRows = false;
            this.dgvCustomers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCustomers.Location = new System.Drawing.Point(15, 104);
            this.dgvCustomers.MultiSelect = false;
            this.dgvCustomers.ReadOnly = true;
            this.dgvCustomers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCustomers.Size = new System.Drawing.Size(740, 290);

            this.btnDeleteCustomer.Location = new System.Drawing.Point(600, 405);
            this.btnDeleteCustomer.Size = new System.Drawing.Size(155, 32);
            this.btnDeleteCustomer.Text = "Seçilini Sil";
            this.btnDeleteCustomer.UseVisualStyleBackColor = true;
            this.btnDeleteCustomer.Click += new System.EventHandler(this.btnDeleteCustomer_Click);

            // ================= TAB 3: İCARƏ ƏMƏLİYYATLARI =================
            this.tabRentals.Controls.Add(this.grpRent);
            this.tabRentals.Controls.Add(this.dgvRentals);
            this.tabRentals.Controls.Add(this.btnReturn);
            this.tabRentals.Location = new System.Drawing.Point(4, 24);
            this.tabRentals.Name = "tabRentals";
            this.tabRentals.Size = new System.Drawing.Size(772, 452);
            this.tabRentals.Text = "3. İcarə Əməliyyatları";
            this.tabRentals.UseVisualStyleBackColor = true;

            this.grpRent.Controls.Add(this.lblSelCustomer);
            this.grpRent.Controls.Add(this.cmbCustomers);
            this.grpRent.Controls.Add(this.lblSelCar);
            this.grpRent.Controls.Add(this.cmbCars);
            this.grpRent.Controls.Add(this.lblDays);
            this.grpRent.Controls.Add(this.numDays);
            this.grpRent.Controls.Add(this.lblTotal);
            this.grpRent.Controls.Add(this.btnRent);
            this.grpRent.Location = new System.Drawing.Point(15, 12);
            this.grpRent.Size = new System.Drawing.Size(740, 105);
            this.grpRent.TabStop = false;
            this.grpRent.Text = "Yeni İcarə Müqaviləsi";

            this.lblSelCustomer.AutoSize = true;
            this.lblSelCustomer.Location = new System.Drawing.Point(15, 25);
            this.lblSelCustomer.Text = "Müştəri Seçin:";

            this.cmbCustomers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomers.Location = new System.Drawing.Point(15, 45);
            this.cmbCustomers.Size = new System.Drawing.Size(210, 23);

            this.lblSelCar.AutoSize = true;
            this.lblSelCar.Location = new System.Drawing.Point(240, 25);
            this.lblSelCar.Text = "Boş Avtomobil Seçin:";

            this.cmbCars.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCars.Location = new System.Drawing.Point(240, 45);
            this.cmbCars.Size = new System.Drawing.Size(250, 23);
            this.cmbCars.SelectedIndexChanged += new System.EventHandler(this.CalculateTotal);

            this.lblDays.AutoSize = true;
            this.lblDays.Location = new System.Drawing.Point(505, 25);
            this.lblDays.Text = "Gün Sayı:";

            this.numDays.Location = new System.Drawing.Point(505, 45);
            this.numDays.Maximum = new decimal(new int[] { 365, 0, 0, 0 });
            this.numDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.Size = new System.Drawing.Size(75, 23);
            this.numDays.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numDays.ValueChanged += new System.EventHandler(this.CalculateTotal);

            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(15, 78);
            this.lblTotal.Text = "Yekun Məbləğ: 0 AZN";

            this.btnRent.Location = new System.Drawing.Point(595, 42);
            this.btnRent.Size = new System.Drawing.Size(130, 28);
            this.btnRent.Text = "İcarəyə Ver";
            this.btnRent.UseVisualStyleBackColor = true;
            this.btnRent.Click += new System.EventHandler(this.btnRent_Click);

            this.dgvRentals.AllowUserToAddRows = false;
            this.dgvRentals.AllowUserToDeleteRows = false;
            this.dgvRentals.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRentals.Location = new System.Drawing.Point(15, 128);
            this.dgvRentals.MultiSelect = false;
            this.dgvRentals.ReadOnly = true;
            this.dgvRentals.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRentals.Size = new System.Drawing.Size(740, 266);

            this.btnReturn.Location = new System.Drawing.Point(585, 405);
            this.btnReturn.Size = new System.Drawing.Size(170, 32);
            this.btnReturn.Text = "Seçili İcarəni Təhvil Al";
            this.btnReturn.UseVisualStyleBackColor = true;
            this.btnReturn.Click += new System.EventHandler(this.btnReturn_Click);

            // ================= TAB 4: STATİSTİKA =================
            this.tabReport.Controls.Add(this.grpStats);
            this.tabReport.Controls.Add(this.btnRefreshAll);
            this.tabReport.Location = new System.Drawing.Point(4, 24);
            this.tabReport.Name = "tabReport";
            this.tabReport.Size = new System.Drawing.Size(772, 452);
            this.tabReport.Text = "4. Hesabat";
            this.tabReport.UseVisualStyleBackColor = true;

            this.grpStats.Controls.Add(this.lblStatTotalCars);
            this.grpStats.Controls.Add(this.lblStatAvailableCars);
            this.grpStats.Controls.Add(this.lblStatRentedCars);
            this.grpStats.Controls.Add(this.lblStatCustomers);
            this.grpStats.Controls.Add(this.lblStatRevenue);
            this.grpStats.Location = new System.Drawing.Point(20, 20);
            this.grpStats.Size = new System.Drawing.Size(420, 220);
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Ümumi Statistika";

            this.lblStatTotalCars.AutoSize = true;
            this.lblStatTotalCars.Location = new System.Drawing.Point(20, 35);
            this.lblStatTotalCars.Text = "Ümumi Avtomobil Sayı: 0";

            this.lblStatAvailableCars.AutoSize = true;
            this.lblStatAvailableCars.Location = new System.Drawing.Point(20, 68);
            this.lblStatAvailableCars.Text = "Boşda Olan Avtomobillər: 0";

            this.lblStatRentedCars.AutoSize = true;
            this.lblStatRentedCars.Location = new System.Drawing.Point(20, 101);
            this.lblStatRentedCars.Text = "İcarədə Olan Avtomobillər: 0";

            this.lblStatCustomers.AutoSize = true;
            this.lblStatCustomers.Location = new System.Drawing.Point(20, 134);
            this.lblStatCustomers.Text = "Qeydiyyatlı Müştəri Sayı: 0";

            this.lblStatRevenue.AutoSize = true;
            this.lblStatRevenue.Location = new System.Drawing.Point(20, 167);
            this.lblStatRevenue.Text = "Ümumi İcarə Gəliri: 0 AZN";

            this.btnRefreshAll.Location = new System.Drawing.Point(20, 255);
            this.btnRefreshAll.Size = new System.Drawing.Size(160, 32);
            this.btnRefreshAll.Text = "Məlumatları Yenilə";
            this.btnRefreshAll.UseVisualStyleBackColor = true;
            this.btnRefreshAll.Click += new System.EventHandler(this.btnRefreshAll_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(780, 480);
            this.Controls.Add(this.tabControlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rent-a-Car İdarəetmə Sistemi";

            this.tabControlMain.ResumeLayout(false);
            this.tabCars.ResumeLayout(false);
            this.tabCustomers.ResumeLayout(false);
            this.tabRentals.ResumeLayout(false);
            this.tabReport.ResumeLayout(false);
            this.grpAddCar.ResumeLayout(false);
            this.grpAddCar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCars)).EndInit();
            this.grpAddCustomer.ResumeLayout(false);
            this.grpAddCustomer.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomers)).EndInit();
            this.grpRent.ResumeLayout(false);
            this.grpRent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).EndInit();
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
