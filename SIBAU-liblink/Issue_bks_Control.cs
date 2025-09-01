using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing.Windows.Compatibility;
using ZXing.QrCode;
using Accord.IO;
using ZXing;




namespace SIBAU_liblink
{
    public partial class Issue_bks_Control : UserControl
    {
        FilterInfoCollection videoDevices;
        VideoCaptureDevice videoSource;
        string scannedUserID = "";
        string scannedBookID = "";

        public Issue_bks_Control()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void Issue_bks_Control_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void ClearFields()
        {
            textBox2.Clear();
            textBox3.Clear();
            textBox1.Clear();
            textBox4.Clear();
            textBox6.Clear();
            textBox5.Clear();
            comboBox1.SelectedIndex = -1;
            DTP1.Value = DateTime.Today;
            DTP2.Value = DateTime.Today;
        }

        private void btn_isb_Click(object sender, EventArgs e)
        {
            string checkUser = "SELECT Status FROM UserInfo WHERE UserID = @UserID";
            string insertQuery = @"
    INSERT INTO IssueBooks (UserID, FullName, Department, Semester, BookID, BookName, Category, IssueDate, DueDate)
    VALUES 
    (@UserID, @FullName, @Department, @Semester, @BookID, @BookName, @Category, @IssueDate, @DueDate);
    SELECT SCOPE_IDENTITY();";

            string checkBookQuery = "SELECT COUNT(*) FROM Books WHERE BookID = @BookID AND BookName = @BookName AND Quantity > 0";
            string updateBookQty = "UPDATE Books SET Quantity = Quantity - 1 WHERE BookID = @BookID AND BookName = @BookName";

            string dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);

            // 1. Check if user is active
            SqlCommand check = new SqlCommand(checkUser, con);
            check.Parameters.AddWithValue("@UserID", textBox2.Text);
            con.Open();
            object statusObj = check.ExecuteScalar();
            if (statusObj == null)
            {
                MessageBox.Show("User Account is not registered.");
                ClearFields();
                return;
            }
            string status = statusObj.ToString();
            if (status != "Active")
            {
                MessageBox.Show("User account is inactive. Cannot issue book.");
                ClearFields();
                return;
            }

            // 2. Check if book is available
            SqlCommand checkCmd = new SqlCommand(checkBookQuery, con);
            checkCmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            checkCmd.Parameters.AddWithValue("@BookName", textBox5.Text);

            int bookCount = (int)checkCmd.ExecuteScalar();
            if (bookCount == 0)
            {
                MessageBox.Show("This book is not available in the library or out of stock.");
                ClearFields();
                con.Close();
                return;
            }

            // 3. Insert issue record and get new IssueID
            SqlCommand insertCmd = new SqlCommand(insertQuery, con);
            insertCmd.Parameters.AddWithValue("@UserID", textBox2.Text);
            insertCmd.Parameters.AddWithValue("@FullName", textBox3.Text);
            insertCmd.Parameters.AddWithValue("@Department", textBox1.Text);
            insertCmd.Parameters.AddWithValue("@Semester", textBox4.Text);
            insertCmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            insertCmd.Parameters.AddWithValue("@BookName", textBox5.Text);
            insertCmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
            insertCmd.Parameters.AddWithValue("@IssueDate", DTP1.Value.Date);
            insertCmd.Parameters.AddWithValue("@DueDate", DTP2.Value.Date);

            // Get auto-generated IssueID
            object result = insertCmd.ExecuteScalar();
            int newIssueID = Convert.ToInt32(result);

            // 4. Update book quantity
            SqlCommand updateCmd = new SqlCommand(updateBookQty, con);
            updateCmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            updateCmd.Parameters.AddWithValue("@BookName", textBox5.Text);
            updateCmd.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Book issued successfully!");
            ClearFields();


        }

        private void btn_clr_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btn_srt_Click(object sender, EventArgs e)
        {
            videoDevices = new FilterInfoCollection(FilterCategory.VideoInputDevice);
            if (videoDevices.Count > 0)
            {
                videoSource = new VideoCaptureDevice(videoDevices[0].MonikerString);
                videoSource.NewFrame += VideoSource_NewFrame;
                videoSource.Start();


                //timer1.Interval = 300; // 100ms
                //timer1.Tick += Timer_Tick;
                //timer1.Start();
            }
            else
            {
                MessageBox.Show("No camera detected!");
            }
        }
        private void VideoSource_NewFrame(object sender, NewFrameEventArgs eventArgs)
        {
            Bitmap bitmap = (Bitmap)eventArgs.Frame.Clone();
            pictureBox1.Image = bitmap;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                Bitmap bitmap = new Bitmap(pictureBox1.Image);

                // Barcode Reader object
                var reader = new BarcodeReader();

                // Decode the image
              //  var result = reader.Decode(bitmap);

               // if (result != null)
                {
                  //  string scannedID = result.Text;

                    // Pehle UserID scan hoga
                    if (scannedUserID == "")
                    {
                      //  scannedUserID = scannedID;
                        textBox2.Text = scannedUserID;
                        FetchUserData(scannedUserID);
                        return;
                    }

                    // Phir BookID scan hoga
                    if (scannedBookID == "")
                    {
                      //  scannedBookID = scannedID;
                        textBox6.Text = scannedBookID;
                        FetchBookData(scannedBookID);

                        // Jab dono scan ho jaye to timer stop
                       // timer1.Stop();
                    }
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (videoSource != null && videoSource.IsRunning)
            {
                videoSource.SignalToStop();
                videoSource = null;
            }
        }
        private void FetchUserData(string userID)
        {
            string conString = "Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT FullName, Department FROM UserInfo WHERE UserID = @uid", con);
                cmd.Parameters.AddWithValue("@uid", userID);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    textBox3.Text = reader["FullName"].ToString();
                    textBox1.Text = reader["Department"].ToString();
                }
            }
        }
        private void FetchBookData(string bookID)
        {
            string conString = "Data Source=.;Initial Catalog=LibraryDB;Integrated Security=True";
            using (SqlConnection con = new SqlConnection(conString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT BookName FROM Books WHERE BookID=@bid", con);
                cmd.Parameters.AddWithValue("@bid", bookID);
                var bookName = cmd.ExecuteScalar();
                if (bookName != null)
                    textBox5.Text = bookName.ToString();
            }
        }
    }
}
