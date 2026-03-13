using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Grifindo_programming_
{
    public partial class Login_interface : Form
    {
        public Login_interface()
        {
            InitializeComponent();
        }
        SqlConnection conn =new SqlConnection(@"Data Source=ISATH\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True"); 

        private void Dashboard_interface_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
              
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            txtusername.Clear();
            txtpassword.Clear();
            txtusername.Focus();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string username, user_password;

            username = txtusername.Text;
            user_password = txtpassword.Text;

            try
            {


                string querry = "select * from system_users where username='" + txtusername.Text + "' and password = '" + txtpassword.Text + "'";
                SqlDataAdapter sda = new SqlDataAdapter(querry, conn);

                DataTable dtable = new DataTable();
                sda.Fill(dtable);

                if (dtable.Rows.Count > 0)
                {
                    username = txtusername.Text;
                    user_password = txtpassword.Text;

                    guna2MessageDialog1.Caption = "Login";
                    guna2MessageDialog1.Text = "Login Successful!";
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Information;
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Style = Guna.UI2.WinForms.MessageDialogStyle.Light;

                    guna2MessageDialog1.Show();



                    // MessageBox.Show("Login Succesfully", "", MessageBoxButtons.OK);

                    //page that needeed to be loaded
                    menu form1 = new menu();
                    form1.Show();
                    this.Hide();
                }
                else
                {
                    // MessageBox.Show("invalid login details", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);





                    guna2MessageDialog1.Caption = "Login Failed";
                    guna2MessageDialog1.Text = "Invalid username or password!";
                    guna2MessageDialog1.Icon = Guna.UI2.WinForms.MessageDialogIcon.Error;
                    guna2MessageDialog1.Buttons = Guna.UI2.WinForms.MessageDialogButtons.OK;
                    guna2MessageDialog1.Style = Guna.UI2.WinForms.MessageDialogStyle.Light;

                    guna2MessageDialog1.Show();

                    txtusername.Clear();
                    txtpassword.Clear();
                    //to focus username
                    txtusername.Focus();
                }
            }
            catch
            {
                MessageBox.Show("Error");
            }
            finally
            {
                conn.Close();
            }

        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit(); 
            }

        }
    }
}
