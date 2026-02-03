namespace PhoneCareApp.UI.UserControls.WorkplaceUC
{
    partial class WorkplaceForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(WorkplaceForm));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            txtCode = new TextBox();
            txtName = new TextBox();
            txtAddress = new TextBox();
            txtHomePhone = new TextBox();
            txtHotline = new TextBox();
            chkIsDeleted = new CheckBox();
            btnSave = new Button();
            btnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(60, 41);
            label1.Name = "label1";
            label1.Size = new Size(38, 23);
            label1.TabIndex = 0;
            label1.Text = "Mã:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.Location = new Point(60, 88);
            label2.Name = "label2";
            label2.Size = new Size(85, 23);
            label2.TabIndex = 1;
            label2.Text = "Tên cơ sở:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(60, 135);
            label3.Name = "label3";
            label3.Size = new Size(66, 23);
            label3.TabIndex = 2;
            label3.Text = "Địa chỉ:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(60, 182);
            label4.Name = "label4";
            label4.Size = new Size(115, 23);
            label4.TabIndex = 3;
            label4.Text = "Số điện thoại:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(60, 229);
            label5.Name = "label5";
            label5.Size = new Size(69, 23);
            label5.TabIndex = 4;
            label5.Text = "Hotline:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(60, 276);
            label6.Name = "label6";
            label6.Size = new Size(101, 23);
            label6.TabIndex = 5;
            label6.Text = "Đóng cơ sở:";
            // 
            // txtCode
            // 
            txtCode.Location = new Point(181, 37);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(405, 27);
            txtCode.TabIndex = 6;
            // 
            // txtName
            // 
            txtName.Location = new Point(181, 84);
            txtName.Name = "txtName";
            txtName.Size = new Size(405, 27);
            txtName.TabIndex = 7;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(181, 131);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(405, 27);
            txtAddress.TabIndex = 8;
            // 
            // txtHomePhone
            // 
            txtHomePhone.Location = new Point(181, 178);
            txtHomePhone.Name = "txtHomePhone";
            txtHomePhone.Size = new Size(405, 27);
            txtHomePhone.TabIndex = 9;
            // 
            // txtHotline
            // 
            txtHotline.Location = new Point(181, 225);
            txtHotline.Name = "txtHotline";
            txtHotline.Size = new Size(405, 27);
            txtHotline.TabIndex = 10;
            // 
            // chkIsDeleted
            // 
            chkIsDeleted.AutoSize = true;
            chkIsDeleted.Location = new Point(181, 282);
            chkIsDeleted.Name = "chkIsDeleted";
            chkIsDeleted.Size = new Size(18, 17);
            chkIsDeleted.TabIndex = 11;
            chkIsDeleted.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(218, 330);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 12;
            btnSave.Text = "Thêm mới";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(372, 330);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 13;
            btnBack.Text = "Quay lại";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // WorkplaceForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 381);
            Controls.Add(btnBack);
            Controls.Add(btnSave);
            Controls.Add(chkIsDeleted);
            Controls.Add(txtHotline);
            Controls.Add(txtHomePhone);
            Controls.Add(txtAddress);
            Controls.Add(txtName);
            Controls.Add(txtCode);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "WorkplaceForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Thêm cơ sở mới";
            Load += WorkplaceForm_Load;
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
        private TextBox txtCode;
        private TextBox txtName;
        private TextBox txtAddress;
        private TextBox txtHomePhone;
        private TextBox txtHotline;
        private CheckBox chkIsDeleted;
        private Button btnSave;
        private Button btnBack;
    }
}