using Grifindo_programming_.myfolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_
{
    public partial class System_users_interface : Form
    {
        System_users admin = new System_users();
       // SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-3MS0HA3\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True");
        SqlConnection conn = new SqlConnection(@"Data Source=ISATH\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True");


        public System_users_interface()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
            admin.Id = int.Parse(txtid.Text);
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
             

            //admin.save();
             //step 1 create query
            string sql = $"insert into system_users (su_name,username,password) values ('{txtname.Text}','{txtusername.Text}','{txtpassword.Text}')";


            //step 2 make connection with database
            //SqlConnection conn = new SqlConnection(@"Data Source=DESKTOP-3MS0HA3\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True");
            SqlConnection conn = new SqlConnection(@"Data Source=ISATH\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True");


            conn.Open();

            // step 3 create command
            SqlCommand cmd = new SqlCommand(sql, conn);

            // step 4 execute command
            int affectedRows = cmd.ExecuteNonQuery();
            conn.Close();

            // step 5 check is data save or not

            if (affectedRows > 0)
            {
                MessageBox.Show("Data Save Succesfully");
                loadtablefunction();
            }
            else
            {
                MessageBox.Show("Contact With your IT departmenr");
            }
        } 

        private void System_users_interface_Load(object sender, EventArgs e)
        {
            loadtablefunction();
            admin.Mytable_system_users = loadtable;
            admin.loadtableGridview_system_users();

        }
        private void loadtablefunction()
        {
           //  admin.loadtableGridview_system_users();


            string sql = "select su_id as id ,su_name as Name ,username as Username,password as Password from system_users";
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            loadtable.DataSource = dt;
        }


        private void loadtable_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = loadtable.Rows[rowbox].Cells["id"].Value.ToString();
            txtname.Text = loadtable.Rows[rowbox].Cells["Name"].Value.ToString();
            txtusername.Text = loadtable.Rows[rowbox].Cells["Username"].Value.ToString();
            txtpassword.Text = loadtable.Rows[rowbox].Cells["Password"].Value.ToString();
        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
             //admin.update();
          // admin.loadtableGridview_system_users();

            if (MessageBox.Show("Do you want to update ?", "update confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                string sql = $"update system_users set su_name  = '{txtname.Text}',username='{txtusername.Text}',password= '{txtpassword.Text}' where su_id= '{txtid.Text}'";


                conn.Open();


                SqlCommand cmd = new SqlCommand(sql, conn);

                int affectedRows = cmd.ExecuteNonQuery();
                conn.Close();


                if (affectedRows > 0)
                {
                    MessageBox.Show("Data update Succesfully");
                    loadtablefunction();
                }
                else
                {
                    MessageBox.Show("Contact With your IT departmenr");
                }
            }


        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            
        // admin.delete();

            if (MessageBox.Show("Do you want to delete ?", "delete confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                string sql = $"delete from  system_users where su_id  = '{txtid.Text}'";

                conn.Open();


                SqlCommand cmd = new SqlCommand(sql, conn);

                int affectedRows = cmd.ExecuteNonQuery();
                conn.Close();


                if (affectedRows > 0)
                {
                    MessageBox.Show("Data delete Succesfully");
                    loadtablefunction();
                }
                else
                {
                    MessageBox.Show("Contact With your IT departmenr");
                }
            }
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            txtid.Clear();
            txtname.Clear();
            txtusername.Clear();
            txtpassword.Clear();

        }

        private void txtpassword_TextChanged(object sender, EventArgs e)
        {
            admin.Password=txtpassword.Text;    
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {
            admin.Name=txtname.Text;
        }

        private void txtusername_TextChanged(object sender, EventArgs e)
        {
            admin.Username=txtusername.Text;    
        }
    }
}
