namespace PhoneCareApp.UI
{
    partial class HelpForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HelpForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblDevName = new Label();
            lblDevEmail = new Label();
            lblDevPhone = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 18);
            label1.Name = "label1";
            label1.Size = new Size(555, 38);
            label1.TabIndex = 0;
            label1.Text = "Phần mềm cửa hàng sửa chữa điện thoại";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(44, 78);
            label2.Name = "label2";
            label2.Size = new Size(151, 23);
            label2.TabIndex = 1;
            label2.Text = "Hỗ trợ phần mềm:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(44, 114);
            label3.Name = "label3";
            label3.Size = new Size(55, 23);
            label3.TabIndex = 2;
            label3.Text = "Email:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(44, 150);
            label4.Name = "label4";
            label4.Size = new Size(69, 23);
            label4.TabIndex = 3;
            label4.Text = "Hotline:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(44, 186);
            label5.Name = "label5";
            label5.Size = new Size(118, 23);
            label5.TabIndex = 4;
            label5.Text = "Phiên bản: 1.0";
            // 
            // lblDevName
            // 
            lblDevName.AutoSize = true;
            lblDevName.Font = new Font("Segoe UI", 10F);
            lblDevName.Location = new Point(203, 78);
            lblDevName.Name = "lblDevName";
            lblDevName.Size = new Size(85, 23);
            lblDevName.TabIndex = 5;
            lblDevName.Text = "DevName";
            // 
            // lblDevEmail
            // 
            lblDevEmail.AutoSize = true;
            lblDevEmail.Font = new Font("Segoe UI", 10F);
            lblDevEmail.Location = new Point(107, 114);
            lblDevEmail.Name = "lblDevEmail";
            lblDevEmail.Size = new Size(80, 23);
            lblDevEmail.TabIndex = 6;
            lblDevEmail.Text = "DevEmail";
            // 
            // lblDevPhone
            // 
            lblDevPhone.AutoSize = true;
            lblDevPhone.Font = new Font("Segoe UI", 10F);
            lblDevPhone.Location = new Point(121, 150);
            lblDevPhone.Name = "lblDevPhone";
            lblDevPhone.Size = new Size(88, 23);
            lblDevPhone.TabIndex = 7;
            lblDevPhone.Text = "DevPhone";
            // 
            // HelpForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(643, 235);
            Controls.Add(lblDevPhone);
            Controls.Add(lblDevEmail);
            Controls.Add(lblDevName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "HelpForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thông tin hỗ trợ";
            Load += HelpForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblDevName;
        private Label lblDevEmail;
        private Label lblDevPhone;
    }
}