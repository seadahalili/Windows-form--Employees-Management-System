using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace EmployeeManagementSystem
{
    public partial class Form1 : Form
    {
        TextBox txtName, txtSurname, txtPosition, txtSalary, txtSearch, txtDepartment;
        DateTimePicker dtpHireDate;
        Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch, btnShowAll, btnTotalSalary;
        DataGridView dgvEmployees;
        ComboBox cmbFilterPosition;
        Label lblTotalSalary;

        string connectionString = "Data Source=employees.db;Version=3;";

        private void CreateDatabase()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"CREATE TABLE IF NOT EXISTS Employees (
                               Id INTEGER PRIMARY KEY AUTOINCREMENT,
                               Name TEXT,
                               Surname TEXT,
                               Position TEXT,
                               Department TEXT,
                               Salary REAL,
                               HireDate TEXT,
                               Status TEXT)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.ExecuteNonQuery();
                try
                {
                    new SQLiteCommand("ALTER TABLE Employees ADD COLUMN Department TEXT", conn).ExecuteNonQuery();
                }
                catch { }

                try
                {
                    new SQLiteCommand("ALTER TABLE Employees ADD COLUMN HireDate TEXT", conn).ExecuteNonQuery();
                }
                catch { }
                try
                {
                    new SQLiteCommand("ALTER TABLE Employees ADD COLUMN Status TEXT DEFAULT 'Active'", conn).ExecuteNonQuery();
                }
                catch { }
            }
        }

        private void SeedData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = @"INSERT INTO Employees (Name, Surname, Position, Department, Salary, HireDate, Status) VALUES
