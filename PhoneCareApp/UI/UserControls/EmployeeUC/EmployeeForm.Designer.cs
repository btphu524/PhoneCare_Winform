namespace PhoneCareApp.UI.UserControls.EmployeeUC
{
    partial class EmployeeForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtName = new TextBox();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            txtPhone = new TextBox();
            txtRole = new TextBox();
            chkboxIsDeleted = new CheckBox();
            comboxWorkplace = new ComboBox();
            btnSaveEmp = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(42, 31);
            label1.Name = "label1";
            label1.Size = new Size(66, 23);
            label1.TabIndex = 0;
            label1.Text = "Họ tên:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(42, 78);
            label2.Name = "label2";
            label2.Size = new Size(86, 23);
            label2.TabIndex = 1;
            label2.Text = "Tài khoản:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(42, 125);
            label3.Name = "label3";
            label3.Size = new Size(86, 23);
            label3.TabIndex = 2;
            label3.Text = "Mật khẩu:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(42, 172);
            label4.Name = "label4";
            label4.Size = new Size(55, 23);
            label4.TabIndex = 3;
            label4.Text = "Email:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(42, 219);
            label5.Name = "label5";
            label5.Size = new Size(115, 23);
            label5.TabIndex = 4;
            label5.Text = "Số điện thoại:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(42, 266);
            label6.Name = "label6";
            label6.Size = new Size(76, 23);
            label6.TabIndex = 5;
            label6.Text = "Chức vụ:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F);
            label7.Location = new Point(42, 313);
            label7.Name = "label7";
            label7.Size = new Size(124, 23);
            label7.TabIndex = 6;
            label7.Text = "Cơ sở làm việc:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 10F);
            label8.Location = new Point(42, 360);
            label8.Name = "label8";
            label8.Size = new Size(129, 23);
            label8.TabIndex = 7;
            label8.Text = "Khóa tài khoản:";
            // 
            // txtName
            // 
            txtName.Location = new Point(220, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(405, 27);
            txtName.TabIndex = 8;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(220, 74);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(405, 27);
            txtUsername.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(220, 121);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(405, 27);
            txtPassword.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(220, 168);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(405, 27);
            txtEmail.TabIndex = 11;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(220, 215);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(405, 27);
            txtPhone.TabIndex = 12;
            // 
            // txtRole
            // 
            txtRole.Location = new Point(220, 262);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(405, 27);
            txtRole.TabIndex = 13;
            // 
            // chkboxIsDeleted
            // 
            chkboxIsDeleted.AutoSize = true;
            chkboxIsDeleted.Font = new Font("Segoe UI", 15F);
            chkboxIsDeleted.Location = new Point(220, 366);
            chkboxIsDeleted.Name = "chkboxIsDeleted";
            chkboxIsDeleted.Size = new Size(18, 17);
            chkboxIsDeleted.TabIndex = 14;
            chkboxIsDeleted.UseVisualStyleBackColor = true;
            // 
            // comboxWorkplace
            // 
            comboxWorkplace.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxWorkplace.FormattingEnabled = true;
            comboxWorkplace.Location = new Point(220, 308);
            comboxWorkplace.Name = "comboxWorkplace";
            comboxWorkplace.Size = new Size(405, 28);
            comboxWorkplace.TabIndex = 15;
            // 
            // btnSaveEmp
            // 
            btnSaveEmp.Location = new Point(218, 409);
            btnSaveEmp.Name = "btnSaveEmp";
            btnSaveEmp.Size = new Size(94, 29);
            btnSaveEmp.TabIndex = 16;
            btnSaveEmp.Text = "Thêm mới";
            btnSaveEmp.UseVisualStyleBackColor = true;
            btnSaveEmp.Click += btnSaveEmp_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(372, 409);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 18;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // EmployeeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 450);
            Controls.Add(btnBack);
            Controls.Add(btnSaveEmp);
            Controls.Add(comboxWorkplace);
            Controls.Add(chkboxIsDeleted);
            Controls.Add(txtRole);
            Controls.Add(txtPhone);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            Controls.Add(txtName);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "EmployeeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm nhân viên mới";
            Load += EmployeeForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtName;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private TextBox txtPhone;
        private TextBox txtRole;
        private CheckBox chkboxIsDeleted;
        private ComboBox comboxWorkplace;
        private Button btnSaveEmp;
        private Button btnBack;
    }
}