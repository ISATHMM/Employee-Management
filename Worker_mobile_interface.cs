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
    public partial class Worker_mobile_interface : Form
    {
        Worker_mobile phone = new Worker_mobile();
        Worker job = new Worker();

        public Worker_mobile_interface()
        {
            InitializeComponent();
        }
        private void savebtn_Click(object sender, EventArgs e)
        {
            phone.save();
        }
        private void Worker_mobile_interface_Load(object sender, EventArgs e)
        {
            job.loadAsFK(txtworkerfk);
            phone.Mytable_mobile = GridView_mobile;
            phone.loadtableGridview_mobile();      
        }
        private void txtid_TextChanged(object sender, EventArgs e)
        {
            phone.Id = int.Parse(txtid.Text);
        }
        private void txtmobile_TextChanged(object sender, EventArgs e)
        {
            phone.Mobile = txtmobile.Text;
        }
        private void txtworkerfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            phone.Worker_fk=int.Parse(txtworkerfk.SelectedValue.ToString());    
        }
        private void deletebtn_Click(object sender, EventArgs e)
        {
            phone.delete();
        }
        private void updatebtn_Click(object sender, EventArgs e)
        {
            phone.update();
            phone.loadtableGridview_mobile();
        }
        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtmobile.Clear();
        }
        private void GridView_mobile_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = GridView_mobile.Rows[rowbox].Cells["Id"].Value.ToString();
            txtmobile.Text = GridView_mobile.Rows[rowbox].Cells["Mobile"].Value.ToString();
            txtworkerfk.Text = GridView_mobile.Rows[rowbox].Cells["Worker_fk"].Value.ToString();   
        }

        private void GridView_mobile_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
