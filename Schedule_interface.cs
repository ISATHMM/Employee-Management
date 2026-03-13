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
    public partial class Schedule_interface : Form
    {
        Schedule assaign = new Schedule();

        Worker worker_ = new Worker();
        public Schedule_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
           assaign.save();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int rowbox = e.RowIndex;
            txtid.Text = GridView_schedule.Rows[rowbox].Cells["Id"].Value.ToString();
            txtst.Text = GridView_schedule.Rows[rowbox].Cells["Start_time"].Value.ToString();
            txtet.Text = GridView_schedule.Rows[rowbox].Cells["End_time"].Value.ToString();
            txtdatetimeline.Text = GridView_schedule.Rows[rowbox].Cells["Date_timeline"].Value.ToString();
            txtworkerfk.Text = GridView_schedule.Rows[rowbox].Cells["worker_fk"].Value.ToString();
            txtdepartment.Text = GridView_schedule.Rows[rowbox].Cells["Department"].Value.ToString();

        }

        private void Schedule_interface_Load(object sender, EventArgs e)
        {
            worker_.loadAsFK(txtworkerfk);
            assaign.Mytable_schedule=GridView_schedule;
            assaign.loadtableGridviewschedule();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            assaign.Id = int.Parse(txtid.Text);
        }

        private void txtdatetimeline_TextChanged(object sender, EventArgs e)
        {
            assaign.Date_timeline = txtdatetimeline.Text;
        }

        private void txtsysemuserfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            assaign.worker_fk = int.Parse(txtworkerfk.SelectedValue.ToString());
        }

        private void txtst_ValueChanged(object sender, EventArgs e)
        {
            assaign.Start_time=Convert.ToDateTime(txtst.Text);  
        }

        private void txtet_ValueChanged(object sender, EventArgs e)
        {
            assaign.End_time = Convert.ToDateTime(txtet.Text);
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            assaign.delete();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            assaign.update();
            assaign.loadtableGridviewschedule();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtdepartment.Clear();
            txtdatetimeline.Clear();

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            assaign.Department = txtdepartment.Text;
        }
    }

    }

