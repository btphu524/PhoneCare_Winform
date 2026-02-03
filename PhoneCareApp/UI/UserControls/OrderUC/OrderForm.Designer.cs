namespace PhoneCareApp.UI.UserControls.OrderUC
{
    partial class OrderForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OrderForm));
            groupBox1 = new GroupBox();
            txtCusAddress = new TextBox();
            txtCusPhone = new TextBox();
            txtCusName = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            groupBox2 = new GroupBox();
            comboxLevel = new ComboBox();
            label8 = new Label();
            chkVeSinh = new CheckBox();
            chkCaiDat = new CheckBox();
            chkSuaChua = new CheckBox();
            chkBaoHanh = new CheckBox();
            groupBox4 = new GroupBox();
            dgvService = new DataGridView();
            contextMenuStrip = new ContextMenuStrip(components);
            cmtAddDetail = new ToolStripMenuItem();
            cmtDeleteDetail = new ToolStripMenuItem();
            groupBox3 = new GroupBox();
            txtProPassword = new TextBox();
            txtProColor = new TextBox();
            txtProIMEI = new TextBox();
            txtProModel = new TextBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            groupBox5 = new GroupBox();
            label13 = new Label();
            btnSave = new Button();
            btnHoaDon = new Button();
            btnPhieuNhan = new Button();
            btnCancel = new Button();
            lblTotalAmount = new Label();
            label12 = new Label();
            comboxStatus = new ComboBox();
            label11 = new Label();
            comboxTechician = new ComboBox();
            label10 = new Label();
            txtNote = new RichTextBox();
            label9 = new Label();
            printDocumentInvoice = new System.Drawing.Printing.PrintDocument();
            printPreviewDialogInvoice = new PrintPreviewDialog();
            printDocumentReceipt = new System.Drawing.Printing.PrintDocument();
            printPreviewDialogReceipt = new PrintPreviewDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvService).BeginInit();
            contextMenuStrip.SuspendLayout();
            groupBox3.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCusAddress);
            groupBox1.Controls.Add(txtCusPhone);
            groupBox1.Controls.Add(txtCusName);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(25, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(583, 104);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin khách hàng";
            // 
            // txtCusAddress
            // 
            txtCusAddress.Location = new Point(71, 65);
            txtCusAddress.Name = "txtCusAddress";
            txtCusAddress.Size = new Size(504, 27);
            txtCusAddress.TabIndex = 5;
            // 
            // txtCusPhone
            // 
            txtCusPhone.Location = new Point(377, 25);
            txtCusPhone.Name = "txtCusPhone";
            txtCusPhone.Size = new Size(198, 27);
            txtCusPhone.TabIndex = 4;
            // 
            // txtCusName
            // 
            txtCusName.Location = new Point(71, 25);
            txtCusName.Name = "txtCusName";
            txtCusName.Size = new Size(255, 27);
            txtCusName.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 72);
            label3.Name = "label3";
            label3.Size = new Size(58, 20);
            label3.TabIndex = 2;
            label3.Text = "Địa chỉ:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(332, 32);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 1;
            label2.Text = "SĐT:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 32);
            label1.Name = "label1";
            label1.Size = new Size(59, 20);
            label1.TabIndex = 0;
            label1.Text = "Tên KH:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(comboxLevel);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(chkVeSinh);
            groupBox2.Controls.Add(chkCaiDat);
            groupBox2.Controls.Add(chkSuaChua);
            groupBox2.Controls.Add(chkBaoHanh);
            groupBox2.Location = new Point(25, 122);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(583, 86);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Loại dịch vụ";
            // 
            // comboxLevel
            // 
            comboxLevel.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxLevel.FormattingEnabled = true;
            comboxLevel.Location = new Point(377, 22);
            comboxLevel.Name = "comboxLevel";
            comboxLevel.Size = new Size(198, 28);
            comboxLevel.TabIndex = 6;
            comboxLevel.SelectedIndexChanged += comboxLevel_SelectedIndexChanged;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(332, 30);
            label8.Name = "label8";
            label8.Size = new Size(46, 20);
            label8.TabIndex = 5;
            label8.Text = "Level:";
            // 
            // chkVeSinh
            // 
            chkVeSinh.AutoSize = true;
            chkVeSinh.Location = new Point(201, 58);
            chkVeSinh.Name = "chkVeSinh";
            chkVeSinh.Size = new Size(78, 24);
            chkVeSinh.TabIndex = 4;
            chkVeSinh.Text = "Vệ sinh";
            chkVeSinh.UseVisualStyleBackColor = true;
            // 
            // chkCaiDat
            // 
            chkCaiDat.AutoSize = true;
            chkCaiDat.Location = new Point(201, 26);
            chkCaiDat.Name = "chkCaiDat";
            chkCaiDat.Size = new Size(78, 24);
            chkCaiDat.TabIndex = 3;
            chkCaiDat.Text = "Cài đặt";
            chkCaiDat.UseVisualStyleBackColor = true;
            // 
            // chkSuaChua
            // 
            chkSuaChua.AutoSize = true;
            chkSuaChua.Location = new Point(71, 58);
            chkSuaChua.Name = "chkSuaChua";
            chkSuaChua.Size = new Size(92, 24);
            chkSuaChua.TabIndex = 2;
            chkSuaChua.Text = "Sửa chữa";
            chkSuaChua.UseVisualStyleBackColor = true;
            // 
            // chkBaoHanh
            // 
            chkBaoHanh.AutoSize = true;
            chkBaoHanh.Location = new Point(71, 26);
            chkBaoHanh.Name = "chkBaoHanh";
            chkBaoHanh.Size = new Size(93, 24);
            chkBaoHanh.TabIndex = 1;
            chkBaoHanh.Text = "Bảo hành";
            chkBaoHanh.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgvService);
            groupBox4.Location = new Point(25, 360);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1035, 147);
            groupBox4.TabIndex = 0;
            groupBox4.TabStop = false;
            groupBox4.Text = "Dịch vụ";
            // 
            // dgvService
            // 
            dgvService.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvService.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvService.ContextMenuStrip = contextMenuStrip;
            dgvService.Dock = DockStyle.Fill;
            dgvService.Location = new Point(3, 23);
            dgvService.Name = "dgvService";
            dgvService.RowHeadersWidth = 51;
            dgvService.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvService.Size = new Size(1029, 121);
            dgvService.TabIndex = 0;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { cmtAddDetail, cmtDeleteDetail });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(197, 52);
            // 
            // cmtAddDetail
            // 
            cmtAddDetail.Name = "cmtAddDetail";
            cmtAddDetail.Size = new Size(196, 24);
            cmtAddDetail.Text = "Thêm dịch vụ mới";
            cmtAddDetail.Click += cmtAddDetail_Click;
            // 
            // cmtDeleteDetail
            // 
            cmtDeleteDetail.Name = "cmtDeleteDetail";
            cmtDeleteDetail.Size = new Size(196, 24);
            cmtDeleteDetail.Text = "Xóa dịch vụ";
            cmtDeleteDetail.Click += cmtDeleteDetail_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtProPassword);
            groupBox3.Controls.Add(txtProColor);
            groupBox3.Controls.Add(txtProIMEI);
            groupBox3.Controls.Add(txtProModel);
            groupBox3.Controls.Add(label7);
            groupBox3.Controls.Add(label6);
            groupBox3.Controls.Add(label5);
            groupBox3.Controls.Add(label4);
            groupBox3.Location = new Point(646, 12);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(414, 196);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Thông tin máy";
            // 
            // txtProPassword
            // 
            txtProPassword.Location = new Point(91, 121);
            txtProPassword.Name = "txtProPassword";
            txtProPassword.Size = new Size(305, 27);
            txtProPassword.TabIndex = 7;
            // 
            // txtProColor
            // 
            txtProColor.Location = new Point(91, 89);
            txtProColor.Name = "txtProColor";
            txtProColor.Size = new Size(305, 27);
            txtProColor.TabIndex = 6;
            // 
            // txtProIMEI
            // 
            txtProIMEI.Location = new Point(91, 57);
            txtProIMEI.Name = "txtProIMEI";
            txtProIMEI.Size = new Size(305, 27);
            txtProIMEI.TabIndex = 5;
            // 
            // txtProModel
            // 
            txtProModel.Location = new Point(91, 25);
            txtProModel.Name = "txtProModel";
            txtProModel.Size = new Size(305, 27);
            txtProModel.TabIndex = 4;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(13, 128);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 3;
            label7.Text = "Password:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(13, 96);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 2;
            label6.Text = "Màu:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 64);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 1;
            label5.Text = "IMEI:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 32);
            label4.Name = "label4";
            label4.Size = new Size(72, 20);
            label4.TabIndex = 0;
            label4.Text = "Loại máy:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label13);
            groupBox5.Controls.Add(btnSave);
            groupBox5.Controls.Add(btnHoaDon);
            groupBox5.Controls.Add(btnPhieuNhan);
            groupBox5.Controls.Add(btnCancel);
            groupBox5.Controls.Add(lblTotalAmount);
            groupBox5.Controls.Add(label12);
            groupBox5.Controls.Add(comboxStatus);
            groupBox5.Controls.Add(label11);
            groupBox5.Controls.Add(comboxTechician);
            groupBox5.Controls.Add(label10);
            groupBox5.Location = new Point(25, 510);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(1035, 125);
            groupBox5.TabIndex = 3;
            groupBox5.TabStop = false;
            groupBox5.Text = "Thao tác";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label13.ForeColor = Color.Red;
            label13.Location = new Point(303, 77);
            label13.Name = "label13";
            label13.Size = new Size(51, 25);
            label13.TabIndex = 11;
            label13.Text = "VNĐ";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(477, 61);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(122, 52);
            btnSave.TabIndex = 9;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnHoaDon
            // 
            btnHoaDon.Location = new Point(615, 61);
            btnHoaDon.Name = "btnHoaDon";
            btnHoaDon.Size = new Size(122, 52);
            btnHoaDon.TabIndex = 8;
            btnHoaDon.Text = "In hóa đơn";
            btnHoaDon.UseVisualStyleBackColor = true;
            btnHoaDon.Click += btnHoaDon_Click;
            // 
            // btnPhieuNhan
            // 
            btnPhieuNhan.Location = new Point(753, 61);
            btnPhieuNhan.Name = "btnPhieuNhan";
            btnPhieuNhan.Size = new Size(122, 52);
            btnPhieuNhan.TabIndex = 7;
            btnPhieuNhan.Text = "In phiếu nhận";
            btnPhieuNhan.UseVisualStyleBackColor = true;
            btnPhieuNhan.Click += btnPhieuNhan_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(891, 61);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(122, 52);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Đóng";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTotalAmount.ForeColor = Color.Red;
            lblTotalAmount.Location = new Point(181, 77);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(50, 25);
            lblTotalAmount.TabIndex = 5;
            lblTotalAmount.Text = "0.00";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 11F);
            label12.Location = new Point(71, 77);
            label12.Name = "label12";
            label12.Size = new Size(96, 25);
            label12.TabIndex = 4;
            label12.Text = "Tổng tiền:";
            // 
            // comboxStatus
            // 
            comboxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxStatus.FormattingEnabled = true;
            comboxStatus.Location = new Point(700, 20);
            comboxStatus.Name = "comboxStatus";
            comboxStatus.Size = new Size(313, 28);
            comboxStatus.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(615, 28);
            label11.Name = "label11";
            label11.Size = new Size(79, 20);
            label11.TabIndex = 2;
            label11.Text = "Tình trạng:";
            // 
            // comboxTechician
            // 
            comboxTechician.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxTechician.FormattingEnabled = true;
            comboxTechician.Location = new Point(181, 20);
            comboxTechician.Name = "comboxTechician";
            comboxTechician.Size = new Size(418, 28);
            comboxTechician.TabIndex = 1;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(6, 28);
            label10.Name = "label10";
            label10.Size = new Size(169, 20);
            label10.TabIndex = 0;
            label10.Text = "Chọn nhân viên kỹ thuật:";
            // 
            // txtNote
            // 
            txtNote.Location = new Point(25, 234);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(1035, 120);
            txtNote.TabIndex = 4;
            txtNote.Text = "";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(25, 211);
            label9.Name = "label9";
            label9.Size = new Size(111, 20);
            label9.TabIndex = 5;
            label9.Text = "Tình trạng máy:";
            // 
            // printDocumentInvoice
            // 
            printDocumentInvoice.PrintPage += printDocumentInvoice_PrintPage;
            // 
            // printPreviewDialogInvoice
            // 
            printPreviewDialogInvoice.AutoScrollMargin = new Size(0, 0);
            printPreviewDialogInvoice.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialogInvoice.ClientSize = new Size(400, 300);
            printPreviewDialogInvoice.Document = printDocumentInvoice;
            printPreviewDialogInvoice.Enabled = true;
            printPreviewDialogInvoice.Icon = (Icon)resources.GetObject("printPreviewDialogInvoice.Icon");
            printPreviewDialogInvoice.Name = "printPreviewDialogInvoice";
            printPreviewDialogInvoice.UseAntiAlias = true;
            printPreviewDialogInvoice.Visible = false;
            // 
            // printDocumentReceipt
            // 
            printDocumentReceipt.PrintPage += printDocumentReceipt_PrintPage;
            // 
            // printPreviewDialogReceipt
            // 
            printPreviewDialogReceipt.AutoScrollMargin = new Size(0, 0);
            printPreviewDialogReceipt.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialogReceipt.ClientSize = new Size(400, 300);
            printPreviewDialogReceipt.Document = printDocumentReceipt;
            printPreviewDialogReceipt.Enabled = true;
            printPreviewDialogReceipt.Icon = (Icon)resources.GetObject("printPreviewDialogReceipt.Icon");
            printPreviewDialogReceipt.Name = "printPreviewDialogReceipt";
            printPreviewDialogReceipt.UseAntiAlias = true;
            printPreviewDialogReceipt.Visible = false;
            // 
            // OrderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 651);
            Controls.Add(label9);
            Controls.Add(txtNote);
            Controls.Add(groupBox4);
            Controls.Add(groupBox5);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "OrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tạo mới đơn hàng";
            Load += OrderForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvService).EndInit();
            contextMenuStrip.ResumeLayout(false);
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private GroupBox groupBox4;
        private GroupBox groupBox3;
        private TextBox txtCusAddress;
        private TextBox txtCusPhone;
        private TextBox txtCusName;
        private Label label3;
        private Label label2;
        private Label label1;
        private GroupBox groupBox5;
        private TextBox txtProPassword;
        private TextBox txtProColor;
        private TextBox txtProIMEI;
        private TextBox txtProModel;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private ComboBox comboxLevel;
        private Label label8;
        private CheckBox chkVeSinh;
        private CheckBox chkCaiDat;
        private CheckBox chkSuaChua;
        private CheckBox chkBaoHanh;
        private DataGridView dgvService;
        private RichTextBox txtNote;
        private Label label9;
        private Button btnSave;
        private Button btnHoaDon;
        private Button btnPhieuNhan;
        private Button btnCancel;
        private Label lblTotalAmount;
        private Label label12;
        private ComboBox comboxStatus;
        private Label label11;
        private ComboBox comboxTechician;
        private Label label10;
        private Label label13;
        private System.Drawing.Printing.PrintDocument printDocumentInvoice;
        private PrintPreviewDialog printPreviewDialogInvoice;
        private System.Drawing.Printing.PrintDocument printDocumentReceipt;
        private PrintPreviewDialog printPreviewDialogReceipt;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem cmtAddDetail;
        private ToolStripMenuItem cmtDeleteDetail;
    }
}