using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Worker_salary: INSERT_DELETE
    {
        public int Id { get; set; }
        public float Base_pay { get; set; }
        public float No_pay { get; set; }
        public int No_pay_leaves { get; set; }
        public string Overtime_hour { get; set; }
        public float overtime_payment { get; set; }
        public float allowance { get; set; }
        public float overtime_rate { get; set; }
        public string tax_rate  { get; set; }
        public DateTime pay_date  { get; set; }
        public int worker_fk { get; set; }
        public float tax_value { get; set; }
        public float Gross_salary { get; set; }
        public DataGridView Mytable_worker_salary { get; set; }

       public void save()
        {
            string sql = $"insert into worker_salary (base_payment,no_pay,no_pay_leaves,overtime_hour,overtime_payment,allowance,overtime_rate,tax_rate,tax_value,pay_date,gross_salary,worker_fk)  values ('{Base_pay}','{No_pay}','{No_pay_leaves}','{Overtime_hour}','{overtime_payment}','{allowance}','{overtime_rate}','{tax_rate}','{tax_value}','{pay_date}','{Gross_salary}','{worker_fk}')";
            if (savedata(sql))
            {
                loadtableGridview_worker_salary();
            }
        }
        //public void update()
        //{
        //    string sql = $"update worker_salary set base_payment  = '{Base_pay}', no_pay  = '{No_pay}', no_pay_leaves  = '{No_pay_leaves}', overtime_hour  = '{Overtime_hour}', overtime_payment  = '{overtime_payment}', allowance  = '{allowance}', overtime_rate  = '{overtime_rate}', tax_rate  = '{tax_rate }', tax_value  = '{tax_value}',pay_date ='{pay_date}',gross_salary ='{Gross_salary}',worker_fk='{worker_fk}' where p_id= '{Id}'";
        //    if (updatedata(sql))
        //    {
        //        loadtableGridview_worker_salary();
        //    }

        //}

        public void delete()
        {
            string sql = $"delete from  worker_salary  where p_id= '{Id}'";
            if (deletedata(sql))
            {
                    loadtableGridview_worker_salary();
            }
        }
        public void loadtableGridview_worker_salary()
        {
            string sql = "select p_id as id ,base_payment as Base_pay ,no_pay as No_pay,no_pay_leaves as No_pay_leaves,overtime_hour as Overtime_hour ,overtime_payment as overtime_payment ,allowance as allowance ,overtime_rate as overtime_rate  ,tax_rate as tax_rate  ,tax_value as tax_value  ,pay_date as pay_date,gross_salary as Gross_salary,worker_fk as worker_fk  from worker_salary";
            loadDataInGridView(sql, Mytable_worker_salary);

        }

        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from worker_salary";
            loadFKInComboBox(sql, comboBox, "base_payment", "p_id");

        }

    }
}
