using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using System.Xml.Linq;
using System.Windows.Forms;

namespace Grifindo_programming_.myfolder
{
    internal class Count_of_leave: INSERT_DELETE
    {
        public  int Id { get; set; }    
        public DateTime Monthly_leaves { get; set; }
        public int Worker_fk { get; set; }

        public DataGridView Mytable_count_of_leaves { get; set; }

        public void save()
        {
            string sql = $"insert into count_of_leave (monthly_leaves,worker_fk) values ('{Monthly_leaves}','{Worker_fk}')";
            if (savedata(sql))
            {
                loadtableGridview_countofleave();
            }
        }
        public void update()
        {
            string sql = $"update count_of_leave set monthly_leaves  = '{Monthly_leaves}',worker_fk='{Worker_fk}' where col_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridview_countofleave();
            }
        }

        public void delete()
        {
            string sql = $"delete from  count_of_leave  where col_id= '{Id}'";
            if (deletedata(sql))
            {
                loadtableGridview_countofleave();
            }
        }
        public void loadtableGridview_countofleave()
        {
            string sql = "select col_id as id ,monthly_leaves as Monthly_leaves ,worker_fk as Worker_fk from count_of_leave";
            loadDataInGridView(sql, Mytable_count_of_leaves);

        }

        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from count_of_leave";
            loadFKInComboBox(sql, comboBox, "monthly_leaves", "col_id");
        }

    }
}
