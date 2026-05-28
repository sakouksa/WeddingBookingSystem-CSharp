using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Management_Wedding_System
{
    public partial class FormSetUp : Form
    {
        [Obsolete]
        public FormSetUp()
        {
            InitializeComponent();
        }

        [Obsolete]
        private void BtnNew_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(TxtName.Text.Trim()))
            {
                MessageBox.Show("⚠️សូមបញ្ចូលឈ្មោះ...",
                                "⚠️  ព័ត៌មានខ្វះ",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                TxtName.Focus();
                return;
            }

            ClassConection login = new ClassConection();
            if (login._ErrorCode == 0)
            {
                string str = "insert into TblSetup values(N'" + TxtName.Text + "')";
                login._cmd = new System.Data.SqlClient.SqlCommand();
                login._cmd.Connection = login._con;
                login._cmd.CommandText = str;
                if (login._cmd.ExecuteNonQuery() == 1)
                {
                    MessageBox.Show("បញ្ចូលទិន្នន័យបានបញ្ចូលដោយជោគជ័យ!", "ព័ត៌មាន",
                     MessageBoxButtons.OK, MessageBoxIcon.Information);
                    loadData();

                }
                else
                {
                    MessageBox.Show("Add Error Fail");
                }

            }
            else
            {
                MessageBox.Show(login._ErrorMsg);
            }
        }

        [Obsolete]
        private void FormSetUp_Load(object sender, EventArgs e)
        {
            loadData();
        }

        [Obsolete]
        public void loadData()
        {
            ClassConection login = new ClassConection();
            DataTable dt = new DataTable();
            ClsSetup clsSetup;
            List<ClsSetup> clsSetups = new List<ClsSetup>();
            if (login._ErrorCode == 0)
            {
                string str = "SELECT * FROM TblSetUp ORDER BY DocEntry DESC";
                login._ad = new System.Data.SqlClient.SqlDataAdapter(str, login._con);

                login._ad.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    clsSetup = new ClsSetup();
                    clsSetup.DocEntry = Convert.ToInt32(row[0].ToString());
                    clsSetup.Name = row[1].ToString();
                    clsSetups.Add(clsSetup);
                }
                DataGridSetUp.DataSource = null;
                bsSetup.DataSource = clsSetups;
                DataGridSetUp.DataSource = bsSetup;
               
            }

            else
            {
                MessageBox.Show(login._ErrorMsg);
            }
        }

    }
}
