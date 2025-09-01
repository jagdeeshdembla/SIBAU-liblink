using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SIBAU_liblink.Login_Form;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SIBAU_liblink
{


    public partial class Profile_stu_Control : UserControl
    {
        // Global variable at the top of your form class
        private byte[] selectedImageBytes = null;

        public Profile_stu_Control()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
            UserInfo();

            pictureBox4.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox4.Region = new Region(GetCirclePath(pictureBox4.ClientRectangle));
        }
        private GraphicsPath GetCirclePath(Rectangle rect)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(rect);
            return path;
        }

        public void UserInfo()
        {
            pictureBox4.Image = sessionData.profile;
            textBox8.PlaceholderText = sessionData.UserID;
            textBox8.Enabled = false;
            textBox9.PlaceholderText = sessionData.UserfName;
            textBox9.Enabled = false;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Paint(object sender, PaintEventArgs e)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pictureBox4.Width, pictureBox4.Height);
            pictureBox4.Region = new Region(path);
        }

        private void btn_uppt_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;

                // Show image preview in PictureBox
                pictureBox4.Image = Image.FromFile(imagePath);

                // Temporarily store image bytes in memory (do NOT save to DB yet)
                selectedImageBytes = File.ReadAllBytes(imagePath);
            }
        }

        private void btn_svcg_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox7.Text) ||
                string.IsNullOrWhiteSpace(textBox4.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                string.IsNullOrWhiteSpace(textBox6.Text))

            {
                MessageBox.Show("Please fill all the required fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop saving if data is missing
            }
            using (SqlConnection con = new SqlConnection("Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;"))
            {
                con.Open();

                // Include ProfilePicture update **only if user uploaded a new image**
                string query;
                SqlCommand cmd;

                if (selectedImageBytes != null)
                {
                    query = @"UPDATE UserInfo 
                      SET FullName = @FullName, Email = @Email, Department = @Department,Picture = @Picture 
                      WHERE UserID = @UserID";

                    cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@Picture", selectedImageBytes);
                }
                else
                {
                    query = @"UPDATE UserInfo 
                      SET FullName = @FullName, Email = @Email, Department = @Department
                      WHERE UserID = @UserID";

                    cmd = new SqlCommand(query, con);
                }

                // Add shared parameters
                cmd.Parameters.AddWithValue("@FullName", textBox4.Text);
                cmd.Parameters.AddWithValue("@Email", textBox3.Text);
                cmd.Parameters.AddWithValue("@Department", textBox6.Text);
                cmd.Parameters.AddWithValue("@UserID", textBox7.Text);

                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Profile updated successfully!");

                // Reset selected image after saving
                selectedImageBytes = null;

                textBox8.PlaceholderText = textBox7.Text;
                textBox8.Enabled = false;
                textBox9.PlaceholderText = textBox4.Text;
                textBox9.Enabled = false;
                clearfields();
            }

        }
        public void clearfields()
        {
            textBox7.Text = "";
            textBox4.Text = "";
            textBox3.Text = "";
            textBox6.Text = "";



        }
        public static string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder hash = new StringBuilder();

                foreach (byte b in bytes)
                {
                    hash.Append(b.ToString("x2")); // Convert to hexadecimal
                }

                return hash.ToString();
            }
        }
        private void btn_Udtpwd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox11.Text) ||
                string.IsNullOrWhiteSpace(textBox12.Text) ||
                string.IsNullOrWhiteSpace(textBox13.Text))

            {
                MessageBox.Show("Please fill all the required fields.", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Stop saving if data is missing
            }
            String password = textBox11.Text;
            String hashedPassword = HashPassword(password);
            String newpassword = textBox12.Text;
            String hashednewPassword = HashPassword(newpassword);

            String comfrim_password = textBox13.Text;
            String hashedcomfrim_Password = HashPassword(comfrim_password);
            if (hashednewPassword != hashedcomfrim_Password)
            {
                MessageBox.Show("New Password and Confirm Password do not match.");
                return;
            }

            using (SqlConnection con = new SqlConnection("Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;"))
            {
                con.Open();

                // 1. Verify current password
                string checkQuery = "SELECT COUNT(*) FROM UserInfo WHERE UserID = @UserID AND Password = @CurrentPassword";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@UserID", sessionData.UserID);
                checkCmd.Parameters.AddWithValue("@CurrentPassword",hashedPassword);
                int count = (int)checkCmd.ExecuteScalar();

                if (count == 1)
                {
                    // 2. Update password
                    string updateQuery = "UPDATE UserInfo SET Password = @NewPassword, ConfirmPassword = @ConfirmPassword WHERE UserID = @UserID";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@NewPassword",hashednewPassword);
                    updateCmd.Parameters.AddWithValue("@ConfirmPassword", hashedcomfrim_Password);
                    updateCmd.Parameters.AddWithValue("@UserID", sessionData.UserID);
                    updateCmd.ExecuteNonQuery();
                    con.Close();
                    MessageBox.Show("Password updated successfully!");
                    clearfield();
                }
                else
                {
                    MessageBox.Show("Incorrect current password!");

                }
            }
        }
        public void clearfield()
        {
            textBox11.Text = "";
            textBox12.Text = "";
            textBox13.Text = "";
        }

        private void EYE_Click(object sender, EventArgs e)
        {
            if (textBox11.PasswordChar == '*')
            {
                hidden.BringToFront();
                textBox11.PasswordChar = '\0';
            }
        }

        private void hidden_Click(object sender, EventArgs e)
        {
            if (textBox11.PasswordChar == '\0')
            {
                EYE.BringToFront();
                textBox11.PasswordChar = '*';
            }
        }

        private void EYE2_Click(object sender, EventArgs e)
        {
            if (textBox12.PasswordChar == '*')
            {
                hidden2.BringToFront();
                textBox12.PasswordChar = '\0';
            }
        }

        private void hidden2_Click(object sender, EventArgs e)
        {
            if (textBox12.PasswordChar == '\0')
            {
                EYE2.BringToFront();
                textBox12.PasswordChar = '*';
            }
        }

        private void EYE3_Click(object sender, EventArgs e)
        {
            if (textBox13.PasswordChar == '*')
            {
                hidden3.BringToFront();
                textBox13.PasswordChar = '\0';
            }
        }

        private void hidden3_Click(object sender, EventArgs e)
        {
            if (textBox13.PasswordChar == '\0')
            {
                EYE3.BringToFront();
                textBox13.PasswordChar = '*';
            }

        }
    }
}
