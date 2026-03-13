using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Grifindo_programming_.myfolder
{
    internal class Worker_presence:INSERT_DELETE
    {
        public int Id { get; set; }
        public DateTime Working_day { get; set; }
        public int Worker_fk { get; set; }
        public DateTime in_time { get; set; }
        public DateTime out_time { get; set; }


        public DataGridView Mytable_presence { get; set; }


        public void save()
        {
            string sql = $"insert into worker_presence (working_day,worker_fk,in_time,out_time) values ('{Working_day}','{Worker_fk}','{in_time}','{out_time}')";

            if (savedata(sql))
            {
                loadtableGridview_presence();
            }
        }
        public void update()
        {
            string sql = $"update worker_presence set working_day  = '{Working_day}',worker_fk = '{Worker_fk}',in_time = '{in_time}',out_time = '{out_time}' where wp_id= '{Id}'";
           if ( updatedata(sql))
            {
                loadtableGridview_presence();
            }
        }
        public void delete()
        {
            string sql = $"delete from  worker_presence   where wp_id= '{Id}'";
            if (deletedata(sql))
            {
                loadtableGridview_presence();
            }

        }
        public void loadtableGridview_presence()
        {
            string sql = " select wp_id as Id, working_day as  Working_day,in_time as in_time ,out_time as out_time ,  worker_fk as  Worker_fk from  worker_presence";
            loadDataInGridView(sql, Mytable_presence);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from worker_presence";
            loadFKInComboBox(sql, comboBox, "working_day", "wp_id");

        }
    }
}
