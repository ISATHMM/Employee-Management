using Grifindo_programming_.myfolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_
{
    public partial class menu : Form
    {
        
        public menu()
        {
            InitializeComponent();

        }
        public void loadform(object Form)
        {
            if (this.panel4.Controls.Count > 0)
                this.panel4.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock =DockStyle.Fill;
            this.panel4.Controls.Add(f);
            this.panel4.Tag = f;
            f.Show();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            loadform(new Count_of_leave_interface());

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            loadform(new System_users_interface());

        }

        private void button11_Click(object sender, EventArgs e)
        {
            loadform(new Structure_interface());

        }

        private void button10_Click(object sender, EventArgs e)
        {
            loadform(new Report_interface());

        }

        private void button9_Click(object sender, EventArgs e)
        {
            loadform(new Worker_Salary_interface());

        }

        private void button8_Click(object sender, EventArgs e)
        {
           loadform(new Schedule_interface());

        }

        private void button7_Click(object sender, EventArgs e)
        {
            loadform(new Holiday_interface());

        }

        private void button5_Click(object sender, EventArgs e)
        {
            loadform(new Leave_propose_interface());

        }

        private void button4_Click(object sender, EventArgs e)
        {
           loadform(new Worker_presence_interface());

        }

        private void button3_Click(object sender, EventArgs e)
        {
            loadform(new Worker_mobile_interface());

        }

        private void button2_Click(object sender, EventArgs e)
        {
            loadform(new Worker_interface());
        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void menu_Load(object sender, EventArgs e)
        {
             
        }

        private void button13_Click(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {



            // form name than intha login inetraface um menu(dashboard) um//

            Login_interface frm = new Login_interface();
            menu home = new menu();



            DialogResult result = MessageBox.Show("Do you want to Log out?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            {
                if (result == DialogResult.Yes)
                {
                    frm.Show();
                    this.Close();

                }

                else
                {
                    
                    this.Show();
                }

            }

        }
    }
}
