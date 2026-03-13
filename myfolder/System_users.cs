 using Grifindo_programming_.COMMAN__WORKING_CODES;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

//step 1 needs to include  the  include the namespace of inser_delete
namespace Grifindo_programming_.myfolder
{

    //step 2 - inharit insert_delete
    internal class System_users : INSERT_DELETE
    {

        // id name capital issue not to(only public )


        public int Id { get; set; }
        public string Name { get; set; }

        public string Username { get; set; }
        public string Password { get; set; }
        public DataGridView Mytable_system_users { get; set; }   


        // public means outside of clss can access
        // void means save nothing return anything
        // save name is choice but related to the purpose
        // function head =  public void save()
        //function body = string sql =$""insert into system_users (su_name,username,password) values ('{Name}','{Username}','{Password}')";savedata(sql);
        // $= identify to c# coding

        public void save()
        {
            string sql = $"insert into system_users (su_name,username,password) values ('{Name}','{Username}','{Password}')";
            if (savedata(sql))
            {
                loadtableGridview_system_users();
            }


        }

        public void update()
        {
            string sql = $"update system_users set su_name  = '{Name}',username='{Username}',password= '{Password}' where su_id= '{Id}'";
            if (updatedata(sql))
            {
                loadtableGridview_system_users();
            }

        }

        public void delete()
        {
            string sql = $"delete from  system_users where su_id  = '{Id}'";
            if (deletedata(sql))
            {
                loadtableGridview_system_users();
            }

        }
        public void loadtableGridview_system_users()
        {
            string sql = "select su_id as id ,su_name as Name ,username as Username,password as Password from system_users";
            loadDataInGridView(sql, Mytable_system_users);
        }

        public void loadAsFK(ComboBox comboBox)
        {
            string sql = "select * from system_users";
            loadFKInComboBox(sql, comboBox, "su_name", "su_id");

        }

    }
}
