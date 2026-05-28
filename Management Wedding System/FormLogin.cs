using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Management_Wedding_System
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        public FormLogin(MainForm frc)
        {
            frm = frc;
            InitializeComponent();
        }
        MainForm frm = new MainForm ();

        private void FormLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }

        [Obsolete]
        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                int found = 0;
                DataTable dt = new DataTable();
                ClassConection login = new ClassConection();
                if (login._ErrorCode == 0)
                {
                    string query = "Select * From TblLogin where Password in(N'" + TxtPassword.Text + "')";
                    login._ad = new System.Data.SqlClient.SqlDataAdapter(query, login._con);
                    login._ad.Fill(dt);
                    foreach (DataRow row in dt.Rows)
                    {
                        this.Hide();
                        found = 1;
                        frm.panel1.Visible = true;
                    }
                    if (found == 0)
                    {
                        MessageBox.Show(" លេខសម្ងាត់មិនត្រឹមត្រូវ! សូមពិនិត្យឡើងវិញ។",
                         "⚠ការចូលបរាជ័យ",
                         MessageBoxButtons.OK,
                         MessageBoxIcon.Warning);
                    }
                }
            }
        }
        private void FormLogin_Load(object sender, EventArgs e)
        {

        }
    }
}
