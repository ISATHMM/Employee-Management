using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Structure:INSERT_DELETE
    {
        public int Id { get; set; } 
        public string Date_range { get; set; } 
        public DateTime Start_date { get; set; }
        public DateTime End_date { get; set; }   
        public int System_user_fk { get; set; }

        public DataGridView Mytable_structure { get; set; }

        public void save()
        {
            string sql = $"insert into structure (data_range,start_date,end_date,system_users_fk) values ('{Date_range}','{Start_date}','{End_date}','{System_user_fk}')";

            if (savedata(sql))
            {
                loadtableGridview_structure();
            }
        }
        public void update()
        {
            string sql = $"update structure set data_range  = '{Date_range}',start_date = '{Start_date}', end_date = '{End_date}',system_users_fk='{System_user_fk}'   where s_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridview_structure();
            }
        }

        public void delete()
        {
            string sql = $"delete from  structure   where s_id= '{Id}'";

           if (deletedata(sql))
            {
                loadtableGridview_structure();
            }

        }
        public void loadtableGridview_structure()
        {
            string sql = "select s_id as Id, data_range as  Date_range, start_date as  Start_date, end_date as  End_date, system_users_fk as  System_user_fk from  structure";
            loadDataInGridView(sql, Mytable_structure);

        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from structure";
            loadFKInComboBox(sql, comboBox, "data_range", "s_id");

        }
    }
}
