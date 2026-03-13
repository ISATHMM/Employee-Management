 using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Report :INSERT_DELETE
    {
        public int Id { get; set; } 
        public int Report_year { get; set; } 
        public string Report_data { get; set; }
        public int Payment_fk { get; set; }
        public DataGridView Mytable_report { get; set; }

        public void save()
        {
            string sql = $"insert into report (report_year,report,payment_fk) values ('{Report_year}','{Report_data}','{Payment_fk}')";

            if (savedata(sql))
            {
                loadtableGridview_report();
            }
        }
        public void update()
        {
            string sql = $"update report set report_year  = '{Report_year}',report = '{Report_data}', payment_fk = '{Payment_fk}'   where r_id= '{Id}'";
           if (updatedata(sql))
            {
                loadtableGridview_report();
            }
        }

        public void delete()
        {
            string sql = $"delete from  report  where r_id= '{Id}'";
           if ( deletedata(sql))
            {
                loadtableGridview_report();
            }

        }
        public void loadtableGridview_report()
        {
            string sql = "select r_id as  Id,report_year as  Report_year,report as Report_data,payment_fk as  Payment_fk from  report";
            loadDataInGridView(sql, Mytable_report);
        }
        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from report";
            loadFKInComboBox(sql, comboBox, "report", "r_id");

        }
    }
}
