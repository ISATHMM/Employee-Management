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
using Grifindo_programming_.myfolder;

namespace Grifindo_programming_
{
    public partial class Holiday_interface : Form
    {

        System_users admin = new System_users();
        Holiday leave =new Holiday();

        public Holiday_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            leave.save();
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            leave.Name = txtname.Text;
        }

        private void Holiday_interface_Load(object sender, EventArgs e)
        {
            admin.loadAsFK(txtsystemuserfk);
            leave.Mytableholiday = loadGridViewholiday;
            leave.loadtableGWholiday();


        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            leave.Id = int.Parse(txtid.Text);
        }

        private void txtholiday_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtholiday_ValueChanged(object sender, EventArgs e)
        {
            leave.H_day = Convert.ToDateTime(txtholiday.Text);
        }

        private void txtsystemuserfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            leave.System_user_fk = int.Parse(txtsystemuserfk.SelectedValue.ToString());
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            leave.update();
            leave.loadtableGWholiday();
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            leave.delete();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            // clear button inga create pannuvom better 
            txtid.Clear(); 
            txtname.Clear();
        }

        private void loadGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void loadGridViewholiday_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int rowbox = e.RowIndex;
            txtid.Text = loadGridViewholiday.Rows[rowbox].Cells["Id"].Value.ToString();
            txtname.Text = loadGridViewholiday.Rows[rowbox].Cells["Name"].Value.ToString();
            txtholiday.Text = loadGridViewholiday.Rows[rowbox].Cells["H_day"].Value.ToString();
            txtsystemuserfk.Text = loadGridViewholiday.Rows[rowbox].Cells["System_user_fk"].Value.ToString();

        }
    }
}
