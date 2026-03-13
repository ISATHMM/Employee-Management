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
    public partial class Report_interface : Form
    {
        Report details = new Report();
        Worker_salary salary = new Worker_salary();
        public Report_interface()
        {
            InitializeComponent();
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            details.save();
        }

        private void Report_interface_Load(object sender, EventArgs e)
        {
            salary.loadAsFK(txtpaymentfk);
            details.Mytable_report = GridView_report;
            details.loadtableGridview_report();
        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            details.Id=int.Parse(txtid.Text);   
        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            details.delete();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            details.update();
            details.loadtableGridview_report();        
        }

        private void txtreportyear_TextChanged(object sender, EventArgs e)
        {
            try
            {
                details.Report_year = int.Parse(txtreportyear.Text);
            }catch(Exception EX)
            {
                txtreportyear.Text = "0";
            }
        }

        private void txtreport_TextChanged(object sender, EventArgs e)
        {
            details.Report_data = txtreport.Text;
        }

        private void txtpaymentfk_SelectedIndexChanged(object sender, EventArgs e)
        {
            details.Payment_fk=int.Parse(txtpaymentfk.SelectedValue.ToString());    
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtreportyear.Clear();
            txtreport.Clear();
        }

        private void GridView_report_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            int rowbox = e.RowIndex;
            txtid.Text = GridView_report.Rows[rowbox].Cells["Id"].Value.ToString();
            txtreportyear.Text = GridView_report.Rows[rowbox].Cells["Report_year"].Value.ToString();
            txtreport.Text = GridView_report.Rows[rowbox].Cells["Report_data"].Value.ToString();
            txtpaymentfk.Text = GridView_report.Rows[rowbox].Cells["Payment_fk"].Value.ToString();
        }

        private void GridView_report_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
