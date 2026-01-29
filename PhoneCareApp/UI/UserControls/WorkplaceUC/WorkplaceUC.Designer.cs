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
            panel1 = new Panel();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            txtSearch = new TextBox();
            lblMessage = new Label();
            label1 = new Label();
            timer = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)dgvWP).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvWP
            // 
            dgvWP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvWP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWP.Dock = DockStyle.Bottom;
            dgvWP.Location = new Point(0, 90);
            dgvWP.Name = "dgvWP";
            dgvWP.ReadOnly = true;
            dgvWP.RowHeadersWidth = 51;
            dgvWP.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWP.Size = new Size(1282, 635);
            dgvWP.TabIndex = 0;
            dgvWP.SelectionChanged += dgvWP_SelectionChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(txtSearch);
            panel1.Controls.Add(lblMessage);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(1282, 84);
            panel1.TabIndex = 1;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1173, 25);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 29);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(1057, 25);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 29);
            btnEdit.TabIndex = 4;
            btnEdit.Text = "Chỉnh sửa";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(938, 25);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 3;
            btnAdd.Text = "Thêm mới";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(119, 27);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(788, 27);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblMessage
            // 
            lblMessage.AutoSize = true;
            lblMessage.BackColor = SystemColors.Control;
            lblMessage.Font = new Font("Segoe UI", 8F);
            lblMessage.ForeColor = Color.Red;
            lblMessage.Location = new Point(119, 57);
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
            label1.Location = new Point(30, 31);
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
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvWP;
        private Panel panel1;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnAdd;
        private TextBox txtSearch;
        private Label lblMessage;
        private Label label1;
        private System.Windows.Forms.Timer timer;
    }
}
