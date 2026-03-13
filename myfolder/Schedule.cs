using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Schedule:INSERT_DELETE
    {
        public int Id { get; set; } 
        public DateTime Start_time { get; set; }
        public DateTime End_time { get; set; }
        public string Date_timeline { get; set; }
        public int worker_fk { get; set; }
        public string Department { get; set; }  
        public DataGridView Mytable_schedule { get; set; }

        public void save()
        {
            string sql = $"insert into schedule (data_timeline,start_time,end_time,worker_fk,department) values ('{Date_timeline}','{Start_time}','{End_time}','{worker_fk}','{Department}')";

            if (savedata(sql))
            {
                loadtableGridviewschedule();
            }
        }
        public void update()
        {
            string sql = $"update schedule set data_timeline  = '{Date_timeline}',start_time = '{Start_time}', end_time = '{End_time}',worker_fk='{worker_fk}',department='{Department}'   where sh_id= '{Id}'";
           if  (updatedata(sql))
            {
                loadtableGridviewschedule();
            }
        }

        public void delete()
        {
            string sql = $"delete from  schedule  where sh_id= '{Id}'";
         
            if (deletedata(sql))
            {
                loadtableGridviewschedule();
            }
        }
        public void loadtableGridviewschedule()
        {
            string sql = " select sh_id as Id, data_timeline as  Date_timeline, start_time as  Start_time, end_time as  End_time, worker_fk as  worker_fk,department as  Department from  schedule";
            loadDataInGridView(sql, Mytable_schedule);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from schedule";
            loadFKInComboBox(sql, comboBox, "department", "sh_id");
        }
    }
}
