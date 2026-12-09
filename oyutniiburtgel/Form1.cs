using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace oyutniiburtgel
{
    public partial class Form1 : Form
    {
        private int total = 0;

        public Form1()
        {
            InitializeComponent();
        }

        // ================= БҮРТГЭХ ТОВЧ =================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            // 1. Оюутны код хоосон эсэх
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Оюутны кодоо оруулна уу.", "Анхаар",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCode.Focus();
                return;
            }

            // 2. Тэнхим сонгосон эсэх
            if (cmbDepartment.SelectedIndex < 0)
            {
                MessageBox.Show("Тэнхимээ сонгоно уу.", "Анхаар",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbDepartment.Focus();
                return;
            }

            // 3. Утгуудыг унших
            string code = txtCode.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string age = numAge.Value.ToString();
            string birth = dtpBirth.Value.ToString("yyyy-MM-dd");
            string study = rbDay.Checked ? "Өдрийн" : "Оройн";
            string scholar = chkScholarship.Checked ? "Тийм" : "Үгүй";
            string department = cmbDepartment.SelectedItem?.ToString() ?? "-";
            string language = lstLanguage.SelectedItem?.ToString() ?? "-";
            string subjects = clbSubjects.CheckedItems.Count > 0
                                ? string.Join(", ", clbSubjects.CheckedItems.Cast<string>())
                                : "-";

            // 4. RichTextBox-д гаргах
            rtbInfo.Clear();
            AppendTitle("ОЮУТНЫ БҮРТГЭЛ");
            AppendField("Код", code);
            AppendField("Утас", phone);
            AppendField("Нас", age);
            AppendField("Төрсөн өдөр", birth);
            AppendField("Сургалт", study);
            AppendField("Тэтгэлэг", scholar);
            AppendField("Тэнхим", department);
            AppendField("Хичээл", subjects);
            AppendField("Хэл", language);

            // 5. Хүснэгтэд нэмэх
            dgvStudents.Rows.Add(code, phone, age);

            // 6. Нийт тоолуур
            total++;
            lblTotal.Text = "Нийт: " + total;
        }

        // ================= ТУСЛАХ ФУНКЦУУД =================

        // Гарчиг: том, цэнхэр, тод
        private void AppendTitle(string text)
        {
            rtbInfo.SelectionFont = new Font(rtbInfo.Font.FontFamily, 14, FontStyle.Bold);
            rtbInfo.SelectionColor = Color.DarkBlue;
            rtbInfo.AppendText(text + Environment.NewLine + Environment.NewLine);
        }

        // Нэр (тод, хар) + утга (ногоон)
        private void AppendField(string label, string value)
        {
            value = value ?? "";

            rtbInfo.SelectionFont = new Font(rtbInfo.Font, FontStyle.Bold);
            rtbInfo.SelectionColor = Color.Black;
            rtbInfo.AppendText(label + ": ");

            rtbInfo.SelectionFont = new Font(rtbInfo.Font, FontStyle.Regular);
            rtbInfo.SelectionColor = Color.DarkGreen;
            rtbInfo.AppendText(value + Environment.NewLine);
        }

        // ================= ЦЭВЭРЛЭХ (LinkLabel) =================
        private void linkClear_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            txtCode.Clear();
            txtPhone.Clear();
            numAge.Value = numAge.Minimum;
            dtpBirth.Value = DateTime.Today;
            cmbDepartment.SelectedIndex = -1;
            chkScholarship.Checked = false;
            rbDay.Checked = true;
            lstLanguage.ClearSelected();

            for (int i = 0; i < clbSubjects.Items.Count; i++)
            {
                clbSubjects.SetItemChecked(i, false);
            }

            rtbInfo.Clear();
        }

        // Designer-т холбогдсон хоосон үзэгдэл
        private void txtCode_TextChanged(object sender, EventArgs e)
        {
        }

        private void dtpBirth_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}