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
    public partial class FormNew : Form
    {
        private SqlConnection connection;

        public FormNew()
        {
            InitializeComponent();
        }
        private void FormNew_Load(object sender, EventArgs e)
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
                string str = "SELECT * FROM TblSetUp ORDER BY DocEntry DESC";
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
            }

            else
            {
                MessageBox.Show(login._ErrorMsg);
            }
        }

        [Obsolete]
        private void BtnAddNew_Click(object sender, EventArgs e)
        {
            if(TxtName.Text == "")
            {
                MessageBox.Show("Pleas in put project name");
            }
            else
            {
                ClassConection login = new ClassConection();
                if (login._ErrorCode == 0)
                {
                    login._cmd = new System.Data.SqlClient.SqlCommand();
                    login._cmd.Connection = login._con;

                    login._cmd.CommandText = "INSERT INTO TblNewPrject (ProjectType, ProjectName)" +
                     " VALUES (N'" + CboType.SelectedValue + "', N'" + TxtName.Text + "')";
                    if (login._cmd.ExecuteNonQuery() == 1)
                    {
                        MessageBox.Show("Add Seccesfuly");
                        this.Hide();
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
        
    }
}
