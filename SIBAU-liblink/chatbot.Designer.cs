namespace SIBAU_liblink
{
    partial class chatbot
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            BtnSend = new Button();
            txtMessage = new TextBox();
            rbtChat = new RichTextBox();
            panel2 = new Panel();
            label10 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(BtnSend);
            panel1.Controls.Add(txtMessage);
            panel1.Controls.Add(rbtChat);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(265, 59);
            panel1.Name = "panel1";
            panel1.Size = new Size(400, 400);
            panel1.TabIndex = 0;
            // 
            // BtnSend
            // 
            BtnSend.BackColor = Color.Blue;
            BtnSend.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BtnSend.ForeColor = Color.White;
            BtnSend.Location = new Point(319, 356);
            BtnSend.Name = "BtnSend";
            BtnSend.Size = new Size(75, 33);
            BtnSend.TabIndex = 2;
            BtnSend.Text = "Send";
            BtnSend.UseVisualStyleBackColor = false;
            BtnSend.Click += BtnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(6, 360);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(311, 23);
            txtMessage.TabIndex = 2;
            // 
            // rbtChat
            // 
            rbtChat.Location = new Point(4, 46);
            rbtChat.Name = "rbtChat";
            rbtChat.Size = new Size(391, 300);
            rbtChat.TabIndex = 1;
            rbtChat.Text = "";
            // 
            // panel2
            // 
            panel2.Controls.Add(label10);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(400, 44);
            panel2.TabIndex = 0;
            // 
            // label10
            // 
            label10.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label10.AutoSize = true;
            label10.BackColor = Color.Transparent;
            label10.Font = new Font("Arial Rounded MT Bold", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Black;
            label10.Location = new Point(153, 8);
            label10.Name = "label10";
            label10.Size = new Size(103, 28);
            label10.TabIndex = 96;
            label10.Text = "Chatbot";
            // 
            // chatbot
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BorderStyle = BorderStyle.Fixed3D;
            Controls.Add(panel1);
            Name = "chatbot";
            Size = new Size(880, 512);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Button BtnSend;
        private Label label10;
        private TextBox txtMessage;
        private RichTextBox rbtChat;
    }
}