('Ardit', 'Hoxha', 'Software Engineer', 'IT', 900, '2023-01-15', 'Active'),
('Elena', 'Kola', 'Frontend Developer', 'IT', 800, '2022-11-10', 'Inactive'),
('Jon', 'Basha', 'Backend Developer', 'IT', 850, '2023-03-20', 'Active'),
('Sara', 'Dervishi', 'UI/UX Designer', 'Design', 700, '2022-09-05', 'Inactive'),
('Klea', 'Mema', 'QA Engineer', 'QA', 650, '2023-02-01', 'Inactive'),
('Alban', 'Leka', 'DevOps Engineer', 'IT', 950, '2021-12-12', 'Active'),
('Dion', 'Rama', 'Project Manager', 'Management', 1200, '2020-06-25', 'Inactive'),
('Megi', 'Shala', 'HR Specialist', 'HR', 600, '2023-04-11', 'Inactive'),
('Erion', 'Meta', 'System Administrator', 'IT', 900, '2021-08-18', 'Active'),
('Linda', 'Gashi', 'Business Analyst', 'Management', 850, '2022-05-09', 'Active'),
('Besnik', 'Krasniqi', 'Security Engineer', 'IT', 1000, '2023-01-30', 'Active'),
('Arta', 'Hasani', 'Frontend Developer', 'IT', 780, '2022-07-14', 'Active'),
('Florian', 'Deda', 'Backend Developer', 'IT', 870, '2023-02-19', 'Inactive'),
('Ina', 'Pasha', 'QA Engineer', 'QA', 640, '2023-03-10', 'Inactive'),
('Gent', 'Rexha', 'Software Engineer', 'IT', 920, '2022-12-01', 'Active'),
('Ornela', 'Boci', 'UI Designer', 'Design', 690, '2023-01-08', 'Inactive'),
('Kristian', 'Zeka', 'DevOps Engineer', 'IT', 980, '2021-11-20', 'Inactive'),
('Aurel', 'Mali', 'Data Analyst', 'Data', 850, '2022-10-22', 'Active'),
('Rea', 'Cani', 'HR Manager', 'HR', 950, '2021-09-13', 'Inactive'),
('Luan', 'Hysa', 'CTO', 'Management', 1500, '2019-03-01', 'Inactive'),
('Enis', 'Tafa', 'Junior Developer', 'IT', 600, '2023-05-01', 'Active'),
('Bora', 'Zoto', 'Mobile Developer', 'IT', 880, '2022-08-17', 'Active'),
('Arben', 'Sula', 'Database Admin', 'IT', 930, '2021-06-30', 'Active'),
('Elda', 'Marku', 'QA Tester', 'QA', 620, '2023-04-02', 'Active'),
('Ilir', 'Domi', 'Network Engineer', 'IT', 910, '2022-02-25', 'Active');";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.ExecuteNonQuery();
            }
        }

        public Form1()
        {
            InitializeComponent();
            CreateDesign();
            CreateDatabase();
            //SeedData();
            LoadData();
            LoadPositions();
            ClearFields();
            
        }

        private void LoadData()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM Employees";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Employees (Name, Surname, Position, Department, Salary, HireDate, Status) 
                               VALUES (@Name, @Surname, @Position, @Department, @Salary, @HireDate, @Status)";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Surname", txtSurname.Text);
                cmd.Parameters.AddWithValue("@Position", txtPosition.Text);
                cmd.Parameters.AddWithValue("@Salary", decimal.Parse(txtSalary.Text));
                cmd.Parameters.AddWithValue("@Department", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@HireDate", dtpHireDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@Status", "Active");
                cmd.ExecuteNonQuery();
            }

            LoadData();
            LoadPositions();
            ClearFields();
            MessageBox.Show("Employee added!");
        }

        private int selectedId = 0;

        private void dgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvEmployees.Rows[e.RowIndex];

                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtSurname.Text = row.Cells["Surname"].Value.ToString();
                txtPosition.Text = row.Cells["Position"].Value.ToString();
                txtSalary.Text = row.Cells["Salary"].Value.ToString();
                txtDepartment.Text = row.Cells["Department"].Value.ToString();
                dtpHireDate.Value = DateTime.Parse(row.Cells["HireDate"].Value.ToString());
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select an employee first!");
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = @"UPDATE Employees 
                         SET Name=@Name, Surname=@Surname, Position=@Position, Department=@Department, Salary=@Salary, HireDate=@HireDate 
                         WHERE Id=@Id";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Surname", txtSurname.Text);
                cmd.Parameters.AddWithValue("@Position", txtPosition.Text);
                cmd.Parameters.AddWithValue("@Salary", txtSalary.Text);
                cmd.Parameters.AddWithValue("@Id", selectedId);
                cmd.Parameters.AddWithValue("@Department", txtDepartment.Text);
                cmd.Parameters.AddWithValue("@HireDate", dtpHireDate.Value.ToString("yyyy-MM-dd"));
                cmd.ExecuteNonQuery();
            }

            LoadData();
            LoadPositions();
            ClearFields();
            MessageBox.Show("Employee updated!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == 0)
            {
                MessageBox.Show("Select an employee first!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this employee?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.No)
                return;

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "DELETE FROM Employees WHERE Id=@Id";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", selectedId);

                cmd.ExecuteNonQuery();
            }

            LoadData();
            LoadPositions();
            ClearFields();
            MessageBox.Show("Employee deleted!");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtSurname.Clear();
            txtPosition.Clear();
            txtSalary.Clear();
            txtSearch.Clear();
            selectedId = 0;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT * FROM Employees 
                         WHERE Name LIKE @Search 
                         OR Surname LIKE @Search 
                         OR Position LIKE @Search";

                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
        }

        private void cmbFilterPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilterPosition.SelectedItem == null)
                return;

            if (cmbFilterPosition.SelectedItem.ToString() == "All Positions")
            {
                LoadData();
                return;
            }

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT * FROM Employees WHERE Position = @Position";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                adapter.SelectCommand.Parameters.AddWithValue("@Position", cmbFilterPosition.SelectedItem.ToString());

                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvEmployees.DataSource = dt;
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadData();

            if (cmbFilterPosition.Items.Count > 0)
                cmbFilterPosition.SelectedIndex = 0;
        }

        private void btnTotalSalary_Click(object sender, EventArgs e)
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT SUM(Salary) FROM Employees";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);

                object result = cmd.ExecuteScalar();

                if (result != DBNull.Value)
                    lblTotalSalary.Text = "Total: " + result.ToString() + " €";
                else
                    lblTotalSalary.Text = "Total: 0 €";
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            DashboardForm dashboard = new DashboardForm();
            dashboard.ShowDialog();
        }

        private void btnEmployeeCards_Click(object sender, EventArgs e)
        {
            EmployeeCardsForm employeesPage = new EmployeeCardsForm();
            employeesPage.Show();
        }

        private void LoadPositions()
        {
            string selectedPosition = "";

            if (cmbFilterPosition.SelectedItem != null)
                selectedPosition = cmbFilterPosition.SelectedItem.ToString();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT DISTINCT Position FROM Employees";
                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                SQLiteDataReader reader = cmd.ExecuteReader();

                cmbFilterPosition.Items.Clear();
                cmbFilterPosition.Items.Add("All Positions");

                while (reader.Read())
                {
                    cmbFilterPosition.Items.Add(reader["Position"].ToString());
                }
            }

            if (selectedPosition != "" && cmbFilterPosition.Items.Contains(selectedPosition))
                cmbFilterPosition.SelectedItem = selectedPosition;
            else
                cmbFilterPosition.SelectedIndex = 0;
        }

        private void CreateDesign()
        {
            this.WindowState = FormWindowState.Maximized;
            this.Text = "Employee Management System";
            this.Size = new Size(1100, 650);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10);

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 90;
            header.BackColor = Color.FromArgb(15, 23, 42);
            this.Controls.Add(header);

            Button btnDashboard = CreateButton(header, "Dashboard", 850, 25, Color.FromArgb(59, 130, 246));
            btnDashboard.Size = new Size(120, 35);
            btnDashboard.Click += btnDashboard_Click;

            Button btnEmployeeCards = CreateButton(header, "Employees", 990, 25, Color.FromArgb(34, 197, 94));
            btnEmployeeCards.Size = new Size(120, 35);
            btnEmployeeCards.Click += btnEmployeeCards_Click;

            Label title = new Label();
            title.Text = "Employee Management System";
            title.Font = new Font("Segoe UI", 22, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(35, 22);
            header.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Manage company employees, salaries and positions";
            subtitle.Font = new Font("Segoe UI", 10);
            subtitle.ForeColor = Color.FromArgb(203, 213, 225);
            subtitle.AutoSize = true;
            subtitle.Location = new Point(40, 58);
            header.Controls.Add(subtitle);

            Panel formCard = new Panel();
            formCard.Size = new Size(360, 620);
            formCard.Location = new Point(20, 110);
            formCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            formCard.BackColor = Color.White;
            formCard.AutoScroll = true;
            this.Controls.Add(formCard);

            Label cardTitle = new Label();
            cardTitle.Text = "Employee Details";
            cardTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            cardTitle.ForeColor = Color.FromArgb(30, 41, 59);
            cardTitle.AutoSize = true;
            cardTitle.Location = new Point(25, 22);
            formCard.Controls.Add(cardTitle);

            txtName = CreateInput(formCard, "Name", 25, 85);
            txtSurname = CreateInput(formCard, "Surname", 25, 155);
            txtPosition = CreateInput(formCard, "Position", 25, 225);
            txtSalary = CreateInput(formCard, "Salary", 25, 295);
            txtDepartment = CreateInput(formCard, "Department", 25, 365);

            btnAdd = CreateButton(formCard, "Add", 25, 525, Color.FromArgb(34, 197, 94));
            btnUpdate = CreateButton(formCard, "Update", 190, 525, Color.FromArgb(59, 130, 246));
            btnDelete = CreateButton(formCard, "Delete", 25, 570, Color.FromArgb(239, 68, 68));
            btnClear = CreateButton(formCard, "Clear", 190, 570, Color.FromArgb(100, 116, 139));

            Panel tableCard = new Panel();
            tableCard.Size = new Size(635, 455);
            tableCard.Location = new Point(400, 110);
            tableCard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableCard.BackColor = Color.White;
            this.Controls.Add(tableCard);

            Label listTitle = new Label();
            listTitle.Text = "Employees List";
            listTitle.Font = new Font("Segoe UI", 15, FontStyle.Bold);
            listTitle.ForeColor = Color.FromArgb(30, 41, 59);
            listTitle.AutoSize = true;
            listTitle.Location = new Point(25, 22);
            tableCard.Controls.Add(listTitle);

            txtSearch = new TextBox();
            txtSearch.Font = new Font("Segoe UI", 11);
            txtSearch.Size = new Size(370, 30);
            txtSearch.Location = new Point(25, 65);
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tableCard.Controls.Add(txtSearch);

            btnSearch = CreateButton(tableCard, "Search", 410, 63, Color.FromArgb(124, 58, 237));
            btnSearch.Size = new Size(170, 34);
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            btnShowAll = CreateButton(tableCard, "Show All", 25, 485, Color.FromArgb(14, 165, 233));
            btnShowAll.Size = new Size(120, 34);
            btnShowAll.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnShowAll.Location = new Point(25, 485);

            cmbFilterPosition = new ComboBox();
            cmbFilterPosition.Font = new Font("Segoe UI", 10);
            cmbFilterPosition.Size = new Size(180, 30);
            cmbFilterPosition.Location = new Point(160, 485);
            cmbFilterPosition.DropDownStyle = ComboBoxStyle.DropDownList;

            cmbFilterPosition.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tableCard.Controls.Add(cmbFilterPosition);
            tableCard.Size = new Size(835, 660);

            btnTotalSalary = CreateButton(tableCard, "Total Salaries", 560, 500, Color.FromArgb(245, 158, 11));
            btnTotalSalary.Size = new Size(130, 34);
            btnTotalSalary.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            btnTotalSalary.Location = new Point(560, 485);

            lblTotalSalary = new Label();
            lblTotalSalary.Text = "Total: 0";
            lblTotalSalary.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTotalSalary.ForeColor = Color.FromArgb(30, 41, 59);
            lblTotalSalary.AutoSize = true;
            lblTotalSalary.Location = new Point(705, 493);
            lblTotalSalary.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            tableCard.Controls.Add(lblTotalSalary);

            Label hireDateLabel = new Label();
            hireDateLabel.Text = "Hire Date";
            hireDateLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            hireDateLabel.ForeColor = Color.FromArgb(71, 85, 105);
            hireDateLabel.AutoSize = true;
            hireDateLabel.Location = new Point(25, 425);
            formCard.Controls.Add(hireDateLabel);

            dtpHireDate = new DateTimePicker();
            dtpHireDate.Font = new Font("Segoe UI", 10);
            dtpHireDate.Size = new Size(300, 30);
            dtpHireDate.Location = new Point(25, 450);
            dtpHireDate.Format = DateTimePickerFormat.Short;
            formCard.Controls.Add(dtpHireDate);

            dgvEmployees = new DataGridView();
            dgvEmployees.Location = new Point(25, 115);
            dgvEmployees.Size = new Size(tableCard.Width - 50, 340);
            dgvEmployees.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvEmployees.ScrollBars = ScrollBars.Both;
            dgvEmployees.AllowUserToAddRows = false;
            dgvEmployees.BackgroundColor = Color.White;
            dgvEmployees.BorderStyle = BorderStyle.None;
            dgvEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEmployees.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmployees.MultiSelect = false;
            dgvEmployees.ReadOnly = true;
            dgvEmployees.RowHeadersVisible = false;
            dgvEmployees.EnableHeadersVisualStyles = false;
            dgvEmployees.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            dgvEmployees.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEmployees.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dgvEmployees.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgvEmployees.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvEmployees.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            tableCard.Controls.Add(dgvEmployees);

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSearch.Click += btnSearch_Click;
            dgvEmployees.CellClick += dgvEmployees_CellClick;
            btnShowAll.Click += btnShowAll_Click;
            btnTotalSalary.Click += btnTotalSalary_Click;
            cmbFilterPosition.SelectedIndexChanged += cmbFilterPosition_SelectedIndexChanged;
        }

        private TextBox CreateInput(Panel parent, string labelText, int x, int y)
        {
            Label label = new Label();
            label.Text = labelText;
            label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(71, 85, 105);
            label.AutoSize = true;
            label.Location = new Point(x, y - 24);
            parent.Controls.Add(label);

            TextBox textBox = new TextBox();
            textBox.Font = new Font("Segoe UI", 11);
            textBox.Size = new Size(300, 30);
            textBox.Location = new Point(x, y);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            parent.Controls.Add(textBox);

            return textBox;
        }

        private Button CreateButton(Control parent, string text, int x, int y, Color color)
        {
            Button button = new Button();
            button.Text = text;
            button.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            button.Size = new Size(140, 34);
            button.Location = new Point(x, y);
            button.BackColor = color;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            parent.Controls.Add(button);

            return button;
        }
    }
}
