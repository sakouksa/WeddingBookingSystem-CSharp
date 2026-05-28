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
    public partial class FormOpen : Form
    {
        public FormOpen()
        {
            InitializeComponent();
        }

        [Obsolete]
        public FormOpen(MainForm fr)
        {
            InitializeComponent();
            frm = fr;
        }

        [Obsolete]
        MainForm frm = new  MainForm();


        [Obsolete]
        private void FormOpen_Load(object sender, EventArgs e)
        {
            List<ClsProjectType> lsP = new List<ClsProjectType>();
            ClsProjectType obj;

            obj = new ClsProjectType();
            obj.code = "001";
            obj.name = "ពិធីអាពាហ៍ពិពាហ៍";
            lsP.Add(obj);

            obj = new ClsProjectType();
            obj.code = "002";
            obj.name = "ពិធីឡើងផ្ទះ";
            lsP.Add(obj);

            obj = new ClsProjectType();
            obj.code = "003";
            obj.name = "ពីធីខួបកំណើត";
            lsP.Add(obj);

            obj = new ClsProjectType();
            obj.code = "004";
            obj.name = "ពិធីបុណ្យ";
            lsP.Add(obj);

            bsprojectType.DataSource = lsP;

            LoadData();
        }

        [Obsolete]
        public void LoadData()
        {
            ClassConection login = new ClassConection();
            DataTable dt = new DataTable();
            ClsProject p;
            List<ClsProject> Ps = new List<ClsProject>();
            if (login._ErrorCode == 0)
            {
                string str = "select * From TblNewPrject where ProjectType in(N'"+CboType.SelectedValue+"')";
                login._ad = new System.Data.SqlClient.SqlDataAdapter(str, login._con);
                login._ad.Fill(dt);
                foreach (DataRow row in dt.Rows)
                {
                    p = new ClsProject();
                    p.DocEntry = Convert.ToInt32(row[0].ToString());
                    p.Type = row[1].ToString();
                    p.Name = row[2].ToString();

                    Ps.Add(p);
                }
                bsProject.Clear();
                bsProject.DataSource = Ps;
            }

            else
            {
                MessageBox.Show(login._ErrorMsg);

            }
        }

        [Obsolete]
        private void ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        [Obsolete]
        private void CboType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        [Obsolete]
        private void BtnAddOpen_Click(object sender, EventArgs e)
        {
            if(comboBox1.Text !="")
            {
                frm.projectType = CboType.SelectedValue.ToString();
                frm.projectName = comboBox1.SelectedValue.ToString();
                frm.BtnReport.Enabled = true;
                frm.BtnNew.Enabled = true;
                frm.TxtSearch.Enabled = true;
                frm.LoadProject();
                this.Hide();
            }
        }
    }
}
