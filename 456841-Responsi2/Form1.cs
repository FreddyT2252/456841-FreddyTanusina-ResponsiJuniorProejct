using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Windows.Forms;

namespace _456841_Responsi2
{
    public partial class Form1 : Form
    {
        string connString = "Host=localhost;Port=5433;Username=postgres;Password=12345;Database=Responsi2";

        Dictionary<string, int> proyekMap = new Dictionary<string, int>();
        Dictionary<int, int> proyekBudget = new Dictionary<int, int>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProyek();
            LoadData();

            tbProyek.ReadOnly = true;
            tbStatus.ReadOnly = true;

            tbProyek.Click += (s, a) => Dropdown(tbProyek, new List<string>(proyekMap.Keys));
            tbStatus.Click += (s, a) => Dropdown(tbStatus, new List<string>() { "Freelance", "Full Time" });
        }

        private void Dropdown(TextBox tb, List<string> items)
        {
            ListBox lb = new ListBox();
            lb.Items.AddRange(items.ToArray());
            lb.Width = tb.Width;
            lb.Height = 100;
            lb.Location = this.PointToClient(tb.PointToScreen(new System.Drawing.Point(0, tb.Height)));

            lb.Click += (s, e) =>
            {
                tb.Text = lb.SelectedItem.ToString();
                this.Controls.Remove(lb);
            };

            this.Controls.Add(lb);
            lb.BringToFront();
            lb.Focus();
            lb.LostFocus += (s, e) => this.Controls.Remove(lb);
        }
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void LoadProyek()
        {
            proyekMap.Clear();
            proyekBudget.Clear();

            using (var con = new NpgsqlConnection(connString))
            {
                con.Open();
                using (var cmd = new NpgsqlCommand("SELECT id_proyek, nama_proyek, budget FROM proyek", con))
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        proyekMap[rd.GetString(1)] = rd.GetInt32(0);
                        proyekBudget[rd.GetInt32(0)] = rd.GetInt32(2);
                    }
                }
            }
        }

        private void LoadData()
        {
            using (var con = new NpgsqlConnection(connString))
            {
                con.Open();
                using (var da = new NpgsqlDataAdapter(
                    "SELECT d.id_dev, d.nama_dev, p.nama_proyek, d.status_kontrak, d.fitur, d.bug, d.skor, d.total_gaji " +
                    "FROM developer d JOIN proyek p ON d.id_proyek = p.id_proyek",
                    con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgv1.DataSource = dt;
                }
            }
        }

        private int HitungSkor(string status, int fitur, int bug)
        {
            if (status == "Full Time")
            {
                return (10 *fitur) - (5*bug);
            }
            else
            {
                if (fitur == 0) return 0;
                double s = 100*(1 - ((2* bug)/(3 *fitur)));
                return s < 0 ? 0 : (int)s;
            }
        }

        private int HitungGaji(string status, int fitur, int skor)
        {
            if (status == "Full Time")
            {
                return 5000000 + (skor *200000);
            }
            else
            {
                if (skor >=80) return fitur*500000;
                if (skor >=50) return fitur*400000;
                return fitur*250000;
            }
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
        private bool IsUnderBudget(int proyekId, int fitur)
        {
            int budget = proyekBudget[proyekId];
            int minimal = fitur * 300000;
            return minimal > budget;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
           

            int fitur = int.Parse(tbFitur.Text);
            int bug = int.Parse(tbBug.Text);

            int proyekId = proyekMap[tbProyek.Text];

            if (IsUnderBudget(proyekId, fitur))
            {
                MessageBox.Show("underbudget!");
                return;
            }

            int skor = HitungSkor(tbStatus.Text, fitur, bug);
            int gaji = HitungGaji(tbStatus.Text, fitur, skor);

            using (var con = new NpgsqlConnection(connString))
            {
                con.Open();
                string q = "INSERT INTO developer (id_dev, id_proyek, nama_dev, status_kontrak, fitur, bug, skor, total_gaji) VALUES  @p, @n, @s, @f, @b, @sk, @tg)";

                using (var cmd = new NpgsqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@p", proyekId);
                    cmd.Parameters.AddWithValue("@n", tbNama.Text);
                    cmd.Parameters.AddWithValue("@s", tbStatus.Text);
                    cmd.Parameters.AddWithValue("@f", fitur);
                    cmd.Parameters.AddWithValue("@b", bug);
                    cmd.Parameters.AddWithValue("@sk", skor);
                    cmd.Parameters.AddWithValue("@tg", gaji);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgv1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgv1.SelectedRows[0].Cells[0].Value);

            int fitur = int.Parse(tbFitur.Text);
            int bug = int.Parse(tbBug.Text);
            int proyekId = proyekMap[tbProyek.Text];

            if (IsUnderBudget(proyekId, fitur))
            {
                MessageBox.Show("UNDERBUDGETTE!");
                return;
            }

            int skor = HitungSkor(tbStatus.Text, fitur, bug);
            int gaji = HitungGaji(tbStatus.Text, fitur, skor);

            using (var con = new NpgsqlConnection(connString))
            {
                con.Open();
                string q = "UPDATE developer SET nama_dev=@n, id_proyek=@p, status_kontrak=@s, fitur=@f, bug=@b, skor=@sk, total_gaji=@tg WHERE id_dev=@id";

                using (var cmd = new NpgsqlCommand(q, con))
                {
                    cmd.Parameters.AddWithValue("@n", tbNama.Text);
                    cmd.Parameters.AddWithValue("@p", proyekId);
                    cmd.Parameters.AddWithValue("@s", tbStatus.Text);
                    cmd.Parameters.AddWithValue("@f", fitur);
                    cmd.Parameters.AddWithValue("@b", bug);
                    cmd.Parameters.AddWithValue("@sk", skor);
                    cmd.Parameters.AddWithValue("@tg", gaji);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv1.SelectedRows.Count == 0) return;

            int id = Convert.ToInt32(dgv1.SelectedRows[0].Cells[0].Value);

            using (var con = new NpgsqlConnection(connString))
            {
                con.Open();
                using (var cmd = new NpgsqlCommand("DELETE FROM developer WHERE id_dev=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }

            LoadData();
        }

        private void gridDev_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                tbNama.Text = dgv1.Rows[e.RowIndex].Cells[0].Value.ToString();
                tbProyek.Text = dgv1.Rows[e.RowIndex].Cells[1].Value.ToString();
                tbStatus.Text = dgv1.Rows[e.RowIndex].Cells[2].Value.ToString();
                tbFitur.Text = dgv1.Rows[e.RowIndex].Cells[3].Value.ToString();
                tbBug.Text = dgv1.Rows[e.RowIndex].Cells[4].Value.ToString();
            }
        }

        
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

    }
}

