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
            panel1 = new Panel();
            lblMessage = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            btnDelete = new Button();
            btnUpdate = new Button();
            btnAdd = new Button();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvNV).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvNV
            // 
            dgvNV.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNV.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvNV.Dock = DockStyle.Bottom;
            dgvNV.Location = new Point(0, 90);
            dgvNV.MultiSelect = false;
            dgvNV.Name = "dgvNV";
            dgvNV.ReadOnly = true;
            dgvNV.RowHeadersWidth = 51;
            dgvNV.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNV.Size = new Size(1282, 635);
            dgvNV.TabIndex = 0;
            dgvNV.SelectionChanged += dgvNV_SelectionChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(lblMessage);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnUpdate);
            panel1.Controls.Add(btnAdd);
            panel1.Dock = DockStyle.Top;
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
            lblMessage.Location = new Point(119, 57);
            lblMessage.Name = "lblMessage";
            lblMessage.Size = new Size(177, 19);
            lblMessage.TabIndex = 5;
            lblMessage.Text = "Không tìm thấy nhân viên...";
            lblMessage.Visible = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(119, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(788, 27);
            txtSearch.TabIndex = 4;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(30, 31);
            label1.Name = "label1";
            label1.Size = new Size(83, 23);
            label1.TabIndex = 3;
            label1.Text = "Tìm kiếm:";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1173, 25);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(1057, 25);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 1;
            btnUpdate.Text = "Chỉnh sửa";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(938, 25);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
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
        private Button btnDelete;
        private Button btnUpdate;
        private Button btnAdd;
        private System.Windows.Forms.Timer timer;
    }
}
