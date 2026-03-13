using Grifindo_programming_.myfolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Grifindo_programming_
{
    public partial class Count_of_leave_interface : Form
    {
        Count_of_leave leaves  = new Count_of_leave();
        Worker job = new Worker();   

        public Count_of_leave_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            leaves.save();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            leaves.update();
            leaves.loadtableGridview_countofleave();
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            leaves.delete();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Count_of_leave_interface_Load(object sender, EventArgs e)
        {
             
            job.loadAsFK(txtworkerfk);
            leaves.Mytable_count_of_leaves = countofleaveGridView;
            leaves.loadtableGridview_countofleave();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            leaves.Id = int.Parse(txtid.Text);
        }

        private void txtmontlyleaves_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtworkerfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            leaves.Worker_fk= int.Parse(txtworkerfk.SelectedValue.ToString());
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            

        }

        private void countofleaveGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = countofleaveGridView.Rows[rowbox].Cells["id"].Value.ToString();
            txtmontlyleaves.Text = countofleaveGridView.Rows[rowbox].Cells["Monthly_leaves"].Value.ToString();
            txtworkerfk.Text = countofleaveGridView.Rows[rowbox].Cells["Worker_fk"].Value.ToString();
        }

        private void txtmontlyleaves_ValueChanged(object sender, EventArgs e)
        {
            leaves.Monthly_leaves = Convert.ToDateTime(txtmontlyleaves.Text);



        }
    }
}
