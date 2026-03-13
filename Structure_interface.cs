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
    public partial class Structure_interface : Form
    {
        Structure setting = new Structure();
        System_users admin = new System_users();
        public Structure_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
         setting.save();
        }

        private void Structure_interface_Load(object sender, EventArgs e)
        {
            admin.loadAsFK(txtsystemuserfk);
            setting.Mytable_structure = GridViewstructure;
            setting.loadtableGridview_structure();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            setting.Id=int.Parse(txtid.Text);   
        }

        private void txtdaterange_TextChanged(object sender, EventArgs e)
        {
            setting.Date_range = txtdaterange.Text;
        }

        private void txtstartdate_ValueChanged(object sender, EventArgs e)
        {
            setting.Start_date=Convert.ToDateTime(txtstartdate.Text);   
        }

        private void txtenddate_ValueChanged(object sender, EventArgs e)
        {
            setting.End_date = Convert.ToDateTime(txtenddate.Text);
        }

        private void txtsysemuserfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            setting.System_user_fk=int.Parse(txtsystemuserfk.SelectedValue.ToString());  
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            setting.delete();   
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            setting.update();
            setting.loadtableGridview_structure();
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtdaterange.Clear();
        }

        private void GridViewstructure_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = GridViewstructure.Rows[rowbox].Cells["Id"].Value.ToString();
            txtdaterange.Text = GridViewstructure.Rows[rowbox].Cells["Date_range"].Value.ToString();
            txtstartdate.Text = GridViewstructure.Rows[rowbox].Cells["Start_date"].Value.ToString();
            txtenddate.Text = GridViewstructure.Rows[rowbox].Cells["End_date"].Value.ToString();
            txtsystemuserfk.Text = GridViewstructure.Rows[rowbox].Cells["System_user_fk"].Value.ToString();


        }
    }
}
