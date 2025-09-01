using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO.Packaging;
using Excel = Microsoft.Office.Interop.Excel;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace SIBAU_liblink
{
    public partial class Report_Control : UserControl
    {
        private PrintDocument printDocument1 = new PrintDocument();
        public Report_Control()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            DGV_rpt.Columns.Clear();
        }
        private void DisplayRetunedBooks()
        {
            string query = @"SELECT UserID,FullName,Department,Semester, BookID, BookName, ReturnDate,DueDate,Fine
                FROM ReturnedBooks 
                WHERE ReturnDate BETWEEN @FromDate AND @ToDate";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            cmd.Parameters.AddWithValue("@FromDate", DTP1.Value.Date);
            cmd.Parameters.AddWithValue("@ToDate", DTP2.Value.Date);
            SqlDataAdapter adpt = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adpt.Fill(dt);
            DGV_rpt.DataSource = dt;
            con.Close();


            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

        }
        private void DisplayIssueBooks()
        {
            string query = @"SELECT UserID,FullName,Department,Semester, BookID, BookName, IssueDate,DueDate
                FROM IssueBooks 
                WHERE IssueDate BETWEEN @FromDate AND @ToDate";

            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            cmd.Parameters.AddWithValue("@FromDate", DTP1.Value.Date);
            cmd.Parameters.AddWithValue("@ToDate", DTP2.Value.Date);
            SqlDataAdapter adpt = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adpt.Fill(dt);
            DGV_rpt.DataSource = dt;

            con.Close();


            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

        }
        public void DisplayTotalMembers()
        {
            string query = "SELECT UserID,FullName Email,Department, UserType, Gender FROM UserInfo WHERE UserType = 'Student' OR UserType = 'Faculty' OR UserType = 'Staff'";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DGV_rpt.DataSource = dt;
            con.Close();

            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }
        public void DisplayTotalFaculty()
        {
            string query = "SELECT UserID,FullName Email,Department, UserType, Gender FROM UserInfo WHERE UserType = 'Faculty'";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DGV_rpt.DataSource = dt;
            con.Close();

            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }
        public void DisplayTotalStudents()
        {
            string query = "SELECT UserID,FullName Email,Department, UserType, Gender FROM UserInfo WHERE UserType = 'Student'";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DGV_rpt.DataSource = dt;
            con.Close();

            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }
        public void DisplayTotalStaff()
        {
            string query = "SELECT UserID,FullName Email,Department, UserType, Gender FROM UserInfo WHERE UserType = 'Staff'";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            con.Open();
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            DGV_rpt.DataSource = dt;
            con.Close();

            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }
        public void DisplayTotalFines()
        {
            string query = @"SELECT UserID,FullName, BookID,BookName,ReturnDate,DueDate,Fine FROM ReturnedBooks WHERE Fine > 0";
            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter adpt = new SqlDataAdapter(cmd);
            con.Open();

            DataTable dt = new DataTable();
            adpt.Fill(dt);
            DGV_rpt.DataSource = dt;

            con.Close();

            DGV_rpt.ReadOnly = true;
            DGV_rpt.AllowUserToAddRows = false;
            DGV_rpt.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DGV_rpt.MultiSelect = false;
            DGV_rpt.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DGV_rpt.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DGV_rpt.ScrollBars = ScrollBars.Both;

            DGV_rpt.DefaultCellStyle.ForeColor = Color.Black;
            DGV_rpt.DefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            DGV_rpt.EnableHeadersVisualStyles = false;
            DGV_rpt.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            DGV_rpt.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            DGV_rpt.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        }


        private void SearchBook()
        {

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a status");
                return;
            }
            if (DTP1.Value > DTP2.Value)
            {
                MessageBox.Show("From Date cannot be later than To Date");
                return;
            }

            string selectedStatus = comboBox1.SelectedItem.ToString().Trim();
            if (selectedStatus == "Returned Books")
            {
                DisplayRetunedBooks();
            }
            else if (selectedStatus == "Issued Books")
            {
                DisplayIssueBooks();
            }
            else if (selectedStatus == "Total Members")
            {
                DisplayTotalMembers();
            }
            else if (selectedStatus == "Total Faculty")
            {
                DisplayTotalFaculty();
            }
            else if (selectedStatus == "Total Students")
            {
                DisplayTotalStudents();
            }
            else if (selectedStatus == "Total Staff")
            {
                DisplayTotalStaff();
            }
            else if (selectedStatus == "Total Fines")
            {
                DisplayTotalFines();
            }
        }
        private void comboBox1_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBook();
            }
        }

        private void DTP1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBook();
            }
        }

        private void DTP2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchBook();
            }
        }

        private void btn_epdf_Click(object sender, EventArgs e)
        {

        }

        private void btn_eel_Click(object sender, EventArgs e)
        {        }

        private void btn_prt_Click(object sender, EventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            printDialog.Document = printDocument1;
            printDocument1.PrintPage += new PrintPageEventHandler(PrintDocument1_PrintPage);
            if (printDialog.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }
        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Bitmap bm = new Bitmap(this.DGV_rpt.Width, this.DGV_rpt.Height);
            DGV_rpt.DrawToBitmap(bm, new Rectangle(0, 0, this.DGV_rpt.Width, this.DGV_rpt.Height));
            e.Graphics.DrawImage(bm, 0, 0);
        }

    }
}
