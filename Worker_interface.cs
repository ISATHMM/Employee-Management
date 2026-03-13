using Grifindo_programming_.myfolder;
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

namespace Grifindo_programming_
{
    public partial class Worker_interface : Form
    {
        Worker worker_ = new Worker();
        System_users admin = new System_users();
        public Worker_interface()
        {
            InitializeComponent();
        }

        private void Worker_interface_Load(object sender, EventArgs e)
        {
            admin.loadAsFK(txtsysemuserfk);
            worker_.Mytable_worker = GridView_worker;
            worker_.loadtableGridview_worker();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            worker_.save();
        }

        private void txtmonthlysalary_TextChanged(object sender, EventArgs e)
        {
            try
            {
                worker_.Monthly_salary = float.Parse(txtmonthlysalary.Text);
            }
            catch (Exception)
            {
                txtmonthlysalary.Text = "";
            }
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            try
            {
                worker_.Id = int.Parse(txtid.Text);
            }catch(Exception)
            {
                txtid.Text = "";
            }
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            worker_.Name = txtname.Text;
        }

        private void txtsysemuserfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            worker_.System_user_fk = int.Parse(txtsysemuserfk.SelectedValue.ToString());
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtname.Clear();
            txtaddress.Clear();
            txtmonthlysalary.Clear();
            txtovertimerateforhour.Clear();
            txtallowance.Clear();   
           

        }
        private void deletebtn_Click(object sender, EventArgs e)
        {
            worker_.delete();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            worker_.update();
            worker_.loadtableGridview_worker();
        }

        private void txtaddress_TextChanged(object sender, EventArgs e)
        {
            worker_.Address = txtaddress.Text;
        }

        private void GridView_worker_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtovertimerateforhour_TextChanged(object sender, EventArgs e)
        {
            try
            {
                worker_.overtime_rate_for_hour = float.Parse(txtovertimerateforhour.Text);
            }
            catch (Exception)
            {
                txtovertimerateforhour.Text = "";
            }
        }

        private void txtallowance_TextChanged(object sender, EventArgs e)
        {
            try
            {
                worker_.allowance = float.Parse(txtallowance.Text);
            }
            catch (Exception)
            {
                txtallowance.Text = "";
            }
        }

        private void GridView_worker_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = GridView_worker.Rows[rowbox].Cells["Id"].Value.ToString();
            txtname.Text = GridView_worker.Rows[rowbox].Cells["Name"].Value.ToString();
            txtaddress.Text = GridView_worker.Rows[rowbox].Cells["Address"].Value.ToString();
            txtmonthlysalary.Text = GridView_worker.Rows[rowbox].Cells["Monthly_salary"].Value.ToString();
            txtovertimerateforhour.Text = GridView_worker.Rows[rowbox].Cells["overtime_rate_for_hour"].Value.ToString();
            txtallowance.Text = GridView_worker.Rows[rowbox].Cells["allowance"].Value.ToString();
            txtsysemuserfk.Text = GridView_worker.Rows[rowbox].Cells["System_user_fk"].Value.ToString();

        }
    }
}
