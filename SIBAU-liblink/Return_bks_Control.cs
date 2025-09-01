using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;
using System.Windows.Forms;
using AForge.Video;
using AForge.Video.DirectShow;
using ZXing.Windows.Compatibility;
using ZXing.QrCode;
using Accord.IO;
using ZXing;

namespace SIBAU_liblink
{
    public partial class Return_bks_Control : UserControl
    {
        FilterInfoCollection videoDevices;
        VideoCaptureDevice videoSource;
        string scannedUserID = "";
        string scannedBookID = "";

        public Return_bks_Control()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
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

        private void btn_rtb_Click(object sender, EventArgs e)
        {
            String dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
            SqlConnection con = new SqlConnection(dcon);

            string insertQuery = @"INSERT INTO ReturnedBooks(UserID,FullName, Department, Semester, BookID, BookName,Category, ReturnDate, DueDate, Fine)
                                  VALUES 
                                 (@UserID, @FullName, @Department, @Semester, @BookID, @BookName,@Category, @ReturnDate, @DueDate, @Fine);
                                  SELECT SCOPE_IDENTITY();";
            string updateBookQty = "UPDATE Books SET Quantity = Quantity + 1 WHERE BookID = @BookID AND BookName = @BookName";
            string deleteQuery = "DELETE FROM IssueBooks WHERE UserID = @UserID AND BookID = @BookID";

            DateTime returnDate = DTP1.Value;
            DateTime dueDate = DTP2.Value;

            int fine = 0;
            if (returnDate > dueDate)
            {
                int daysLate = (returnDate - dueDate).Days;
                fine = daysLate * 10; // Rs.10 per day
            }

            con.Open();

            // Insert return record with scope_identity
            SqlCommand insertcmd = new SqlCommand(insertQuery, con);
            insertcmd.Parameters.AddWithValue("@UserID", textBox2.Text);
            insertcmd.Parameters.AddWithValue("@FullName", textBox3.Text);
            insertcmd.Parameters.AddWithValue("@Department", textBox1.Text);
            insertcmd.Parameters.AddWithValue("@Semester", textBox4.Text);
            insertcmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            insertcmd.Parameters.AddWithValue("@BookName", textBox5.Text);
            insertcmd.Parameters.AddWithValue("@Category", comboBox1.SelectedItem.ToString());
            insertcmd.Parameters.AddWithValue("@ReturnDate", returnDate);
            insertcmd.Parameters.AddWithValue("@DueDate", dueDate);
            insertcmd.Parameters.AddWithValue("@Fine", fine);

            // Get auto-generated ReturnID
            int ReturnID = Convert.ToInt32(insertcmd.ExecuteScalar());

            // Update book quantity
            SqlCommand updatecmd = new SqlCommand(updateBookQty, con);
            updatecmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            updatecmd.Parameters.AddWithValue("@BookName", textBox5.Text);
            updatecmd.ExecuteNonQuery();

            // Remove from issued books
            SqlCommand deletecmd = new SqlCommand(deleteQuery, con);
            deletecmd.Parameters.AddWithValue("@UserID", textBox2.Text);
            deletecmd.Parameters.AddWithValue("@BookID", textBox6.Text);
            deletecmd.ExecuteNonQuery();

            MessageBox.Show($"Book returned successfully!\nFine: Rs. {fine}", "Success");
            ClearFields();
            con.Close();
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
            pictureBox2.Image = bitmap;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            // if (pictureBox1.Image != null)
            //  {
            // Bitmap bitmap = new Bitmap(pictureBox1.Image);

            // Barcode Reader object
            // var reader = new BarcodeReader();

            // Decode the image
            //  var result = reader.Decode(bitmap);

            // if (result != null)
            // {
            //  string scannedID = result.Text;

            // Pehle UserID scan hoga
            //  if (scannedUserID == "")
            //  {
            //  scannedUserID = scannedID;
            // textBox2.Text = scannedUserID;
            //  FetchUserData(scannedUserID);
            //  return;
            //  }

            // Phir BookID scan hoga
            // if (scannedBookID == "")
            // {
            //  scannedBookID = scannedID;
            //   textBox6.Text = scannedBookID;
            //   FetchBookData(scannedBookID);

            // Jab dono scan ho jaye to timer stop
            // timer1.Stop();
            //   }
            //  }
            //  }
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
