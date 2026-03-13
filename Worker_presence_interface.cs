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
    public partial class Worker_presence_interface : Form
    {
        Worker_presence attendance = new Worker_presence();
        Worker job = new Worker();


        public Worker_presence_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            attendance.save();
        }

        private void Worker_presence_interface_Load(object sender, EventArgs e)
        {
            job.loadAsFK(txtworkerfk);
            attendance.Mytable_presence = GridView_presence;
            attendance.loadtableGridview_presence();

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            attendance.Id = int.Parse(txtid.Text);
        }

        private void txtdworkingday_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void txtworkerfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            attendance.Worker_fk=int.Parse(txtworkerfk.SelectedValue.ToString());   
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            attendance.delete();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            attendance.update();
            attendance.loadtableGridview_presence();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
           
        }

        private void txtintime_ValueChanged(object sender, EventArgs e)
        {
            attendance.in_time=Convert.ToDateTime(txtintime.Text);
         
        }

        private void txtworkingday_ValueChanged(object sender, EventArgs e)
        {
             attendance.in_time = Convert.ToDateTime(txtworkingday.Text);
        }

        private void GridView_presence_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = GridView_presence.Rows[rowbox].Cells["Id"].Value.ToString();
            txtworkingday.Text = GridView_presence.Rows[rowbox].Cells["Working_day"].Value.ToString();
            txtworkerfk.Text = GridView_presence.Rows[rowbox].Cells["Worker_fk"].Value.ToString();
            txtintime.Text = GridView_presence.Rows[rowbox].Cells["in_time"].Value.ToString();
            txtouttime.Text = GridView_presence.Rows[rowbox].Cells["out_time"].Value.ToString();
        }
    }
}
