using System.Drawing;
using System.Windows.Forms;
namespace oyutniiburtgel
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            TreeNode treeNode1 = new TreeNode("Компьютерын ухаан");
            TreeNode treeNode2 = new TreeNode("Мэдээллийн технологи");
            TreeNode treeNode3 = new TreeNode("Программ хангамж");
            TreeNode treeNode4 = new TreeNode("Математик");
            TreeNode treeNode5 = new TreeNode("Физик");
            TreeNode treeNode6 = new TreeNode("Байгалийн ухаанy сургууль", new TreeNode[] { treeNode4, treeNode5 });
            txtCode = new TextBox();
            lblTotal = new Label();
            linkClear = new LinkLabel();
            chkScholarship = new CheckBox();
            rbDay = new RadioButton();
            rbEvening = new RadioButton();
            clbSubjects = new CheckedListBox();
            numAge = new NumericUpDown();
            cmbDepartment = new ComboBox();
            txtPhone = new TextBox();
            dtpBirth = new DateTimePicker();
            lstLanguage = new ListBox();
            dgvStudents = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colPhone = new DataGridViewTextBoxColumn();
            colAge = new DataGridViewTextBoxColumn();
            pictureBox1 = new PictureBox();
            tvSciences = new TreeView();
            rtbInfo = new RichTextBox();
            btnRegister = new Button();
            progressBar1 = new ProgressBar();
            ((System.ComponentModel.ISupportInitialize)numAge).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // txtCode
            // 
            txtCode.Location = new Point(25, 23);
            txtCode.Margin = new Padding(4, 4, 4, 4);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(186, 31);
            txtCode.TabIndex = 0;
            txtCode.Text = "M.SW24D062";
            txtCode.TextChanged += txtCode_TextChanged;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(268, 27);
            lblTotal.Margin = new Padding(4, 0, 4, 0);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(71, 25);
            lblTotal.TabIndex = 1;
            lblTotal.Text = "Нийт: 0";
            // 
            // linkClear
            // 
            linkClear.AutoSize = true;
            linkClear.Location = new Point(488, 27);
            linkClear.Margin = new Padding(4, 0, 4, 0);
            linkClear.Name = "linkClear";
            linkClear.Size = new Size(87, 25);
            linkClear.TabIndex = 2;
            linkClear.TabStop = true;
            linkClear.Text = "Цэвэрлэх";
            linkClear.LinkClicked += linkClear_LinkClicked;
            // 
            // chkScholarship
            // 
            chkScholarship.AutoSize = true;
            chkScholarship.Location = new Point(25, 112);
            chkScholarship.Margin = new Padding(4, 4, 4, 4);
            chkScholarship.Name = "chkScholarship";
            chkScholarship.Size = new Size(126, 29);
            chkScholarship.TabIndex = 3;
            chkScholarship.Text = "Тэтгэлэгтэй";
            chkScholarship.UseVisualStyleBackColor = true;
            // 
            // rbDay
            // 
            rbDay.AutoSize = true;
            rbDay.Checked = true;
            rbDay.Location = new Point(25, 150);
            rbDay.Margin = new Padding(4, 4, 4, 4);
            rbDay.Name = "rbDay";
            rbDay.Size = new Size(167, 29);
            rbDay.TabIndex = 4;
            rbDay.TabStop = true;
            rbDay.Text = "Өдрийн сургалт";
            rbDay.UseVisualStyleBackColor = true;
            // 
            // rbEvening
            // 
            rbEvening.AutoSize = true;
            rbEvening.Location = new Point(25, 188);
            rbEvening.Margin = new Padding(4, 4, 4, 4);
            rbEvening.Name = "rbEvening";
            rbEvening.Size = new Size(158, 29);
            rbEvening.TabIndex = 5;
            rbEvening.Text = "Оройн сургалт";
            rbEvening.UseVisualStyleBackColor = true;
            // 
            // clbSubjects
            // 
            clbSubjects.CheckOnClick = true;
            clbSubjects.FormattingEnabled = true;
            clbSubjects.Items.AddRange(new object[] { "Программчлал", "Өгөгдлийн бүтэц", "Алгоритм", "Өгөгдлийн сан", "Сүлжээ" });
            clbSubjects.Location = new Point(25, 231);
            clbSubjects.Margin = new Padding(4, 4, 4, 4);
            clbSubjects.Name = "clbSubjects";
            clbSubjects.Size = new Size(206, 116);
            clbSubjects.TabIndex = 6;
            // 
            // numAge
            // 
            numAge.Location = new Point(25, 400);
            numAge.Margin = new Padding(4, 4, 4, 4);
            numAge.Maximum = new decimal(new int[] { 80, 0, 0, 0 });
            numAge.Minimum = new decimal(new int[] { 16, 0, 0, 0 });
            numAge.Name = "numAge";
            numAge.Size = new Size(206, 31);
            numAge.TabIndex = 7;
            numAge.Value = new decimal(new int[] { 21, 0, 0, 0 });
            // 
            // cmbDepartment
            // 
            cmbDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDepartment.FormattingEnabled = true;
            cmbDepartment.Items.AddRange(new object[] { "Мэдээллийн технологи", "Бизнесийн удирдлага", "Эдийн засаг", "Хууль зүй" });
            cmbDepartment.Location = new Point(25, 494);
            cmbDepartment.Margin = new Padding(4, 4, 4, 4);
            cmbDepartment.Name = "cmbDepartment";
            cmbDepartment.Size = new Size(206, 33);
            cmbDepartment.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(25, 544);
            txtPhone.Margin = new Padding(4, 4, 4, 4);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(206, 31);
            txtPhone.TabIndex = 9;
            txtPhone.Text = "9999-9999";
            // 
            // dtpBirth
            // 
            dtpBirth.Format = DateTimePickerFormat.Short;
            dtpBirth.Location = new Point(25, 588);
            dtpBirth.Margin = new Padding(4, 4, 4, 4);
            dtpBirth.Name = "dtpBirth";
            dtpBirth.Size = new Size(206, 31);
            dtpBirth.TabIndex = 10;
            dtpBirth.ValueChanged += dtpBirth_ValueChanged;
            // 
            // lstLanguage
            // 
            lstLanguage.FormattingEnabled = true;
            lstLanguage.Items.AddRange(new object[] { "Монгол", "Англи", "Орос", "Хятад", "Япон", "Солонгос" });
            lstLanguage.Location = new Point(268, 112);
            lstLanguage.Margin = new Padding(4, 4, 4, 4);
            lstLanguage.Name = "lstLanguage";
            lstLanguage.Size = new Size(186, 154);
            lstLanguage.TabIndex = 11;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AllowUserToDeleteRows = false;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Columns.AddRange(new DataGridViewColumn[] { colName, colPhone, colAge });
            dgvStudents.Location = new Point(482, 112);
            dgvStudents.Margin = new Padding(4, 4, 4, 4);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.RowHeadersWidth = 51;
            dgvStudents.Size = new Size(325, 144);
            dgvStudents.TabIndex = 12;
            // 
            // colName
            // 
            colName.HeaderText = "Овог нэр";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 200;
            // 
            // colPhone
            // 
            colPhone.HeaderText = "Утас";
            colPhone.MinimumWidth = 8;
            colPhone.Name = "colPhone";
            colPhone.ReadOnly = true;
            colPhone.Width = 90;
            // 
            // colAge
            // 
            colAge.HeaderText = "Нас";
            colAge.MinimumWidth = 8;
            colAge.Name = "colAge";
            colAge.ReadOnly = true;
            colAge.Width = 60;
            // 
            // pictureBox1
            // 
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Location = new Point(268, 281);
            pictureBox1.Margin = new Padding(4, 4, 4, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(187, 212);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 13;
            pictureBox1.TabStop = false;
            // 
            // tvSciences
            // 
            tvSciences.Location = new Point(482, 281);
            tvSciences.Margin = new Padding(4, 4, 4, 4);
            tvSciences.Name = "tvSciences";
            treeNode1.Name = "";
            treeNode1.Text = "Компьютерын ухаан";
            treeNode2.Name = "";
            treeNode2.Text = "Мэдээллийн технологи";
            treeNode3.Name = "";
            treeNode3.Text = "Программ хангамж";
            treeNode4.Name = "";
            treeNode4.Text = "Математик";
            treeNode5.Name = "";
            treeNode5.Text = "Физик";
            treeNode6.Name = "";
            treeNode6.Text = "Байгалийн ухаанy сургууль";
            tvSciences.Nodes.AddRange(new TreeNode[] { treeNode1, treeNode2, treeNode3, treeNode6 });
            tvSciences.Size = new Size(324, 212);
            tvSciences.TabIndex = 14;
            // 
            // rtbInfo
            // 
            rtbInfo.Location = new Point(268, 512);
            rtbInfo.Margin = new Padding(4, 4, 4, 4);
            rtbInfo.Name = "rtbInfo";
            rtbInfo.ReadOnly = true;
            rtbInfo.Size = new Size(536, 374);
            rtbInfo.TabIndex = 15;
            rtbInfo.Text = "";
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnRegister.ForeColor = Color.Blue;
            btnRegister.Location = new Point(25, 650);
            btnRegister.Margin = new Padding(4, 4, 4, 4);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(206, 69);
            btnRegister.TabIndex = 16;
            btnRegister.Text = "Бүртгэх";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // progressBar1
            // 
            progressBar1.ForeColor = Color.ForestGreen;
            progressBar1.Location = new Point(25, 919);
            progressBar1.Margin = new Padding(4, 4, 4, 4);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(782, 31);
            progressBar1.TabIndex = 17;
            progressBar1.Value = 100;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(826, 914);
            Controls.Add(progressBar1);
            Controls.Add(btnRegister);
            Controls.Add(rtbInfo);
            Controls.Add(tvSciences);
            Controls.Add(pictureBox1);
            Controls.Add(dgvStudents);
            Controls.Add(lstLanguage);
            Controls.Add(dtpBirth);
            Controls.Add(txtPhone);
            Controls.Add(cmbDepartment);
            Controls.Add(numAge);
            Controls.Add(clbSubjects);
            Controls.Add(rbEvening);
            Controls.Add(rbDay);
            Controls.Add(chkScholarship);
            Controls.Add(linkClear);
            Controls.Add(lblTotal);
            Controls.Add(txtCode);
            Margin = new Padding(4, 4, 4, 4);
            Name = "Form1";
            Text = "Оюутны бүртгэлийн программ";
            ((System.ComponentModel.ISupportInitialize)numAge).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCode;
        private Label lblTotal;
        private LinkLabel linkClear;
        private CheckBox chkScholarship;
        private RadioButton rbDay;
        private RadioButton rbEvening;
        private CheckedListBox clbSubjects;
        private NumericUpDown numAge;
        private ComboBox cmbDepartment;
        private TextBox txtPhone;
        private DateTimePicker dtpBirth;
        private ListBox lstLanguage;
        private DataGridView dgvStudents;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colPhone;
        private DataGridViewTextBoxColumn colAge;
        private PictureBox pictureBox1;
        private TreeView tvSciences;
        private RichTextBox rtbInfo;
        private Button btnRegister;
        private ProgressBar progressBar1;
    }
}