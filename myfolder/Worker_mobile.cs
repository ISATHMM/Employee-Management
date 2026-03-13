using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Worker_mobile:INSERT_DELETE
    {
        public int Id { get; set; }
        public string Mobile { get; set; }
        public int Worker_fk { get; set; }
        public DataGridView Mytable_mobile { get; set; }

        public void save()
        {
            string sql = $"insert into worker_mobile (w_mobile,worker_fk) values ('{Mobile}','{Worker_fk}')";

            if (savedata(sql))
            {
                loadtableGridview_mobile();
            }
        }
        public void update()
        {
            string sql = $"update worker_mobile set w_mobile  = '{Mobile}',worker_fk = '{Worker_fk}' where w_m_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridview_mobile();
            }
        }
        public void delete()
        {
            string sql = $"delete from  worker_mobile   where w_m_id= '{Id}'";
           if (deletedata(sql))
            {
                loadtableGridview_mobile();
            }

        }
        public void loadtableGridview_mobile()
        {
            string sql = " select w_m_id as Id, w_mobile as  Mobile, worker_fk as  Worker_fk from  worker_mobile";
            loadDataInGridView(sql, Mytable_mobile);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from w_mobile";
            loadFKInComboBox(sql, comboBox, "w_mobile", "w_m_id");

        }
    }
}
