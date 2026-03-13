using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Grifindo_programming_.COMMAN__WORKING_CODES
{
    internal class INSERT_DELETE
    {

        SqlConnection conn = new SqlConnection(@"Data Source=ISATH\ESOFT;Initial Catalog=Grifindo_db;Integrated Security=True");

        protected bool savedata(string sql)
        {
            bool isath = false;
            try
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(sql, conn);

                int affectedRows = cmd.ExecuteNonQuery();


                if (affectedRows > 0)
                {
                    MessageBox.Show("Data Save Succesfully");
                    isath = true;
                }
                else
                {
                    MessageBox.Show("Contact With your IT departmenr");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isath;


        }
        protected bool updatedata(string sql)
        {
            bool isath=false;

            try
            {
                if (MessageBox.Show("Do you want to update ?", "update confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {


                    conn.Open();


                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int affectedRows = cmd.ExecuteNonQuery();
                    


                    if (affectedRows > 0)
                    {
                        MessageBox.Show("Data update Succesfully");
                        isath = true;
                    }
                    else
                    {
                        MessageBox.Show("Contact With your IT departmenr");
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return !isath;

        }

        protected bool deletedata(string sql)
        {
            bool isath = false;

            try
            {


                if (MessageBox.Show("Do you want to delete ?", "delete confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {

                    conn.Open();


                    SqlCommand cmd = new SqlCommand(sql, conn);

                    int affectedRows = cmd.ExecuteNonQuery();



                    if (affectedRows > 0)
                    {
                        MessageBox.Show("Data delete Succesfully");
                        isath = true;
                    }
                    else
                    {
                        MessageBox.Show("Contact With your IT departmenr");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
            finally
            {
                conn.Close();
            }

            return isath;
        } 
        public void loadDataInGridView(string sql, DataGridView loadtable)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            loadtable.DataSource = dt;
        }

        public DataTable getDataFromDB(string sql)  // slarkku data fetch panrathu
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        protected void loadFKInComboBox(string sql, ComboBox comboBox, 
            string displayColumnName , string idColumnName)
        {
            SqlDataAdapter da = new SqlDataAdapter(sql, conn);
            DataTable dt = new DataTable();
            da.Fill(dt);
            comboBox.DisplayMember = displayColumnName;
            comboBox.ValueMember = idColumnName;
            comboBox.DataSource = dt;
        }
    }
}
