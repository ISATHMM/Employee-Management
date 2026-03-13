using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Grifindo_programming_.myfolder
{
    internal class Leave_propose : INSERT_DELETE
    {
        public int Id { get; set; } 
        public DateTime Leave_date { get; set; }
       
        public string Purpose { get; set; }

        public int Worker_fk { get; set; }


        public DataGridView Mytable_leave_propose { get; set; }

        public void save()
        {
            string sql = $"insert into leave_propose (worker_fk,l_date,purpose) values ('{Worker_fk}','{Leave_date}','{Purpose}')";

            if (savedata(sql))
            {
                loadtableGridviewleave_propose();
            }
        }
        public void update()
        {
            string sql = $"update leave_propose set worker_fk  = '{Worker_fk}',l_date = '{Leave_date}',purpose = '{Purpose}'    where l_p_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridviewleave_propose();
            }
        }

        public void delete()
        {
            string sql = $"delete from  leave_propose where  l_p_id= '{Id}'";
            if (deletedata(sql))
            {
                loadtableGridviewleave_propose();
            }

        }
        public void loadtableGridviewleave_propose()
        {
            string sql = "select l_p_id as  Id,worker_fk as Worker_fk,l_date as Leave_date,purpose as  Purpose from  leave_propose";
            loadDataInGridView(sql, Mytable_leave_propose);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from leave_propose";
            loadFKInComboBox(sql, comboBox, "l_date", "l_p_id");

        }
    }
}

