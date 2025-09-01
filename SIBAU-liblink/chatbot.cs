using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SIBAU_liblink
{
    public partial class chatbot : UserControl
    {
        String dcon = "Data Source=PC;Initial Catalog=Library_Management_System;Integrated Security=True;";
        public chatbot()
        {
            InitializeComponent();
            this.Dock = DockStyle.Fill;
        }

        private void BtnSend_Click(object sender, EventArgs e)
        {
            string userMessage = txtMessage.Text.Trim();
            if (userMessage != "")
            {
                rbtChat.AppendText("You: " + userMessage + "\n");
                string botReply = GetBotResponse(userMessage);
                rbtChat.AppendText("Bot: " + botReply + "\n\n");
                txtMessage.Clear();
            }
        }
        private string GetBotResponse(string message)
        {
            message = message.ToLower();
            if (message.Contains("timing"))
                return "Library timings are 9 AM to 5 PM, Monday to Friday.";
            else if (message.Contains("book") && message.Contains("availability"))
                return "Please provide the book name. I can check its availability.";
            else if (message.Contains("register"))
                return "Students can register at the Admin Desk or via our app.";
            else if (message.Contains("contact"))
                return "You can contact the library at: library@sibau.edu.pk";
            else
                return "I'm sorry, I didn't understand. Please ask about timings, books, or registration.";
        }
    }
}
