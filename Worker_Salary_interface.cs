using Grifindo_programming_.COMMAN__WORKING_CODES;
using Grifindo_programming_.myfolder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Grifindo_programming_
{
    public partial class Worker_Salary_interface : Form
    {
          Worker_salary salary = new Worker_salary();
          Worker worker_ = new Worker();

      

        public Worker_Salary_interface()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void findBtn_Click(object sender, EventArgs e)
        {
            //INSERT_DELETE executeQuery = new INSERT_DELETE();
            //string sql = $"select w.w_id , w.w_name, w.monthly_salary,w.allowance,w.overtime_rate,w.w_address," +
            //    $"( select SUM(DATEDIFF(HOUR,wp.in_time, wp.out_time)) from worker_presence wp  where wp.worker_fk = w.w_id and wp.working_day between '{findStartDate.Text}' and '{findEndDate.Text}') as actualWorkingHours," +
            //    $"( select COUNT(*) from worker_presence wp  where wp .worker_fk = w.w_id and wp.working_day between '{findStartDate.Text}' and '{findEndDate.Text}'  )* 9 as monthluworkinghour," +
            //    $"(select data_timeline  from schedule  where schedule.worker_fk=w.w_id ) as assaign_date," +
            //    $"(select count (*) from holiday holi where holi.h_date between '{findStartDate.Text}' and '{findEndDate.Text}'  ) as holiday_leaves," +
            //    $"(select count (*) from count_of_leave col where col.monthly_leaves between '{findStartDate.Text}' and '{findEndDate.Text}'  ) as annual_leave," +
            //    $"(select count (*) from leave_propose lp where lp.l_date between '{findStartDate.Text}' and '{findEndDate.Text}'  ) as no_pay_leave," +
            //    $"( select COUNT(*) from worker_presence wp  where wp.worker_fk = w.w_id and wp.working_day between '{findStartDate.Text}' and '{findEndDate.Text}'  ) as actualWorkingDays " +
            //    $"from worker" +
            //    $" w where w.w_id = {findEmployeeIDBox.Text}";
 
            //DataTable dt = executeQuery.getDataFromDB(sql);
            //if (dt.Rows.Count > 0)
            //{
            //    string employeeName = dt.Rows[0]["w_name"].ToString();
            //    label_name.Text = employeeName;

            //    string employeeid = dt.Rows[0]["w_id"].ToString();
            //    label_id.Text = employeeid;
            //    txtworkerfk.Text = employeeid;

            //    string empaddress = dt.Rows[0]["w_address"].ToString();
            //    label_address.Text = empaddress;

            //    string actualworkdays = dt.Rows[0]["actualWorkingDays"].ToString();
            //    label_awd.Text = actualworkdays;

            //    string holiday = dt.Rows[0]["holiday_leaves"].ToString();
            //    label_holiday.Text = holiday;

            //    string annualleave = dt.Rows[0]["annual_leave"].ToString();
            //    label_monthly_leave.Text = annualleave;

            //    string nopayleave = dt.Rows[0]["no_pay_leave"].ToString();
            //    label_nopayleaves.Text = nopayleave;
            //    txtnopayleaves.Text = nopayleave;

            //    string monthcount = dt.Rows[0]["assaign_date"].ToString();
            //    label_monthcount.Text = monthcount;

            //    string monthsalary = dt.Rows[0]["monthly_salary"].ToString();
            //    label_month_salary.Text = monthsalary;

            //    string allowance = dt.Rows[0]["allowance"].ToString();
            //    label_allowance.Text = allowance;
            //    txt_allowance.Text = allowance;

            //    string otrate = dt.Rows[0]["overtime_rate"].ToString();
            //    label_overtime_rate.Text = otrate;
            //    txtotrate.Text = otrate;

            //    string totalworkhours = dt.Rows[0]["actualWorkingHours"].ToString();
            //    label_twh.Text = totalworkhours;

            //    string actualworkhour = dt.Rows[0]["monthluworkinghour"].ToString();
            //    label_awh.Text = actualworkhour;

            //    double month_count, actual_workdays, no_pay_leave, annual_leave, assigned_work_days_per_month,
            //           holi_day, weekend, total_work_hours, actual_work_hour, overtime, no_pay_salary, salry, ot_rate,
            //           overtime_pay, base_salary, allo_wance, tax, tax_value, gross_salary;

            //    allo_wance = int.Parse(txt_allowance.Text);
            //    ot_rate = int.Parse(txtotrate.Text);
            //    salry = int.Parse(label_month_salary.Text);
            //    total_work_hours = int.Parse(label_twh.Text);
            //    actual_work_hour = int.Parse(label_awh.Text);
            //    holi_day = int.Parse(label_holiday.Text);
            //    annual_leave = int.Parse(label_monthly_leave.Text);
            //    no_pay_leave = int.Parse(label_nopayleaves.Text);
            //    actual_workdays = int.Parse(label_awd.Text);
            //    month_count = int.Parse(label_monthcount.Text);

            //    //assigned work day calculate
            //    assigned_work_days_per_month = annual_leave + no_pay_leave + actual_workdays;
            //    label_permonthworkassaign.Text = assigned_work_days_per_month.ToString();

            //    //weekend calculate
            //    weekend = month_count - (assigned_work_days_per_month + holi_day);
            //    label_weekend.Text = weekend.ToString();

            //    //overtime
            //    overtime = total_work_hours - actual_work_hour;
            //    label_othr.Text = overtime.ToString();
            //    txt_othr.Text = overtime.ToString();

            //    //overtime_pay 
            //    overtime_pay = overtime * ot_rate;
            //    txtothrpay.Text = overtime_pay.ToString();

            //    //nopaysalary
            //    no_pay_salary = (salry / assigned_work_days_per_month) * no_pay_leave;
            //    txtnopay.Text = no_pay_salary.ToString();

            //    //basesalary
            //    base_salary = salry + overtime_pay + allo_wance;
            //    txtbasepayment.Text = base_salary.ToString();

            //    //tax
            //    tax = 5;
            //    label_tax_rate.Text = tax.ToString();
            //    txttaxrate.Text = tax.ToString();

            //    //taxvaluegross_salary
            //    tax_value = (salry * tax) / 100;
            //    txttaxvalue.Text = tax_value.ToString();

            //    //gross_salary
            //    gross_salary = base_salary - (no_pay_salary + tax_value);
            //    txtgrosssalary.Text = gross_salary.ToString();
            //}
            //else
            //{
            //    MessageBox.Show("Invalid Employee ID");
            //}



            // method 1

            INSERT_DELETE executeQuery = new INSERT_DELETE();

            string sql = $@"
            WITH PresenceData AS (
                SELECT 
                    wp.worker_fk,
                    COUNT(*) AS total_days_present,
                    SUM(DATEDIFF(HOUR, wp.in_time, wp.out_time)) AS total_hours
                FROM worker_presence wp
                WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
                GROUP BY wp.worker_fk
            ),
             ExpectedWorkHours AS (
                SELECT 
                    wp.worker_fk,
                    COUNT(*)  AS standard_hours
                FROM worker_presence wp
                WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
                GROUP BY wp.worker_fk
            ),


            HolidayCount AS (
                SELECT COUNT(*) AS holiday_total
                FROM holiday
                WHERE h_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            ),
            LeaveCounts AS (
                SELECT
                    (SELECT COUNT(*) FROM count_of_leave WHERE monthly_leaves BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS annual_leave_total,
                    (SELECT COUNT(*) FROM leave_propose WHERE l_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS unpaid_leave_total
            ),
            ScheduleDays AS (
                SELECT 
                    worker_fk,
                    MAX(data_timeline) AS scheduled_days
                FROM schedule
                GROUP BY worker_fk
            )
            SELECT 
                w.w_id AS WorkerID,
                w.w_name AS WorkerName,
                w.w_address AS Address,
                w.monthly_salary AS MonthlySalary,
                w.allowance AS ExtraAllowance,
                w.overtime_rate AS OT_Rate,
                w.tax AS tax,

                ISNULL(pd.total_hours, 0) AS HoursWorked,
                ISNULL(eh.standard_hours, 0) AS ExpectedHours,
                ISNULL(pd.total_days_present, 0) AS PresentDays,
                ISNULL(sc.scheduled_days, 0) AS AssignedDays,
                ISNULL(hl.holiday_total, 0) AS Holidays,
                ISNULL(lc.annual_leave_total, 0) AS AnnualLeave,
                ISNULL(lc.unpaid_leave_total, 0) AS NoPayLeave

            FROM worker w
            LEFT JOIN PresenceData pd ON w.w_id = pd.worker_fk
            LEFT JOIN ExpectedWorkHours eh ON w.w_id = eh.worker_fk
            LEFT JOIN ScheduleDays sc ON w.w_id = sc.worker_fk
            CROSS JOIN HolidayCount hl
            CROSS JOIN LeaveCounts lc
            WHERE w.w_id = {findEmployeeIDBox.Text};
            ";

            DataTable dt = executeQuery.getDataFromDB(sql);
            if (dt.Rows.Count > 0)
            {
                string name = dt.Rows[0]["WorkerName"].ToString();
                label_name.Text = name;

                string id = dt.Rows[0]["WorkerID"].ToString();
                label_id.Text = id;
                txtworkerfk.Text = id;


                //tax
                label_tax_rate.Text = dt.Rows[0]["tax"].ToString();  //jkjkk


                label_address.Text = dt.Rows[0]["Address"].ToString();
                label_awd.Text = dt.Rows[0]["PresentDays"].ToString();
                label_holiday.Text = dt.Rows[0]["Holidays"].ToString();
                label_monthly_leave.Text = dt.Rows[0]["AnnualLeave"].ToString();
                label_nopayleaves.Text = dt.Rows[0]["NoPayLeave"].ToString();
                txtnopayleaves.Text = dt.Rows[0]["NoPayLeave"].ToString();
                label_monthcount.Text = dt.Rows[0]["AssignedDays"].ToString();

                label_month_salary.Text = dt.Rows[0]["MonthlySalary"].ToString();
                label_allowance.Text = dt.Rows[0]["ExtraAllowance"].ToString();
                txt_allowance.Text = dt.Rows[0]["ExtraAllowance"].ToString();

                label_overtime_rate.Text = dt.Rows[0]["OT_Rate"].ToString();
                txtotrate.Text = dt.Rows[0]["OT_Rate"].ToString();

                label_twh.Text = dt.Rows[0]["HoursWorked"].ToString();
                label_awh.Text = dt.Rows[0]["ExpectedHours"].ToString();

                double salary = Convert.ToDouble(label_month_salary.Text);
                double allowance = Convert.ToDouble(txt_allowance.Text);
                double otRate = Convert.ToDouble(txtotrate.Text);

                double hoursWorked = Convert.ToDouble(label_twh.Text);

                double expectedHours = Convert.ToDouble(label_awh.Text);
                double expectedHours9 = Convert.ToDouble(label_awh.Text);


                double holidays = Convert.ToDouble(label_holiday.Text);
                double annualLeave = Convert.ToDouble(label_monthly_leave.Text);
                double noPayLeave = Convert.ToDouble(txtnopayleaves.Text);
                double presentDays = Convert.ToDouble(label_awd.Text);
                double assignedDays = Convert.ToDouble(label_monthcount.Text);
                
                double taxRate = Convert.ToDouble(label_tax_rate.Text);


                double exhr = expectedHours9 * 9;
                label_awh.Text = exhr.ToString();

                double totalAssigned = annualLeave + noPayLeave + presentDays;
                label_permonthworkassaign.Text = totalAssigned.ToString();

                double weekends = assignedDays - (totalAssigned + holidays);
                label_weekend.Text = weekends.ToString();

                double overtime = hoursWorked - exhr;
                label_othr.Text = overtime.ToString();
                txt_othr.Text = overtime.ToString();

                double otPay = overtime * otRate;
                txtothrpay.Text = otPay.ToString();

                double noPayDeduction = (salary / totalAssigned) * noPayLeave;
                txtnopay.Text = noPayDeduction.ToString();

                double baseSalary = salary + allowance + otPay;
                txtbasepayment.Text = baseSalary.ToString();

              //  double taxRate = 5;
                double taxValue = (salary * taxRate) / 100;
                txttaxrate.Text = taxRate.ToString();
              //  label_tax_rate.Text = taxRate.ToString();
                txttaxvalue.Text = taxValue.ToString();

                double grossSalary = baseSalary - (noPayDeduction + taxValue);
                txtgrosssalary.Text = grossSalary.ToString();
            }
            else
            {
                MessageBox.Show("Invalid Employee ID");
            }







            ////method 2 

            //INSERT_DELETE executeQuery = new INSERT_DELETE();


            //string queryStatement = $@"
            //            SELECT 
            //                w.w_id AS WorkerID, 
            //                w.w_name AS WorkerName, 
            //                w.w_address AS Address, 
            //                w.monthly_salary AS MonthlySalary, 
            //                w.allowance AS ExtraAllowance, 
            //                w.overtime_rate AS OT_Rate,
            //                ISNULL(pd.total_hours, 0) AS HoursWorked,
            //                ISNULL(eh.standard_hours, 0) AS ExpectedHours,
            //                ISNULL(pd.total_days_present, 0) AS PresentDays,
            //                ISNULL(sc.scheduled_days, 0) AS AssignedDays,
            //                ISNULL(hl.holiday_total, 0) AS Holidays,
            //                ISNULL(lc.annual_leave_total, 0) AS AnnualLeave,
            //                ISNULL(lc.unpaid_leave_total, 0) AS NoPayLeave
            //            FROM worker w
            //            LEFT JOIN (
            //                SELECT worker_fk, 
            //                       COUNT(*) AS total_days_present, 
            //                       SUM(DATEDIFF(HOUR, wp.in_time, wp.out_time)) AS total_hours
            //                FROM worker_presence wp
            //                WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //                GROUP BY wp.worker_fk
            //            ) pd ON w.w_id = pd.worker_fk
            //            LEFT JOIN (
            //                SELECT worker_fk, 
            //                       COUNT(*) * 9 AS standard_hours
            //                FROM worker_presence wp
            //                WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //                GROUP BY wp.worker_fk
            //            ) eh ON w.w_id = eh.worker_fk
            //            LEFT JOIN (
            //                SELECT worker_fk, 
            //                       MAX(data_timeline) AS scheduled_days
            //                FROM schedule
            //                GROUP BY worker_fk
            //            ) sc ON w.w_id = sc.worker_fk
            //            CROSS JOIN (
            //                SELECT COUNT(*) AS holiday_total 
            //                FROM holiday 
            //                WHERE h_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //            ) hl
            //            CROSS JOIN (
            //                SELECT 
            //                    (SELECT COUNT(*) FROM count_of_leave WHERE monthly_leaves BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS annual_leave_total,
            //                    (SELECT COUNT(*) FROM leave_propose WHERE l_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS unpaid_leave_total
            //            ) lc
            //            WHERE w.w_id = {findEmployeeIDBox.Text};
            //            ";

            //DataTable dt = executeQuery.getDataFromDB(queryStatement);

            //if (dt.Rows.Count > 0)
            //{
            //    var worker = dt.Rows[0];
            //    label_name.Text = worker["WorkerName"].ToString();
            //    label_id.Text = worker["WorkerID"].ToString();
            //    txtworkerfk.Text = worker["WorkerID"].ToString();

            //    label_address.Text = worker["Address"].ToString();
            //    label_awd.Text = worker["PresentDays"].ToString();
            //    label_holiday.Text = worker["Holidays"].ToString();
            //    label_monthly_leave.Text = worker["AnnualLeave"].ToString();
            //    label_nopayleaves.Text = worker["NoPayLeave"].ToString();
            //    txtnopayleaves.Text = worker["NoPayLeave"].ToString();
            //    label_monthcount.Text = worker["AssignedDays"].ToString();

            //    label_month_salary.Text = worker["MonthlySalary"].ToString();
            //    label_allowance.Text = worker["ExtraAllowance"].ToString();
            //    txt_allowance.Text = worker["ExtraAllowance"].ToString();

            //    label_overtime_rate.Text = worker["OT_Rate"].ToString();
            //    txtotrate.Text = worker["OT_Rate"].ToString();

            //    label_twh.Text = worker["HoursWorked"].ToString();
            //    label_awh.Text = worker["ExpectedHours"].ToString();

            //    // Perform calculations
            //    double salary = Convert.ToDouble(label_month_salary.Text);
            //    double allowance = Convert.ToDouble(txt_allowance.Text);
            //    double otRate = Convert.ToDouble(txtotrate.Text);
            //    double hoursWorked = Convert.ToDouble(label_twh.Text);
            //    double expectedHours = Convert.ToDouble(label_awh.Text);
            //    double holidays = Convert.ToDouble(label_holiday.Text);
            //    double annualLeave = Convert.ToDouble(label_monthly_leave.Text);
            //    double noPayLeave = Convert.ToDouble(txtnopayleaves.Text);
            //    double presentDays = Convert.ToDouble(label_awd.Text);
            //    double assignedDays = Convert.ToDouble(label_monthcount.Text);

            //    // Calculate total assigned days and update labels
            //    double totalAssigned = annualLeave + noPayLeave + presentDays;
            //    label_permonthworkassaign.Text = totalAssigned.ToString();

            //    // Calculate weekend days
            //    double weekends = assignedDays - (totalAssigned + holidays);
            //    label_weekend.Text = weekends.ToString();

            //    // Calculate overtime and update labels
            //    double overtime = hoursWorked - expectedHours;
            //    label_othr.Text = overtime.ToString();
            //    txt_othr.Text = overtime.ToString();

            //    // Calculate overtime pay and update textbox
            //    double otPay = overtime * otRate;
            //    txtothrpay.Text = otPay.ToString();

            //    // Calculate no-pay deduction
            //    double noPayDeduction = (salary / totalAssigned) * noPayLeave;
            //    txtnopay.Text = noPayDeduction.ToString();

            //    // Calculate base salary and update textbox
            //    double baseSalary = salary + allowance + otPay;
            //    txtbasepayment.Text = baseSalary.ToString();

            //    // Calculate tax and update textboxes
            //    double taxRate = 5;
            //    double taxValue = (salary * taxRate) / 100;
            //    txttaxrate.Text = taxRate.ToString();
            //    label_tax_rate.Text = taxRate.ToString();
            //    txttaxvalue.Text = taxValue.ToString();

            //    // Calculate gross salary and update textbox
            //    double grossSalary = baseSalary - (noPayDeduction + taxValue);
            //    txtgrosssalary.Text = grossSalary.ToString();
            //}
            //else
            //{
            //    MessageBox.Show("Invalid Employee ID");
            //}





            ////method 3

            //            // Initialize the query executor
            //            INSERT_DELETE queryExecutor = new INSERT_DELETE();

            //            // Construct the query string using parameters for dynamic data insertion
            //            string employeeQuery = $@"
            //    SELECT 
            //        worker.w_id AS WorkerID, 
            //        worker.w_name AS WorkerName, 
            //        worker.w_address AS WorkerAddress, 
            //        worker.monthly_salary AS MonthlySalary, 
            //        worker.allowance AS ExtraAllowance, 
            //        worker.overtime_rate AS OvertimeRate,
            //        COALESCE(presence.total_hours, 0) AS TotalHoursWorked,
            //        COALESCE(expectedHours.standard_hours, 0) AS ExpectedWorkingHours,
            //        COALESCE(presence.total_days_present, 0) AS DaysPresent,
            //        COALESCE(schedule.scheduled_days, 0) AS AssignedWorkingDays,
            //        COALESCE(holidays.holiday_count, 0) AS TotalHolidays,
            //        COALESCE(leaveCounts.annual_leave_count, 0) AS AnnualLeaveCount,
            //        COALESCE(leaveCounts.unpaid_leave_count, 0) AS UnpaidLeaveCount
            //    FROM worker
            //    LEFT JOIN (
            //        SELECT worker_fk, 
            //               COUNT(*) AS total_days_present, 
            //               SUM(DATEDIFF(HOUR, wp.in_time, wp.out_time)) AS total_hours
            //        FROM worker_presence wp
            //        WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //        GROUP BY wp.worker_fk
            //    ) presence ON worker.w_id = presence.worker_fk
            //    LEFT JOIN (
            //        SELECT worker_fk, 
            //               COUNT(*) * 9 AS standard_hours
            //        FROM worker_presence wp
            //        WHERE wp.working_day BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //        GROUP BY wp.worker_fk
            //    ) expectedHours ON worker.w_id = expectedHours.worker_fk
            //    LEFT JOIN (
            //        SELECT worker_fk, 
            //               MAX(data_timeline) AS scheduled_days
            //        FROM schedule
            //        GROUP BY worker_fk
            //    ) schedule ON worker.w_id = schedule.worker_fk
            //    CROSS JOIN (
            //        SELECT COUNT(*) AS holiday_count 
            //        FROM holiday 
            //        WHERE h_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}'
            //    ) holidays
            //    CROSS JOIN (
            //        SELECT 
            //            (SELECT COUNT(*) FROM count_of_leave WHERE monthly_leaves BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS annual_leave_count,
            //            (SELECT COUNT(*) FROM leave_propose WHERE l_date BETWEEN '{findStartDate.Text}' AND '{findEndDate.Text}') AS unpaid_leave_count
            //    ) leaveCounts
            //    WHERE worker.w_id = {findEmployeeIDBox.Text};
            //";

            //            // Execute query and retrieve the data
            //            DataTable employeeData = queryExecutor.getDataFromDB(employeeQuery);

            //            // Check if the employee data is available
            //            if (employeeData.Rows.Count > 0)
            //            {
            //                // Retrieve the first row from the result set
            //                var workerInfo = employeeData.Rows[0];

            //                // Fill labels and textboxes with the retrieved worker information
            //                label_name.Text = workerInfo["WorkerName"].ToString();
            //                label_id.Text = workerInfo["WorkerID"].ToString();
            //                txtworkerfk.Text = workerInfo["WorkerID"].ToString();
            //                label_address.Text = workerInfo["WorkerAddress"].ToString();
            //                label_awd.Text = workerInfo["DaysPresent"].ToString();
            //                label_holiday.Text = workerInfo["TotalHolidays"].ToString();
            //                label_monthly_leave.Text = workerInfo["AnnualLeaveCount"].ToString();
            //                label_nopayleaves.Text = workerInfo["UnpaidLeaveCount"].ToString();
            //                txtnopayleaves.Text = workerInfo["UnpaidLeaveCount"].ToString();
            //                label_monthcount.Text = workerInfo["AssignedWorkingDays"].ToString();
            //                label_month_salary.Text = workerInfo["MonthlySalary"].ToString();
            //                label_allowance.Text = workerInfo["ExtraAllowance"].ToString();
            //                txt_allowance.Text = workerInfo["ExtraAllowance"].ToString();
            //                label_overtime_rate.Text = workerInfo["OvertimeRate"].ToString();
            //                txtotrate.Text = workerInfo["OvertimeRate"].ToString();
            //                label_twh.Text = workerInfo["TotalHoursWorked"].ToString();
            //                label_awh.Text = workerInfo["ExpectedWorkingHours"].ToString();

            //                // Perform the calculations
            //                double monthlySalary = Convert.ToDouble(label_month_salary.Text);
            //                double extraAllowance = Convert.ToDouble(txt_allowance.Text);
            //                double overtimeRate = Convert.ToDouble(txtotrate.Text);
            //                double workedHours = Convert.ToDouble(label_twh.Text);
            //                double expectedHours = Convert.ToDouble(label_awh.Text);
            //                double holidays = Convert.ToDouble(label_holiday.Text);
            //                double annualLeave = Convert.ToDouble(label_monthly_leave.Text);
            //                double unpaidLeave = Convert.ToDouble(txtnopayleaves.Text);
            //                double daysPresent = Convert.ToDouble(label_awd.Text);
            //                double assignedDays = Convert.ToDouble(label_monthcount.Text);

            //                // Calculate total assigned days and display it
            //                double totalAssignedDays = annualLeave + unpaidLeave + daysPresent;
            //                label_permonthworkassaign.Text = totalAssignedDays.ToString();

            //                // Calculate the number of weekends
            //                double weekendDays = assignedDays - (totalAssignedDays + holidays);
            //                label_weekend.Text = weekendDays.ToString();

            //                // Calculate overtime hours and display
            //                double overtimeHours = workedHours - expectedHours;
            //                label_othr.Text = overtimeHours.ToString();
            //                txt_othr.Text = overtimeHours.ToString();

            //                // Calculate overtime payment and update the textbox
            //                double overtimePay = overtimeHours * overtimeRate;
            //                txtothrpay.Text = overtimePay.ToString();

            //                // Calculate the no-pay deduction
            //                double noPayDeduction = (monthlySalary / totalAssignedDays) * unpaidLeave;
            //                txtnopay.Text = noPayDeduction.ToString();

            //                // Calculate the base salary and display it
            //                double baseSalary = monthlySalary + extraAllowance + overtimePay;
            //                txtbasepayment.Text = baseSalary.ToString();

            //                // Calculate tax amount and update the textboxes
            //                double taxPercentage = 5;
            //                double taxAmount = (monthlySalary * taxPercentage) / 100;
            //                txttaxrate.Text = taxPercentage.ToString();
            //                label_tax_rate.Text = taxPercentage.ToString();
            //                txttaxvalue.Text = taxAmount.ToString();

            //                // Calculate gross salary after deductions and update it
            //                double grossSalary = baseSalary - (noPayDeduction + taxAmount);
            //                txtgrosssalary.Text = grossSalary.ToString();
            //            }
            //            else
            //            {
            //                // Display error message if no data was found
            //                MessageBox.Show("Employee ID not found. Please check the ID and try again.");
            //            }


        }

        private void Worker_Salary_Load(object sender, EventArgs e)
        {
            salary.Mytable_worker_salary = loadGridViewworkersalary;
            salary.loadtableGridview_worker_salary();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void groupBox4_Enter(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void label_no_pay_values_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtlbasepayment_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtnopayvalues_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtnopayleaves_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_othr_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtothrpay_TextChanged(object sender, EventArgs e)
        {
        }

        private void txt_allowance_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtotrate_TextChanged(object sender, EventArgs e)
        {
        }

        private void txttaxvalue_TextChanged(object sender, EventArgs e)
        {
        }

        private void txttaxrate_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtpaydate_ValueChanged(object sender, EventArgs e)
        {
             salary.pay_date = Convert.ToDateTime(txtpaydate.Text);

        }

        private void txtworkerfk_SelectedIndexChanged(object sender, EventArgs e)
        { 
        }

        private void txtgrosssalary_TextChanged(object sender, EventArgs e)
        {
        }

        private void savebtn_Click(object sender, EventArgs e)
        {
            //with foreign key realtion ship

            //salary.Base_pay = float.Parse(txtbasepayment.Text);
            //salary.No_pay_leaves = int.Parse(txtnopayleaves.Text);
            //salary.No_pay = float.Parse(txtnopay.Text);
            //salary.Overtime_hour = txt_othr.Text;
            //salary.overtime_rate = float.Parse(txtotrate.Text);
            //salary.overtime_payment = float.Parse(txtothrpay.Text);
            //salary.tax_rate = txttaxrate.Text;
            //salary.allowance =  float.Parse(txt_allowance.Text);
            //salary.pay_date = Convert.ToDateTime(txtpaydate.Text);
            //salary.tax_value = float.Parse(txttaxvalue.Text);
            salary.worker_fk = int.Parse(txtworkerfk.Text);
            //salary.Gross_salary = float.Parse(txtgrosssalary.Text);



            salary.save();
            salary.loadtableGridview_worker_salary();

        }

        private void deletebtn_Click(object sender, EventArgs e)
        {
            salary.delete();
            salary.loadtableGridview_worker_salary();

        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            findEmployeeIDBox.Clear();
            txtid.Clear();


        }

        private void updatebtn_Click(object sender, EventArgs e)
        {
            //salary.update();
            //salary.loadtableGridview_worker_salary();
        }

        private void paymentGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void workersalaryGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void label_Click(object sender, EventArgs e)
        {

        }

        private void label_permonthworkassaign_Click(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void label_address_Click(object sender, EventArgs e)
        {

        }

        private void label_name_Click(object sender, EventArgs e)
        {

        }

        private void label_tax_rate_Click(object sender, EventArgs e)
        {

        }

        private void label_overtime_rate_Click(object sender, EventArgs e)
        {

        }

        private void label_month_salary_Click(object sender, EventArgs e)
        {

        }

        private void label_allowance_Click(object sender, EventArgs e)
        {

        }

        private void txtworkerfk_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void txtid_Click(object sender, EventArgs e)
        {

        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void txtbasepayment_Click(object sender, EventArgs e)
        {

        }

        private void groupBox5_Enter(object sender, EventArgs e)
        {

        }

        private void txtgrosssalary_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowbox = e.RowIndex;
            txtid.Text = loadGridViewworkersalary.Rows[rowbox].Cells["Id"].Value.ToString();
            txtbasepayment.Text = loadGridViewworkersalary.Rows[rowbox].Cells["Base_pay"].Value.ToString();
            txtnopayleaves.Text = loadGridViewworkersalary.Rows[rowbox].Cells["No_pay_leaves"].Value.ToString();
            txtnopay.Text = loadGridViewworkersalary.Rows[rowbox].Cells["No_pay"].Value.ToString();
            txt_othr.Text = loadGridViewworkersalary.Rows[rowbox].Cells["Overtime_hour"].Value.ToString();
            txtotrate.Text = loadGridViewworkersalary.Rows[rowbox].Cells["overtime_rate"].Value.ToString();
            txtothrpay.Text = loadGridViewworkersalary.Rows[rowbox].Cells["overtime_payment"].Value.ToString();
            txt_allowance.Text = loadGridViewworkersalary.Rows[rowbox].Cells["allowance"].Value.ToString();
            txttaxrate.Text = loadGridViewworkersalary.Rows[rowbox].Cells["tax_rate"].Value.ToString();
            txtpaydate.Text = loadGridViewworkersalary.Rows[rowbox].Cells["pay_date"].Value.ToString();
            txttaxvalue.Text = loadGridViewworkersalary.Rows[rowbox].Cells["tax_value"].Value.ToString();
            txtworkerfk.Text = loadGridViewworkersalary.Rows[rowbox].Cells["worker_fk"].Value.ToString();
            txtgrosssalary.Text = loadGridViewworkersalary.Rows[rowbox].Cells["Gross_salary"].Value.ToString();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged_1(object sender, EventArgs e)
        {
            try
            {
                salary.Id = int.Parse(txtid.Text);

            }catch(Exception)

            {
                txtid.Text = "";
            }

        }

        private void txtnopay_Click(object sender, EventArgs e)
        {

        }

        private void label_nopayleaves_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void findStartDate_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txt_allowance_Click(object sender, EventArgs e)
        {

        }

        private void txttaxvalue_Click(object sender, EventArgs e)
        {

        }

        private void txtothrpay_Click(object sender, EventArgs e)
        {

        }

        private void txtotrate_Click(object sender, EventArgs e)
        {

        }

        private void txttaxrate_Click(object sender, EventArgs e)
        {

        }

        private void findEmployeeIDBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtbasepayment_TextChanged(object sender, EventArgs e)
        {
            salary.Base_pay = float.Parse(txtbasepayment.Text);

        }

        private void txtnopayleaves_Click(object sender, EventArgs e)
        {

        }

        private void txtnopayleaves_TextChanged_1(object sender, EventArgs e)
        {
            salary.No_pay_leaves = int.Parse(txtnopayleaves.Text);

        }

        private void txtgrosssalary_TextChanged_1(object sender, EventArgs e)
        {
            salary.Gross_salary = float.Parse(txtgrosssalary.Text);

        }

        private void txttaxrate_TextChanged_1(object sender, EventArgs e)
        {
            salary.tax_rate = txttaxrate.Text;

        }

        private void txttaxvalue_TextChanged_1(object sender, EventArgs e)
        {
            salary.tax_value = float.Parse(txttaxvalue.Text);

        }

        private void txtotrate_TextChanged_1(object sender, EventArgs e)
        {
            salary.overtime_rate = float.Parse(txtotrate.Text);

        }

        private void txt_allowance_TextChanged_1(object sender, EventArgs e)
        {
            salary.allowance = float.Parse(txt_allowance.Text);

        }

        private void txtothrpay_TextChanged_1(object sender, EventArgs e)
        {
            salary.overtime_payment = float.Parse(txtothrpay.Text);

        }

        private void txt_othr_TextChanged_1(object sender, EventArgs e)
        {
            salary.Overtime_hour = txt_othr.Text;

        }

        private void txtnopay_TextChanged(object sender, EventArgs e)
        {
            salary.No_pay = float.Parse(txtnopay.Text);

        }
    }
}





