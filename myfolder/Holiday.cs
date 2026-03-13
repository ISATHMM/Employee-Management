 using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Holiday : INSERT_DELETE
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public DateTime H_day { get; set; }
        public int System_user_fk { get; set; }


        public DataGridView Mytableholiday { get; set; }

        public void save()
        {
            string sql = $"insert into holiday (h_name,h_date,system_users_fk) values ('{Name}','{H_day}','{System_user_fk}')";
            if (savedata(sql))
            {
                loadtableGWholiday();
            }
        }
        public void  update()
        {
            string sql = $"update holiday set h_name  = '{Name}',h_date='{H_day}' ,system_users_fk='{System_user_fk}'where h_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGWholiday();
            }

        }

        public void delete()
        {
            string sql = $"delete from  holiday where  h_id= '{Id}'";
            if (deletedata(sql))
            {
                loadtableGWholiday();
            }

        }
        public void loadtableGWholiday()
        {
            string sql = "select h_id as id ,h_name as Name,h_date as  H_day,system_users_fk as  System_user_fk  from holiday";
            loadDataInGridView(sql, Mytableholiday);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from holiday";
            loadFKInComboBox(sql, comboBox, "h_name", "h_id");

        }
    }
}
