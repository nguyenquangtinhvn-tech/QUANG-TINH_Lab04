using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace QLSV
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "MSSV";
            dataGridView1.Columns[1].Name = "Ho Ten";
            dataGridView1.Columns[2].Name = "Gioi Tinh";
            dataGridView1.Columns[3].Name = "Diem TB";
            dataGridView1.Columns[4].Name = "Khoa";

            comboBox1.Items.Add("QTKD");
            comboBox1.Items.Add("CNTT");
            comboBox1.Items.Add("NNA");
            comboBox1.SelectedIndex = 0; 

            radioButton2.Checked = true;

            textBox4.Text = "0";  
            textBox5.Text = "0"; 
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string mssv = textBox1.Text.Trim();
            string hoten = textBox2.Text.Trim();
            string diem = textBox3.Text.Trim();
            string gioitinh = radioButton1.Checked ? "Nam" : "Nu";
            string khoa = comboBox1.SelectedItem.ToString();
            if (mssv == "" || hoten == "" || diem == "")
            {
                MessageBox.Show("Vui long nhap day du thong tin!");
                return;
            }

            bool daCo = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells[0].Value.ToString() == mssv)
                {
                    row.Cells[1].Value = hoten;
                    row.Cells[2].Value = gioitinh;
                    row.Cells[3].Value = diem;
                    row.Cells[4].Value = khoa;

                    MessageBox.Show("Cap nhat du lieu thanh cong!");
                    daCo = true;
                    break;
                }
            }

            if (!daCo)
            {
                dataGridView1.Rows.Add(mssv, hoten, gioitinh, diem, khoa);
                MessageBox.Show("Them moi du lieu thanh cong!");
            }
            TinhTongSV();

            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            radioButton2.Checked = true;
            comboBox1.SelectedIndex = 0;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string mssv = textBox1.Text.Trim();
            if (mssv == "")
            {
                MessageBox.Show("Vui long nhap MSSV can xoa");
                return;
            }

            bool timThay = false;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells[0].Value.ToString() == mssv)
                {
                    timThay = true;
                    DialogResult dr = MessageBox.Show("Ban co chac muon xoa sinh vien nay?",
                        "Xac nhan", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (dr == DialogResult.Yes)
                    {
                        dataGridView1.Rows.Remove(row);
                        MessageBox.Show("Xoa sinh vien thanh cong");
                    }
                    break;
                }
            }

            if (!timThay)
            {
                MessageBox.Show("Khong tim thay MSSV can xoa!");
            }
            TinhTongSV();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count - 1)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                textBox1.Text = row.Cells[0].Value.ToString();
                textBox2.Text = row.Cells[1].Value.ToString();
                string gt = row.Cells[2].Value.ToString();
                if (gt == "Nam") radioButton1.Checked = true;
                else radioButton2.Checked = true;
                textBox3.Text = row.Cells[3].Value.ToString();
                comboBox1.SelectedItem = row.Cells[4].Value.ToString();
            }
        }

        private void TinhTongSV()
        {
            int nam = 0, nu = 0;
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                if (row.Cells[2].Value.ToString() == "Nam") nam++;
                else nu++;
            }
            textBox4.Text = nam.ToString();
            textBox5.Text = nu.ToString();
        }
    }
}