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
using System.Xml.Linq;

namespace Grifindo_programming_
{
    public partial class Leave_propose_interface : Form
    {
        Leave_propose request = new Leave_propose();
        Worker job = new Worker();
        public Leave_propose_interface()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Leave_propose_interface_Load(object sender, EventArgs e)
        {
            job.loadAsFK(txtworkerfk);
            request.Mytable_leave_propose=leaveproposeGridView;
            request.loadtableGridviewleave_propose();

        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            request.save();
           
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            request.delete();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            request.update();
            request.loadtableGridviewleave_propose();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            request.Id= int.Parse(txtid.Text);  
        }

        private void txtlst_ValueChanged(object sender, EventArgs e)
        {
            request.Leave_date = Convert.ToDateTime(txtleavedate.Text);
        }

        private void txtlet_ValueChanged(object sender, EventArgs e)
        {
            

        }

        private void txtpurpose_TextChanged(object sender, EventArgs e)
        {
            request.Purpose= txtpurpose.Text;
        }

        private void txttotaldays_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtworkerfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            request.Worker_fk = int.Parse(txtworkerfk.SelectedValue.ToString());
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtpurpose.Clear();
           
        }

        private void leaveproposeGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            request.loadtableGridviewleave_propose();
        }

        private void leaveproposeGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int rowbox = e.RowIndex;
            txtid.Text = leaveproposeGridView.Rows[rowbox].Cells["Id"].Value.ToString();
            txtleavedate.Text = leaveproposeGridView.Rows[rowbox].Cells["Leave_date"].Value.ToString();
            txtpurpose.Text = leaveproposeGridView.Rows[rowbox].Cells["Purpose"].Value.ToString();
            txtworkerfk.Text = leaveproposeGridView.Rows[rowbox].Cells["Worker_fk"].Value.ToString();
        }
    }
}
