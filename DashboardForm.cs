using System;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Windows.Forms;

namespace EmployeeManagementSystem
{
    public class DashboardForm : Form
    {
        Label lblTotalEmployees, lblTotalSalary, lblAvgSalary, lblMaxSalary, lblDepartments;
        DataGridView dgvTopEmployees, dgvDepartments;
        string connectionString = "Data Source=employees.db;Version=3;";

        public DashboardForm()
        {
            CreateDashboard();
            LoadStats();
            LoadTopEmployees();
            LoadDepartments();
        }

        private void CreateDashboard()
        {
            this.Text = "Company Dashboard";
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.FromArgb(241, 245, 249);
            this.Font = new Font("Segoe UI", 10);

            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 110;
            header.BackColor = Color.FromArgb(15, 23, 42);
            this.Controls.Add(header);

            Label title = new Label();
            title.Text = "Company Dashboard";
            title.Font = new Font("Segoe UI", 26, FontStyle.Bold);
            title.ForeColor = Color.White;
            title.AutoSize = true;
            title.Location = new Point(45, 25);
            header.Controls.Add(title);

            Label subtitle = new Label();
            subtitle.Text = "Overview of employees, departments and salary statistics";
            subtitle.Font = new Font("Segoe UI", 11);
            subtitle.ForeColor = Color.FromArgb(203, 213, 225);
            subtitle.AutoSize = true;
            subtitle.Location = new Point(48, 75);
            header.Controls.Add(subtitle);

            Panel content = new Panel();
            content.Location = new Point(0, 110);
            content.Size = new Size(this.ClientSize.Width, this.ClientSize.Height - 110);
            content.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            content.AutoScroll = true;
            content.BackColor = Color.FromArgb(241, 245, 249);
            this.Controls.Add(content);

            FlowLayoutPanel cardsRow = new FlowLayoutPanel();
            cardsRow.Location = new Point(35, 35);
            cardsRow.Size = new Size(1280, 150);
            cardsRow.AutoScroll = false;
            cardsRow.WrapContents = false;
            cardsRow.BackColor = Color.Transparent;
            content.Controls.Add(cardsRow);

            lblTotalEmployees = CreateCard(cardsRow, "👥", "Total Employees", Color.FromArgb(59, 130, 246));
            lblTotalSalary = CreateCard(cardsRow, "💰", "Total Salaries", Color.FromArgb(34, 197, 94));
            lblAvgSalary = CreateCard(cardsRow, "📊", "Average Salary", Color.FromArgb(245, 158, 11));
            lblMaxSalary = CreateCard(cardsRow, "🏆", "Highest Salary", Color.FromArgb(139, 92, 246));
            lblDepartments = CreateCard(cardsRow, "🏢", "Departments", Color.FromArgb(14, 165, 233));

            Panel topPanel = CreateSection(content, "Top Paid Employees", 40, 230, 620, 390);
            dgvTopEmployees = CreateGrid(topPanel, 25, 70, 570, 285);

            Panel depPanel = CreateSection(content, "Employees by Department", 700, 230, 580, 390);
            dgvDepartments = CreateGrid(depPanel, 25, 70, 530, 285);
        }

        private Label CreateCard(Control parent, string icon, string title, Color accent)
        {
            Panel card = new Panel();
            card.Size = new Size(230, 125);
            card.Margin = new Padding(0, 0, 25, 0);
            card.BackColor = Color.White;
            parent.Controls.Add(card);

            Panel bar = new Panel();
            bar.Size = new Size(7, 125);
            bar.Location = new Point(0, 0);
            bar.BackColor = accent;
            card.Controls.Add(bar);

            Label iconLabel = new Label();
            iconLabel.Text = icon;
            iconLabel.Font = new Font("Segoe UI Emoji", 22);
            iconLabel.AutoSize = true;
            iconLabel.Location = new Point(22, 22);
            card.Controls.Add(iconLabel);

            Label titleLabel = new Label();
            titleLabel.Text = title;
            titleLabel.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(100, 116, 139);
            titleLabel.AutoSize = true;
            titleLabel.Location = new Point(78, 27);
            card.Controls.Add(titleLabel);

            Label valueLabel = new Label();
            valueLabel.Text = "0";
            valueLabel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            valueLabel.ForeColor = Color.FromArgb(15, 23, 42);
            valueLabel.AutoSize = true;
            valueLabel.Location = new Point(78, 60);
            card.Controls.Add(valueLabel);

            return valueLabel;
        }

        private Panel CreateSection(Control parent, string title, int x, int y, int w, int h)
        {
            Panel shadow = new Panel();
            shadow.Size = new Size(w, h);
            shadow.Location = new Point(x + 6, y + 6);
            shadow.BackColor = Color.FromArgb(226, 232, 240);
            parent.Controls.Add(shadow);

            Panel panel = new Panel();
            panel.Size = new Size(w, h);
            panel.Location = new Point(x, y);
            panel.BackColor = Color.White;
            parent.Controls.Add(panel);
            panel.BringToFront();

            Label lbl = new Label();
            lbl.Text = title;
            lbl.Font = new Font("Segoe UI", 17, FontStyle.Bold);
            lbl.ForeColor = Color.FromArgb(15, 23, 42);
            lbl.AutoSize = true;
            lbl.Location = new Point(25, 22);
            panel.Controls.Add(lbl);

            return panel;
        }

        private DataGridView CreateGrid(Control parent, int x, int y, int w, int h)
        {
            DataGridView grid = new DataGridView();
            grid.Location = new Point(x, y);
            grid.Size = new Size(w, h);
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(15, 23, 42);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            parent.Controls.Add(grid);
            return grid;
        }

        private void LoadStats()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                lblTotalEmployees.Text = GetValue(conn, "SELECT COUNT(*) FROM Employees", false);
                lblTotalSalary.Text = GetValue(conn, "SELECT SUM(Salary) FROM Employees", true);
                lblAvgSalary.Text = GetValue(conn, "SELECT AVG(Salary) FROM Employees", true);
                lblMaxSalary.Text = GetValue(conn, "SELECT MAX(Salary) FROM Employees", true);
                lblDepartments.Text = GetValue(conn, "SELECT COUNT(DISTINCT Department) FROM Employees", false);
            }
        }

        private void LoadTopEmployees()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT Name, Surname, Position, Department, Salary 
                                 FROM Employees 
                                 ORDER BY Salary DESC LIMIT 8";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvTopEmployees.DataSource = dt;
            }
        }

        private void LoadDepartments()
        {
            using (SQLiteConnection conn = new SQLiteConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT Department, COUNT(*) AS Employees, SUM(Salary) AS TotalSalary
                                 FROM Employees GROUP BY Department";
                SQLiteDataAdapter adapter = new SQLiteDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dgvDepartments.DataSource = dt;
            }
        }

        private string GetValue(SQLiteConnection conn, string query, bool isMoney)
        {
            SQLiteCommand cmd = new SQLiteCommand(query, conn);
            object result = cmd.ExecuteScalar();

            if (result == DBNull.Value || result == null)
                return isMoney ? "0 €" : "0";

            if (isMoney)
                return Convert.ToDecimal(result).ToString("0.00") + " €";

            return result.ToString();
        }
    }
}