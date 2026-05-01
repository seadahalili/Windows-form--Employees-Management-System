using System;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public class EmployeeCardsForm : Form
    {
        //Button btnAll, btnActive, btnInactive, btnIT, btnDesign;
        FlowLayoutPanel cardsPanel;
        TextBox txtSearch;
        ComboBox cmbDepartment, cmbStatus;
        string connectionString = "Data Source=employees.db;Version=3;";

        public EmployeeCardsForm()
        {
            CreatePage();
        }

        private Button CreateNavButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(110, 38);
            btn.Location = new Point(x, y);
            btn.BackColor = Color.FromArgb(39, 39, 42);
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            return btn;
        }

        private void CreatePage()
        {
            this.Text = "Employees";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(245, 246, 250);
            this.Font = new Font("Segoe UI", 10);

            Panel topBar = new Panel();
            topBar.Dock = DockStyle.Top;
            topBar.Height = 95;
            topBar.BackColor = Color.FromArgb(24, 24, 27);
            this.Controls.Add(topBar);

            Label logo = new Label();
            logo.Text = "●  EMPLOYEE SYSTEM";
            logo.Font = new Font("Segoe UI", 13, FontStyle.Bold);
            logo.ForeColor = Color.White;
            logo.AutoSize = true;
            logo.Location = new Point(35, 35);
            topBar.Controls.Add(logo);

            Button navDashboard = CreateNavButton("Dashboard", 260, 30);
            Button navEmployees = CreateNavButton("Employees", 380, 30);
            Button navReports = CreateNavButton("Reports", 500, 30);

            topBar.Controls.Add(navDashboard);
            topBar.Controls.Add(navEmployees);
            topBar.Controls.Add(navReports);

            navDashboard.Click += (s, e) =>
            {
                DashboardForm dashboard = new DashboardForm();
                dashboard.Show();
            };

            navEmployees.Click += (s, e) =>
            {
                LoadEmployeeCards();
            };

            navReports.Click += (s, e) =>
            {
                MessageBox.Show("Reports section can be added later.");
            };

            Panel main = new Panel();
            main.Location = new Point(0, 95);
            main.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 95);
            main.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            main.BackColor = Color.FromArgb(245, 246, 250);
            main.AutoScroll = true;
            this.Controls.Add(main);

            Label title = new Label();
            title.Text = "Employees";
            title.Font = new Font("Segoe UI", 28, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 24, 27);
            title.AutoSize = true;
            title.Location = new Point(45, 45);
            main.Controls.Add(title);

            txtSearch = new TextBox();
            txtSearch.Size = new Size(260, 34);
            txtSearch.Location = new Point(45, 110);
            txtSearch.Font = new Font("Segoe UI", 10);
            txtSearch.TextChanged += (s, e) => LoadEmployeeCards();
            main.Controls.Add(txtSearch);

            cmbStatus = new ComboBox();
            cmbStatus.Size = new Size(130, 34);
            cmbStatus.Location = new Point(325, 110);
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new string[] { "All Status", "Active", "Inactive" });
            cmbStatus.SelectedIndex = 0;
            cmbStatus.SelectedIndexChanged += (s, e) => LoadEmployeeCards();
            main.Controls.Add(cmbStatus);

            cmbDepartment = new ComboBox();
            cmbDepartment.Size = new Size(150, 34);
            cmbDepartment.Location = new Point(475, 110);
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.SelectedIndexChanged += (s, e) => LoadEmployeeCards();
            main.Controls.Add(cmbDepartment);

            //LoadDepartmentsToCombo();

            cardsPanel = new FlowLayoutPanel();
            cardsPanel.Location = new Point(35, 175);
            cardsPanel.AutoSize = true;
            cardsPanel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            cardsPanel.WrapContents = true;
            cardsPanel.FlowDirection = FlowDirection.LeftToRight;
            cardsPanel.BackColor = Color.Transparent;
            cardsPanel.Padding = new Padding(5);
            cardsPanel.AutoScroll = false;
            cardsPanel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            main.Controls.Add(cardsPanel);

            cardsPanel.Width = main.ClientSize.Width - 70;

            main.Resize += (s, e) =>
            {
                cardsPanel.Width = main.ClientSize.Width - 70;
            };

            LoadDepartmentsToCombo();
            LoadEmployeeCards();
        }

        private Button CreateFilterButton(string text, int x, int y)
        {
            Button btn = new Button();
            btn.Text = text;
            btn.Size = new Size(80, 34);
            btn.Location = new Point(x, y);
            btn.BackColor = Color.White;
            btn.ForeColor = Color.FromArgb(24, 24, 27);
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            return btn;
        }

        private void LoadEmployeeCards()
        {
            cardsPanel.Controls.Clear();

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                string query = @"SELECT Name, Surname, Position, Department, Salary, HireDate, Status 
                         FROM Employees
                         WHERE (Name LIKE @Search OR Surname LIKE @Search OR Position LIKE @Search)";

                if (cmbStatus != null && cmbStatus.SelectedItem.ToString() != "All Status")
                    query += " AND Status = @Status";

                if (cmbDepartment != null && cmbDepartment.SelectedItem.ToString() != "All Departments")
                    query += " AND Department = @Department";

                SQLiteCommand cmd = new SQLiteCommand(query, conn);
                cmd.Parameters.AddWithValue("@Search", "%" + txtSearch.Text + "%");

                if (cmbStatus != null && cmbStatus.SelectedItem.ToString() != "All Status")
                    cmd.Parameters.AddWithValue("@Status", cmbStatus.SelectedItem.ToString());

                if (cmbDepartment != null && cmbDepartment.SelectedItem.ToString() != "All Departments")
                    cmd.Parameters.AddWithValue("@Department", cmbDepartment.SelectedItem.ToString());

                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string fullName = reader["Name"].ToString() + " " + reader["Surname"].ToString();
                    string position = reader["Position"].ToString();
                    string department = reader["Department"].ToString();
                    string salary = reader["Salary"].ToString() + " €";
                    string hireDate = reader["HireDate"].ToString();
                    string status = reader["Status"].ToString();

                    cardsPanel.Controls.Add(CreateEmployeeCard(fullName, position, department, salary, hireDate, status));
                }
            }
        }

        private void LoadDepartmentsToCombo()
        {
            cmbDepartment.Items.Clear();
            cmbDepartment.Items.Add("All Departments");

            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();

                SQLiteCommand cmd = new SQLiteCommand("SELECT DISTINCT Department FROM Employees", conn);
                SQLiteDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                    cmbDepartment.Items.Add(reader["Department"].ToString());
            }

            cmbDepartment.SelectedIndex = 0;
        }

        private Panel CreateEmployeeCard(string name, string position, string department, string salary, string hireDate, string employeeStatus)
        {
            Panel card = new Panel();
            card.Size = new Size(245, 300);
            card.BackColor = Color.White;
            card.Margin = new Padding(15);
            card.Padding = new Padding(10);

            Label menu = new Label();
            menu.Text = "⋮";
            menu.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            menu.ForeColor = Color.FromArgb(120, 120, 125);
            menu.AutoSize = true;
            menu.Location = new Point(210, 10);
            card.Controls.Add(menu);

            Label avatar = new Label();
            avatar.Text = name.Substring(0, 1).ToUpper();
            avatar.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            avatar.ForeColor = Color.White;
            avatar.BackColor = Color.FromArgb(59, 130, 246);
            avatar.TextAlign = ContentAlignment.MiddleCenter;
            avatar.Size = new Size(70, 70);
            avatar.Location = new Point(87, 28);
            card.Controls.Add(avatar);

            Label lblName = new Label();
            lblName.Text = name;
            lblName.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(24, 24, 27);
            lblName.AutoSize = false;
            lblName.TextAlign = ContentAlignment.MiddleCenter;
            lblName.Size = new Size(220, 25);
            lblName.Location = new Point(12, 108);
            card.Controls.Add(lblName);

            Label lblPosition = new Label();
            lblPosition.Text = position;
            lblPosition.Font = new Font("Segoe UI", 9);
            lblPosition.ForeColor = Color.FromArgb(100, 116, 139);
            lblPosition.AutoSize = false;
            lblPosition.TextAlign = ContentAlignment.MiddleCenter;
            lblPosition.Size = new Size(220, 22);
            lblPosition.Location = new Point(12, 132);
            card.Controls.Add(lblPosition);

            Label status = new Label();
            status.Text = employeeStatus.ToUpper();
            status.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            status.TextAlign = ContentAlignment.MiddleCenter;
            status.Size = new Size(80, 24);
            status.Location = new Point(82, 160);

            if (employeeStatus == "Active")
            {
                status.ForeColor = Color.FromArgb(34, 100, 70);
                status.BackColor = Color.FromArgb(220, 252, 231);
            }
            else
            {
                status.ForeColor = Color.FromArgb(100, 60, 120);
                status.BackColor = Color.FromArgb(243, 232, 255);
            }

            card.Controls.Add(status);

            Panel infoBox = new Panel();
            infoBox.Size = new Size(205, 82);
            infoBox.Location = new Point(20, 198);
            infoBox.BackColor = Color.FromArgb(246, 240, 255);
            card.Controls.Add(infoBox);

            Label lblDepartment = CreateInfo("Department", department, 10, 10);
            Label lblHireDate = CreateInfo("Hire Date", hireDate, 10, 42);

            infoBox.Controls.Add(lblDepartment);
            infoBox.Controls.Add(lblHireDate);

            Label lblSalary = new Label();
            lblSalary.Text = salary;
            lblSalary.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSalary.ForeColor = Color.FromArgb(24, 24, 27);
            lblSalary.AutoSize = true;
            lblSalary.Location = new Point(150, 10);
            infoBox.Controls.Add(lblSalary);

            //int originalY = card.Location.Y;
            card.MouseEnter += (s, e) =>
            {
                card.BackColor = Color.FromArgb(248, 250, 252);
            };

            card.MouseLeave += (s, e) =>
            {
                card.BackColor = Color.White;
            };

            card.Click += (s, e) =>
            {
                ShowEmployeeDetails(name, position, department, salary, hireDate, employeeStatus);
            };

            return card;
        }

        private Label CreateInfo(string key, string value, int x, int y)
        {
            Label label = new Label();
            label.Text = key + "     " + value;
            label.Font = new Font("Segoe UI", 8, FontStyle.Bold);
            label.ForeColor = Color.FromArgb(45, 45, 55);
            label.AutoSize = true;
            label.Location = new Point(x, y);
            return label;
        }

        private void ShowEmployeeDetails(string name, string position, string department, string salary, string hireDate, string status)
        {
            Form details = new Form();
            details.Text = "Employee Profile";
            details.Size = new Size(430, 360);
            details.StartPosition = FormStartPosition.CenterScreen;
            details.BackColor = Color.FromArgb(245, 246, 250);

            Label title = new Label();
            title.Text = name;
            title.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            title.ForeColor = Color.FromArgb(24, 24, 27);
            title.AutoSize = true;
            title.Location = new Point(30, 30);
            details.Controls.Add(title);

            Label info = new Label();
            info.Text =
                $"Position: {position}\n\n" +
                $"Department: {department}\n\n" +
                $"Salary: {salary}\n\n" +
                $"Hire Date: {hireDate}\n\n" +
                $"Status: {status}";
            info.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            info.ForeColor = Color.FromArgb(45, 45, 55);
            info.AutoSize = true;
            info.Location = new Point(35, 90);
            details.Controls.Add(info);

            details.ShowDialog();
        }
    }
}