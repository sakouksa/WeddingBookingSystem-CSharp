using Management_Wedding_System;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;


namespace Management_Wedding_System
{
    public partial class MainForm : Form
    {
        [Obsolete]
        public MainForm()
        {
            InitializeComponent();
        }
        public string projectType;
        public string projectName;
        [Obsolete]
        private void FormMain_Load(object sender, EventArgs e)
        {
            panel1.Visible = false;
            Enble(false);
            DataTable dt = new DataTable();
            ClassConection login = new ClassConection();
            {
                if (login._ErrorCode == 0)
                {
                    string query = "Select * from TblLogin";
                    login._ad = new System.Data.SqlClient.SqlDataAdapter(query, login._con);
                    login._ad.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        if (row[1].ToString() != null || row[1].ToString() != "")
                        {
                            FormLogin frc = new FormLogin(this);
                            frc.ShowDialog();
                        }
                    }
                }
                else
                {
                    MessageBox.Show(login._ErrorMsg);
                }
            }
            LoadProject();
        }
        private void TxtID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                CboName.Focus();
            }
        }
        private void CboName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TxtAddress.Focus();
            }
        }
        private void TxtAddress_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NumRiel.Focus();
            }
        }
        private void NumRiel_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                NumUSD.Focus();
            }
        }
        private void NumUSD_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                TxtOther.Focus();
            }
        }
        private void TxtOther_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnSave.Focus();
            }
        }
        private void BtnSave_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnUpdate.Focus();
            }
        }
        private void BtnUpdate_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnReport.Focus();
            }
        }
        private void BtnReport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BtnNew.Focus();
            }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void MenuNew_Click(object sender, EventArgs e)
        {
            FormNew Frc = new FormNew();
            Frc.ShowDialog();
        }

        [Obsolete]
        private void MenuOpen_Click(object sender, EventArgs e)
        {
            FormOpen Frc = new FormOpen(this);
            Frc.ShowDialog();
        }
        private void setPasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSetPassword Frc = new FormSetPassword();
            Frc.ShowDialog();
        }
        private void MenuExit_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("តើអ្នកប្រាកដជាចង់បិទកម្មវិធីមែនទេ?",
                                  "បញ្ជាក់ការបិទកម្មវិធី",
                                  MessageBoxButtons.OKCancel,
                                  MessageBoxIcon.Question);

            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        [Obsolete]
        private void MenuSetUp_Click(object sender, EventArgs e)
        {
            FormSetUp Frc = new FormSetUp();
            Frc.ShowDialog();
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        public void Enble(Boolean t)
        {
            TxtID.Enabled = t;
            CboName.Enabled = t;
            TxtAddress.Enabled = t;
            NumRiel.Enabled = t;
            NumUSD.Enabled = t;
            TxtOther.Enabled = t;
            TxtSearch.Enabled = t;
            BtnNew.Enabled = t;
            BtnReport.Enabled = t;
            BtnSave.Enabled = t;
            BtnUpdate.Enabled = t;
        }

        [Obsolete]
        private void BtnNew_Click(object sender, EventArgs e)
        {
            Enble(true);
            BtnNew.Enabled = false;
            BtnUpdate.Enabled = false;
            loadDataCbo();
        }

        [Obsolete]
        public void loadDataCbo()
        {
            ClassConection login = new ClassConection();
            DataTable dt = new DataTable();
            if (login._ErrorCode == 0)
            {
                string str = "Select * From TblSetup";
                login._ad = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                login._ad.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    CboName.Items.Add(row[1].ToString());
                }
            }
            else
            {
                MessageBox.Show(login._ErrorMsg);

            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        [Obsolete]
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtID.Text.Trim()))
            {
                MessageBox.Show("⚠️ សូមបញ្ចូលលេខសម្គាល់...",
                                "📛 ព័ត៌មានខ្វះ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                TxtID.Focus();
                return;
            }
            if (string.IsNullOrEmpty(CboName.Text.Trim()))
            {
                MessageBox.Show("⚠️ សូមបញ្ចូលគោគ្ត-នាម...",
                                "📛 ព័ត៌មានខ្វះ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                CboName.Focus();
                return;
            }
            if (string.IsNullOrEmpty(TxtAddress.Text.Trim()))
            {
                MessageBox.Show("⚠️ សូមបញ្ចូលអាសយដ្ឋាន...",
                                "📛 ព័ត៌មានខ្វះ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                TxtAddress.Focus();
            }
            else
            {
                ClassConection login = new ClassConection();
                if (login._ErrorCode == 0)
                {
                    login._cmd = new System.Data.SqlClient.SqlCommand();
                    login._cmd.Connection = login._con;
                    login._cmd.CommandText = @"
                    INSERT INTO TblProject
                    (IDNo, Name, Addreess, KH, USD, Other, projectType, ProjectCode) 
                    VALUES 
                    (@IDNo, @Name, @Addreess, @KH, @USD, @Other, @projectType, @ProjectCode)";
                    login._cmd.Parameters.AddWithValue("@IDNo", TxtID.Text);
                    login._cmd.Parameters.AddWithValue("@Name", CboName.Text);
                    login._cmd.Parameters.AddWithValue("@Addreess", TxtAddress.Text);
                    login._cmd.Parameters.AddWithValue("@KH", NumRiel.Value);
                    login._cmd.Parameters.AddWithValue("@USD", NumUSD.Value);
                    login._cmd.Parameters.AddWithValue("@Other", TxtOther.Text);
                    login._cmd.Parameters.AddWithValue("@projectType", projectType);
                    login._cmd.Parameters.AddWithValue("@ProjectCode", projectName);
                    if (login._cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Add Seccesfuly");
                        LoadProject();
                    }
                    else
                    {
                        MessageBox.Show("Add Fial");
                    }
                }
                else
                {
                    MessageBox.Show(login._ErrorMsg);
                }
            }
        }
        [Obsolete]
        public void LoadProject()
        {
            ClassConection login = new ClassConection();
            DataTable dt = new DataTable();
            List<ClsProjectDetail> ls = new List<ClsProjectDetail>();
            ClsProjectDetail obj;
            if (login._ErrorCode == 0)
            {
                string str = "SELECT * FROM TblProject WHERE ProjectType = @ProjectType AND  = @projectName";
                SqlCommand cmd = new SqlCommand(str, login._con);
                cmd.Parameters.AddWithValue("@projectType", projectType);
                cmd.Parameters.AddWithValue("@projectName", projectName);
                login._ad = new SqlDataAdapter(cmd);
                login._ad.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    obj = new ClsProjectDetail();

                    try
                    {
                        obj.DocEntry = row[0] != DBNull.Value ? Convert.ToInt32(row[0].ToString()) : 0;
                    }
                    catch (FormatException ex)
                    {
                        Console.WriteLine("កំហុសក្នុងការបម្លែង DocEntry: " + ex.Message);
                        obj.DocEntry = 0;
                    }
                    obj.DocEntry += 1;
                    obj.IDNo = row[1].ToString();
                    obj.Name = row[2].ToString();
                    obj.Kh = row[3] != DBNull.Value && double.TryParse(row[3].ToString(), out double kh) ? kh : 0.0;
                    obj.USD = row[4] != DBNull.Value && double.TryParse(row[4].ToString(), out double usd) ? usd : 0.0;
                    obj.Address = row[5].ToString();
                    obj.Other = row[6].ToString();

                    ls.Add(obj);
                }
                dataGridView1 = null;
                BsProjectDetail.DataSource = ls;
                dataGridView1.DataSource = BsProjectDetail;
                //dataGridView1.AutoGenerateColumns = false;

                //dataGridView1.Columns["ProjectType"].Visible = false;
                //dataGridView1.Columns["ProjectCode"].Visible = false;
            }
            else
            {
                MessageBox.Show(login._ErrorMsg);
            }

            //ClassConection login = new ClassConection();
            //DataTable dt = new DataTable();
            //List<ClsProjectDetail> ls = new List<ClsProjectDetail>();
            //ClsProjectDetail obj;

            //if (string.IsNullOrEmpty(projectType) || string.IsNullOrEmpty(projectName))
            //{
            //    MessageBox.Show("⚠️ ProjectType ឬ ProjectName គឺវាលទទេ!");
            //    return;
            //}

            //if (login._ErrorCode == 0)
            //{
            //    if (login._con.State == ConnectionState.Closed) // ✅ បើក Connection
            //    {
            //        login._con.Open();
            //    }

            //    string str = "SELECT * FROM TblProject WHERE ProjectType = @ProjectType AND Name = @projectName";

            //    SqlCommand cmd = new SqlCommand(str, login._con);
            //    cmd.Parameters.AddWithValue("@ProjectType", projectType);
            //    cmd.Parameters.AddWithValue("@projectName", projectName);

            //    login._ad = new SqlDataAdapter(cmd);
            //    login._ad.Fill(dt);

            //    MessageBox.Show("📌 ចំនួនជួរ៖ " + dt.Rows.Count); // ✅ Debug

            //    if (dt.Rows.Count == 0)
            //    {
            //        MessageBox.Show("⚠️ គ្មានទិន្នន័យ!");
            //        return;
            //    }

            //    foreach (DataRow row in dt.Rows)
            //    {
            //        obj = new ClsProjectDetail();

            //        obj.DocEntry = row[0] != DBNull.Value ? Convert.ToInt32(row[0].ToString()) : 0;
            //        obj.IDNo = row[1].ToString();
            //        obj.Name = row[2].ToString();
            //        obj.Kh = row[3] != DBNull.Value && double.TryParse(row[3].ToString(), out double kh) ? kh : 0.0;
            //        obj.USD = row[4] != DBNull.Value && double.TryParse(row[4].ToString(), out double usd) ? usd : 0.0;
            //        obj.Address = row[5].ToString();
            //        obj.Other = row[6].ToString();

            //        ls.Add(obj);
            //    }

            //    MessageBox.Show("📌 ចំនួនក្នុង List: " + ls.Count); // ✅ Debug

            //    // ✅ Update DataGridView Binding
            //    BsProjectDetail.DataSource = null;
            //    BsProjectDetail.DataSource = ls;

            //    dataGridView1.AutoGenerateColumns = true; // ✅ បង្ហាញ Column
            //    dataGridView1.DataSource = BsProjectDetail;
            //    dataGridView1.Refresh();
            //}
            //else
            //{
            //    MessageBox.Show(login._ErrorMsg);
            //}



        }
    }
}





