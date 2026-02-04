namespace PhoneCareApp.UI.UserControls.EmployeeUC
{
    partial class EmployeeUC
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
            dgvNV = new DataGridView();
            contextMenuStrip = new ContextMenuStrip(components);
            cmtAdd = new ToolStripMenuItem();
            cmtEdit = new ToolStripMenuItem();
            cmtDelete = new ToolStripMenuItem();
            panel1 = new Panel();
            lblMessage = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvNV).BeginInit();
            contextMenuStrip.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvNV
            // 
            dgvNV.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNV.ContextMenuStrip = contextMenuStrip;
            dgvNV.Location = new Point(0, 90);
            dgvNV.MultiSelect = false;
            dgvNV.Name = "dgvNV";
            dgvNV.ReadOnly = true;
            dgvNV.RowHeadersWidth = 51;
            dgvNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNV.Size = new Size(1282, 635);
            dgvNV.TabIndex = 0;
            dgvNV.SelectionChanged += dgvNV_SelectionChanged;
            dgvNV.DoubleClick += dgvNV_DoubleClick;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { cmtAdd, cmtEdit, cmtDelete });
            contextMenuStrip.Name = "contextMenuStrip";
            contextMenuStrip.Size = new Size(146, 76);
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
            // cmtDelete
            // 
            cmtDelete.Name = "cmtDelete";
            cmtDelete.Size = new Size(145, 24);
            cmtDelete.Text = "Xóa";
            cmtDelete.Click += cmtDelete_Click;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(lblMessage);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1282, 84);
            panel1.TabIndex = 1;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.Font = new Font("Segoe UI", 8F);
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(121, 57);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(177, 19);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Không tìm thấy nhân viên...";
            lblMessage.Visible = false;
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Location = new Point(121, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1129, 27);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(32, 31);
            label1.Name = "label1";
            label1.Size = new Size(83, 23);
            label1.TabIndex = 3;
            label1.Text = "Tìm kiếm:";
            // 
            // timer
            // 
            timer.Interval = 500;
            timer.Tick += timer_Tick;
            // 
            // EmployeeUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(dgvNV);
            Name = "EmployeeUC";
            Size = new Size(1282, 725);
            Load += EmployeeUC_Load;
            ((System.ComponentModel.ISupportInitialize)dgvNV).EndInit();
            contextMenuStrip.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvNV;
        private Panel panel1;
        private Label lblMessage;
        private TextBox txtSearch;
        private Label label1;
        private System.Windows.Forms.Timer timer;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem cmtAdd;
        private ToolStripMenuItem cmtEdit;
        private ToolStripMenuItem cmtDelete;
    }
}
