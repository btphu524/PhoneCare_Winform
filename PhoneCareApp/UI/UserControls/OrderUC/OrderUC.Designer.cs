namespace PhoneCareApp.UI.UserControls.OrderUC
{
    partial class OrderUC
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
            components = new System.ComponentModel.Container();
            panel1 = new Panel();
            btnExcel = new Button();
            lblCurPage = new Label();
            btnLastPage = new Button();
            btnNextPage = new Button();
            btnPreviousPage = new Button();
            btnFirstPage = new Button();
            comboxPag = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            dtSecondDate = new DateTimePicker();
            dtFirstDate = new DateTimePicker();
            comboxWorkplace = new ComboBox();
            comboxStatus = new ComboBox();
            comboxStandard = new ComboBox();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            dgvOrder = new DataGridView();
            contextMenuStrip = new ContextMenuStrip(components);
            cmtAdd = new ToolStripMenuItem();
            cmtEdit = new ToolStripMenuItem();
            backgroundWorker = new System.ComponentModel.BackgroundWorker();
            statusStrip = new StatusStrip();
            toolStripStatusLabel = new ToolStripStatusLabel();
            toolStripProgressBar = new ToolStripProgressBar();
            panel1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            contextMenuStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExcel);
            panel1.Controls.Add(lblCurPage);
            panel1.Controls.Add(btnLastPage);
            panel1.Controls.Add(btnNextPage);
            panel1.Controls.Add(btnPreviousPage);
            panel1.Controls.Add(btnFirstPage);
            panel1.Controls.Add(comboxPag);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1282, 40);
            panel1.TabIndex = 0;
            // 
            // btnExcel
            // 
            btnExcel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnExcel.Location = new Point(1182, 5);
            btnExcel.Name = "btnExcel";
            btnExcel.Size = new Size(94, 29);
            btnExcel.TabIndex = 9;
            btnExcel.Text = "Xuất Excel";
            btnExcel.UseVisualStyleBackColor = true;
            btnExcel.Click += btnExcel_Click;
            // 
            // lblCurPage
            // 
            lblCurPage.AutoSize = true;
            lblCurPage.BackColor = SystemColors.ButtonHighlight;
            lblCurPage.Font = new Font("Segoe UI", 10F);
            lblCurPage.Location = new Point(481, 8);
            lblCurPage.Name = "lblCurPage";
            lblCurPage.Size = new Size(54, 23);
            lblCurPage.TabIndex = 7;
            lblCurPage.Text = "1 / 50";
            // 
            // btnLastPage
            // 
            btnLastPage.Enabled = false;
            btnLastPage.Location = new Point(641, 5);
            btnLastPage.Name = "btnLastPage";
            btnLastPage.Size = new Size(94, 29);
            btnLastPage.TabIndex = 5;
            btnLastPage.Text = "Trang cuối";
            btnLastPage.UseVisualStyleBackColor = true;
            btnLastPage.Click += btnLastPage_Click;
            // 
            // btnNextPage
            // 
            btnNextPage.Enabled = false;
            btnNextPage.Location = new Point(541, 5);
            btnNextPage.Name = "btnNextPage";
            btnNextPage.Size = new Size(94, 29);
            btnNextPage.TabIndex = 4;
            btnNextPage.Text = "Tiếp theo";
            btnNextPage.UseVisualStyleBackColor = true;
            btnNextPage.Click += btnNextPage_Click;
            // 
            // btnPreviousPage
            // 
            btnPreviousPage.Enabled = false;
            btnPreviousPage.Location = new Point(381, 5);
            btnPreviousPage.Name = "btnPreviousPage";
            btnPreviousPage.Size = new Size(94, 29);
            btnPreviousPage.TabIndex = 3;
            btnPreviousPage.Text = "Trở lại";
            btnPreviousPage.UseVisualStyleBackColor = true;
            btnPreviousPage.Click += btnPreviousPage_Click;
            // 
            // btnFirstPage
            // 
            btnFirstPage.Enabled = false;
            btnFirstPage.Location = new Point(281, 5);
            btnFirstPage.Name = "btnFirstPage";
            btnFirstPage.Size = new Size(94, 29);
            btnFirstPage.TabIndex = 2;
            btnFirstPage.Text = "Trang đầu";
            btnFirstPage.UseVisualStyleBackColor = true;
            btnFirstPage.Click += btnFirstPage_Click;
            // 
            // comboxPag
            // 
            comboxPag.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxPag.FormattingEnabled = true;
            comboxPag.Location = new Point(191, 6);
            comboxPag.Name = "comboxPag";
            comboxPag.Size = new Size(84, 28);
            comboxPag.TabIndex = 1;
            comboxPag.SelectedIndexChanged += comboxPag_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(3, 10);
            label1.Name = "label1";
            label1.Size = new Size(182, 20);
            label1.TabIndex = 0;
            label1.Text = "Số bản ghi hiển thị / trang";
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(btnSearch);
            groupBox1.Controls.Add(txtSearch);
            groupBox1.Controls.Add(dtSecondDate);
            groupBox1.Controls.Add(dtFirstDate);
            groupBox1.Controls.Add(comboxWorkplace);
            groupBox1.Controls.Add(comboxStatus);
            groupBox1.Controls.Add(comboxStandard);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(0, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1282, 105);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tìm kiếm";
            // 
            // btnSearch
            // 
            btnSearch.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSearch.Font = new Font("Segoe UI", 10F);
            btnSearch.Location = new Point(1123, 29);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(153, 65);
            btnSearch.TabIndex = 11;
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(245, 29);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(872, 27);
            txtSearch.TabIndex = 2;
            // 
            // dtSecondDate
            // 
            dtSecondDate.Location = new Point(655, 67);
            dtSecondDate.Name = "dtSecondDate";
            dtSecondDate.Size = new Size(250, 27);
            dtSecondDate.TabIndex = 8;
            // 
            // dtFirstDate
            // 
            dtFirstDate.Location = new Point(318, 67);
            dtFirstDate.Name = "dtFirstDate";
            dtFirstDate.Size = new Size(250, 27);
            dtFirstDate.TabIndex = 6;
            // 
            // comboxWorkplace
            // 
            comboxWorkplace.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboxWorkplace.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxWorkplace.FormattingEnabled = true;
            comboxWorkplace.Location = new Point(966, 66);
            comboxWorkplace.Name = "comboxWorkplace";
            comboxWorkplace.Size = new Size(151, 28);
            comboxWorkplace.TabIndex = 10;
            // 
            // comboxStatus
            // 
            comboxStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxStatus.FormattingEnabled = true;
            comboxStatus.Location = new Point(88, 66);
            comboxStatus.Name = "comboxStatus";
            comboxStatus.Size = new Size(151, 28);
            comboxStatus.TabIndex = 4;
            // 
            // comboxStandard
            // 
            comboxStandard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            comboxStandard.DropDownStyle = ComboBoxStyle.DropDownList;
            comboxStandard.FormattingEnabled = true;
            comboxStandard.Location = new Point(88, 28);
            comboxStandard.Name = "comboxStandard";
            comboxStandard.Size = new Size(151, 28);
            comboxStandard.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(911, 74);
            label7.Name = "label7";
            label7.Size = new Size(49, 20);
            label7.TabIndex = 9;
            label7.Text = "Cơ sở:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(574, 74);
            label6.Name = "label6";
            label6.Size = new Size(75, 20);
            label6.TabIndex = 7;
            label6.Text = "Đến ngày:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(247, 74);
            label5.Name = "label5";
            label5.Size = new Size(65, 20);
            label5.TabIndex = 5;
            label5.Text = "Từ ngày:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 74);
            label4.Name = "label4";
            label4.Size = new Size(78, 20);
            label4.TabIndex = 3;
            label4.Text = "Trạng thái:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 36);
            label3.Name = "label3";
            label3.Size = new Size(63, 20);
            label3.TabIndex = 0;
            label3.Text = "Tiêu chí:";
            // 
            // dgvOrder
            // 
            dgvOrder.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.ContextMenuStrip = contextMenuStrip;
            dgvOrder.Location = new Point(0, 145);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.ReadOnly = true;
            dgvOrder.RowHeadersWidth = 51;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(1282, 551);
            dgvOrder.TabIndex = 2;
            dgvOrder.SelectionChanged += dgvOrder_SelectionChanged;
            dgvOrder.DoubleClick += dgvOrder_DoubleClick;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { cmtAdd, cmtEdit });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(146, 52);
            // 
            // cmtAdd
            // 
            cmtAdd.Name = "cmtAdd";
            cmtAdd.Size = new Size(145, 24);
            cmtAdd.Text = "Thêm mới";
            cmtAdd.Click += cmtAdd_Click;
            // 
            // cmtEdit
            // 
            cmtEdit.Name = "cmtEdit";
            cmtEdit.Size = new Size(145, 24);
            cmtEdit.Text = "Chỉnh sửa";
            cmtEdit.Click += cmtEdit_Click;
            // 
            // backgroundWorker
            // 
            backgroundWorker.WorkerReportsProgress = true;
            backgroundWorker.DoWork += backgroundWorker_DoWork;
            backgroundWorker.ProgressChanged += backgroundWorker_ProgressChanged;
            backgroundWorker.RunWorkerCompleted += backgroundWorker_RunWorkerCompleted;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel, toolStripProgressBar });
            statusStrip.Location = new Point(0, 699);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1282, 26);
            statusStrip.TabIndex = 3;
            statusStrip.Text = "statusStrip1";
            // 
            // toolStripStatusLabel
            // 
            toolStripStatusLabel.Name = "toolStripStatusLabel";
            toolStripStatusLabel.Size = new Size(143, 20);
            toolStripStatusLabel.Text = "toolStripStatusLabel";
            // 
            // toolStripProgressBar
            // 
            toolStripProgressBar.Name = "toolStripProgressBar";
            toolStripProgressBar.Size = new Size(200, 18);
            // 
            // OrderUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(statusStrip);
            Controls.Add(dgvOrder);
            Controls.Add(groupBox1);
            Controls.Add(panel1);
            Name = "OrderUC";
            Size = new Size(1282, 725);
            Load += OrderUC_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            contextMenuStrip.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private GroupBox groupBox1;
        private DataGridView dgvOrder;
        private Label lblCurPage;
        private Button btnLastPage;
        private Button btnNextPage;
        private Button btnPreviousPage;
        private Button btnFirstPage;
        private ComboBox comboxPag;
        private Label label1;
        private Button btnSearch;
        private TextBox txtSearch;
        private DateTimePicker dtSecondDate;
        private DateTimePicker dtFirstDate;
        private ComboBox comboxWorkplace;
        private ComboBox comboxStatus;
        private ComboBox comboxStandard;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Button btnExcel;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem cmtAdd;
        private ToolStripMenuItem cmtEdit;
        private System.ComponentModel.BackgroundWorker backgroundWorker;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel toolStripStatusLabel;
        private ToolStripProgressBar toolStripProgressBar;
    }
}
