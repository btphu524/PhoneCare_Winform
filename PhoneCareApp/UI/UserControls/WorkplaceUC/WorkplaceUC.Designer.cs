namespace PhoneCareApp.UI.UserControls.WorkplaceUC
{
    partial class WorkplaceUC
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
            dgvWP = new DataGridView();
            contextMenuStrip = new ContextMenuStrip(components);
            cmtAdd = new ToolStripMenuItem();
            cmtEdit = new ToolStripMenuItem();
            cmtDelete = new ToolStripMenuItem();
            panel1 = new Panel();
            txtSearch = new TextBox();
            lblMessage = new Label();
            label1 = new Label();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvWP).BeginInit();
            contextMenuStrip.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvWP
            // 
            dgvWP.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvWP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWP.ContextMenuStrip = contextMenuStrip;
            dgvWP.Location = new Point(0, 90);
            dgvWP.Name = "dgvWP";
            dgvWP.ReadOnly = true;
            dgvWP.RowHeadersWidth = 51;
            dgvWP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWP.Size = new Size(1282, 635);
            dgvWP.TabIndex = 0;
            dgvWP.SelectionChanged += dgvWP_SelectionChanged;
            dgvWP.DoubleClick += dgvWP_DoubleClick;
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
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(lblMessage);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1282, 84);
            panel1.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(123, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(1126, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.BackColor = SystemColors.Control;
            lblMessage.Font = new Font("Segoe UI", 8F);
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(123, 57);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(149, 19);
            lblMessage.TabIndex = 1;
            lblMessage.Text = "Không tìm thấy cơ sở...";
            lblMessage.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(34, 31);
            label1.Name = "label1";
            label1.Size = new Size(83, 23);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm:";
            // 
            // timer
            // 
            timer.Interval = 500;
            timer.Tick += timer_Tick;
            // 
            // WorkplaceUC
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(dgvWP);
            Name = "WorkplaceUC";
            Size = new Size(1282, 725);
            Load += WorkplaceUC_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWP).EndInit();
            contextMenuStrip.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvWP;
        private Panel panel1;
        private TextBox txtSearch;
        private Label lblMessage;
        private Label label1;
        private System.Windows.Forms.Timer timer;
        private ContextMenuStrip contextMenuStrip;
        private ToolStripMenuItem cmtAdd;
        private ToolStripMenuItem cmtEdit;
        private ToolStripMenuItem cmtDelete;
    }
}
