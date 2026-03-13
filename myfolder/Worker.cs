using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Worker:INSERT_DELETE
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public float Monthly_salary { get; set; }
        public float overtime_rate_for_hour { get; set; }
        public float allowance { get; set; }
        public int System_user_fk { get; set; }

        public DataGridView Mytable_worker { get; set; }
        public void save()
        {
            string sql = $"insert into worker (w_name,w_address,monthly_salary,overtime_rate,allowance,system_users_fk) values ('{Name}','{Address}','{Monthly_salary}','{overtime_rate_for_hour}','{allowance}','{System_user_fk}')";

            if (savedata(sql))
            {
                loadtableGridview_worker();
            }
        }
        public void update()
        {
            string sql = $"update worker set w_name = '{Name}',w_address = '{Address}',monthly_salary='{Monthly_salary}',overtime_rate='{overtime_rate_for_hour}',allowance='{allowance}',system_users_fk='{System_user_fk}' " +
                $"where w_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridview_worker();
            }
        }

        public void delete()
        {
            string sql = $"delete from  worker   where w_id= '{Id}'";

           if (deletedata(sql))
            {
                loadtableGridview_worker();
            }

        }
        public void loadtableGridview_worker()
        {
            string sql = " select w_id as Id, w_name as Name, w_address as Address, monthly_salary as Monthly_salary,overtime_rate as overtime_rate_for_hour,allowance as allowance ,system_users_fk as System_user_fk from worker";
            loadDataInGridView(sql, Mytable_worker);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from worker";
            loadFKInComboBox(sql, comboBox, "w_name", "w_id");

        }
    }
}
