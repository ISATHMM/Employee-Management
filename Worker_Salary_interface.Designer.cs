namespace Grifindo_programming_
{
    partial class Worker_Salary_interface
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.findBtn = new System.Windows.Forms.Button();
            this.findStartDate = new System.Windows.Forms.DateTimePicker();
            this.findEndDate = new System.Windows.Forms.DateTimePicker();
            this.findEmployeeIDBox = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label_address = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label_name = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label_id = new System.Windows.Forms.Label();
            this.label_awh = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label_twh = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label_awd = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label_monthcount = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label_othr = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label_permonthworkassaign = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.label_nopayleaves = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label_holiday = new System.Windows.Forms.Label();
            this.label_monthly_leave = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.txtid = new System.Windows.Forms.TextBox();
            this.txtworkerfk = new System.Windows.Forms.Label();
            this.txtgrosssalary = new System.Windows.Forms.Label();
            this.txttaxvalue = new System.Windows.Forms.Label();
            this.txttaxrate = new System.Windows.Forms.Label();
            this.txt_allowance = new System.Windows.Forms.Label();
            this.txtothrpay = new System.Windows.Forms.Label();
            this.txtotrate = new System.Windows.Forms.Label();
            this.txt_othr = new System.Windows.Forms.Label();
            this.txtnopay = new System.Windows.Forms.Label();
            this.txtnopayleaves = new System.Windows.Forms.Label();
            this.txtbasepayment = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.txtpaydate = new System.Windows.Forms.DateTimePicker();
            this.label27 = new System.Windows.Forms.Label();
            this.label28 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.label_tax_rate = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label_overtime_rate = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label_month_salary = new System.Windows.Forms.Label();
            this.label_allowance = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            this.loadGridViewworkersalary = new System.Windows.Forms.DataGridView();
            this.label_weekend = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loadGridViewworkersalary)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.findBtn);
            this.groupBox1.Controls.Add(this.findStartDate);
            this.groupBox1.Controls.Add(this.findEndDate);
            this.groupBox1.Controls.Add(this.findEmployeeIDBox);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1268, 82);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Find Employee ";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // findBtn
            // 
            this.findBtn.Location = new System.Drawing.Point(1146, 43);
            this.findBtn.Name = "findBtn";
            this.findBtn.Size = new System.Drawing.Size(104, 29);
            this.findBtn.TabIndex = 3;
            this.findBtn.Text = "Find";
            this.findBtn.UseVisualStyleBackColor = true;
            this.findBtn.Click += new System.EventHandler(this.findBtn_Click);
            // 
            // findStartDate
            // 
            this.findStartDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.findStartDate.Location = new System.Drawing.Point(478, 44);
            this.findStartDate.Name = "findStartDate";
            this.findStartDate.Size = new System.Drawing.Size(269, 26);
            this.findStartDate.TabIndex = 2;
            this.findStartDate.ValueChanged += new System.EventHandler(this.findStartDate_ValueChanged);
            // 
            // findEndDate
            // 
            this.findEndDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.findEndDate.Location = new System.Drawing.Point(860, 44);
            this.findEndDate.Name = "findEndDate";
            this.findEndDate.Size = new System.Drawing.Size(269, 26);
            this.findEndDate.TabIndex = 2;
            // 
            // findEmployeeIDBox
            // 
            this.findEmployeeIDBox.Location = new System.Drawing.Point(154, 44);
            this.findEmployeeIDBox.Name = "findEmployeeIDBox";
            this.findEmployeeIDBox.Size = new System.Drawing.Size(209, 26);
            this.findEmployeeIDBox.TabIndex = 1;
            this.findEmployeeIDBox.TextChanged += new System.EventHandler(this.findEmployeeIDBox_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(759, 44);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(95, 20);
            this.label3.TabIndex = 0;
            this.label3.Text = "End Date :";
            this.label3.Click += new System.EventHandler(this.label2_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(26, 47);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(121, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Employee ID :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(369, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(103, 20);
            this.label2.TabIndex = 0;
            this.label2.Text = "Start Date :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label_address);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label_name);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label_id);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Cursor = System.Windows.Forms.Cursors.Default;
            this.groupBox2.Location = new System.Drawing.Point(6, 104);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(263, 144);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Employee Information";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // label_address
            // 
            this.label_address.AutoSize = true;
            this.label_address.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_address.Location = new System.Drawing.Point(162, 99);
            this.label_address.Name = "label_address";
            this.label_address.Size = new System.Drawing.Size(78, 20);
            this.label_address.TabIndex = 0;
            this.label_address.Text = "Loading...";
            this.label_address.Click += new System.EventHandler(this.label_address_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(18, 99);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(85, 20);
            this.label7.TabIndex = 0;
            this.label7.Text = "Address :";
            // 
            // label_name
            // 
            this.label_name.AutoSize = true;
            this.label_name.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_name.Location = new System.Drawing.Point(162, 66);
            this.label_name.Name = "label_name";
            this.label_name.Size = new System.Drawing.Size(74, 20);
            this.label_name.TabIndex = 0;
            this.label_name.Text = "Loading..";
            this.label_name.Click += new System.EventHandler(this.label_name_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 20);
            this.label5.TabIndex = 0;
            this.label5.Text = "Name :";
            // 
            // label_id
            // 
            this.label_id.AutoSize = true;
            this.label_id.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_id.Location = new System.Drawing.Point(162, 33);
            this.label_id.Name = "label_id";
            this.label_id.Size = new System.Drawing.Size(78, 20);
            this.label_id.TabIndex = 0;
            this.label_id.Text = "Loading...";
            this.label_id.Click += new System.EventHandler(this.label4_Click);
            // 
            // label_awh
            // 
            this.label_awh.AutoSize = true;
            this.label_awh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_awh.Location = new System.Drawing.Point(213, 288);
            this.label_awh.Name = "label_awh";
            this.label_awh.Size = new System.Drawing.Size(78, 20);
            this.label_awh.TabIndex = 7;
            this.label_awh.Text = "Loading...";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(23, 288);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(184, 20);
            this.label16.TabIndex = 8;
            this.label16.Text = "Actual Working Hour :";
            // 
            // label_twh
            // 
            this.label_twh.AutoSize = true;
            this.label_twh.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_twh.Location = new System.Drawing.Point(215, 254);
            this.label_twh.Name = "label_twh";
            this.label_twh.Size = new System.Drawing.Size(74, 20);
            this.label_twh.TabIndex = 3;
            this.label_twh.Text = "Loading..";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(23, 254);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(182, 20);
            this.label10.TabIndex = 4;
            this.label10.Text = "Total Working Hours :";
            // 
            // label_awd
            // 
            this.label_awd.AutoSize = true;
            this.label_awd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_awd.Location = new System.Drawing.Point(213, 217);
            this.label_awd.Name = "label_awd";
            this.label_awd.Size = new System.Drawing.Size(78, 20);
            this.label_awd.TabIndex = 5;
            this.label_awd.Text = "Loading...";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(23, 217);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(185, 20);
            this.label12.TabIndex = 6;
            this.label12.Text = "Actual Working Days :";
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label_weekend);
            this.groupBox4.Controls.Add(this.label32);
            this.groupBox4.Controls.Add(this.label_monthcount);
            this.groupBox4.Controls.Add(this.label15);
            this.groupBox4.Controls.Add(this.label_othr);
            this.groupBox4.Controls.Add(this.label13);
            this.groupBox4.Controls.Add(this.label_awh);
            this.groupBox4.Controls.Add(this.label_permonthworkassaign);
            this.groupBox4.Controls.Add(this.label16);
            this.groupBox4.Controls.Add(this.label);
            this.groupBox4.Controls.Add(this.label_twh);
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.label_awd);
            this.groupBox4.Controls.Add(this.label_nopayleaves);
            this.groupBox4.Controls.Add(this.label8);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.label14);
            this.groupBox4.Controls.Add(this.label_holiday);
            this.groupBox4.Controls.Add(this.label_monthly_leave);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Location = new System.Drawing.Point(297, 104);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(348, 364);
            this.groupBox4.TabIndex = 1;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Monthly work schedules";
            this.groupBox4.Enter += new System.EventHandler(this.groupBox4_Enter);
            // 
            // label_monthcount
            // 
            this.label_monthcount.AutoSize = true;
            this.label_monthcount.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_monthcount.Location = new System.Drawing.Point(216, 30);
            this.label_monthcount.Name = "label_monthcount";
            this.label_monthcount.Size = new System.Drawing.Size(74, 20);
            this.label_monthcount.TabIndex = 19;
            this.label_monthcount.Text = "Loading..";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(24, 30);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(122, 20);
            this.label15.TabIndex = 18;
            this.label15.Text = "Month Count :";
            // 
            // label_othr
            // 
            this.label_othr.AutoSize = true;
            this.label_othr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_othr.Location = new System.Drawing.Point(215, 326);
            this.label_othr.Name = "label_othr";
            this.label_othr.Size = new System.Drawing.Size(74, 20);
            this.label_othr.TabIndex = 11;
            this.label_othr.Text = "Loading..";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(23, 326);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(134, 20);
            this.label13.TabIndex = 10;
            this.label13.Text = "Ovetrime Hour :";
            // 
            // label_permonthworkassaign
            // 
            this.label_permonthworkassaign.AutoSize = true;
            this.label_permonthworkassaign.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_permonthworkassaign.Location = new System.Drawing.Point(215, 57);
            this.label_permonthworkassaign.Name = "label_permonthworkassaign";
            this.label_permonthworkassaign.Size = new System.Drawing.Size(74, 20);
            this.label_permonthworkassaign.TabIndex = 17;
            this.label_permonthworkassaign.Text = "Loading..";
            this.label_permonthworkassaign.Click += new System.EventHandler(this.label_permonthworkassaign_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.Location = new System.Drawing.Point(23, 57);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(184, 20);
            this.label.TabIndex = 16;
            this.label.Text = "Month Working Days :";
            this.label.Click += new System.EventHandler(this.label_Click);
            // 
            // label_nopayleaves
            // 
            this.label_nopayleaves.AutoSize = true;
            this.label_nopayleaves.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_nopayleaves.Location = new System.Drawing.Point(215, 154);
            this.label_nopayleaves.Name = "label_nopayleaves";
            this.label_nopayleaves.Size = new System.Drawing.Size(74, 20);
            this.label_nopayleaves.TabIndex = 9;
            this.label_nopayleaves.Text = "Loading..";
            this.label_nopayleaves.Click += new System.EventHandler(this.label_nopayleaves_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(23, 154);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(137, 20);
            this.label8.TabIndex = 8;
            this.label8.Text = "No Pay Leaves :";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(23, 90);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(87, 20);
            this.label14.TabIndex = 6;
            this.label14.Text = "Holidays :";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // label_holiday
            // 
            this.label_holiday.AutoSize = true;
            this.label_holiday.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_holiday.Location = new System.Drawing.Point(213, 90);
            this.label_holiday.Name = "label_holiday";
            this.label_holiday.Size = new System.Drawing.Size(78, 20);
            this.label_holiday.TabIndex = 5;
            this.label_holiday.Text = "Loading...";
            // 
            // label_monthly_leave
            // 
            this.label_monthly_leave.AutoSize = true;
            this.label_monthly_leave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_monthly_leave.Location = new System.Drawing.Point(215, 123);
            this.label_monthly_leave.Name = "label_monthly_leave";
            this.label_monthly_leave.Size = new System.Drawing.Size(74, 20);
            this.label_monthly_leave.TabIndex = 3;
            this.label_monthly_leave.Text = "Loading..";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(23, 123);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(143, 20);
            this.label11.TabIndex = 4;
            this.label11.Text = "Monthly Leaves :";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.txtid);
            this.groupBox5.Controls.Add(this.txtworkerfk);
            this.groupBox5.Controls.Add(this.txtgrosssalary);
            this.groupBox5.Controls.Add(this.txttaxvalue);
            this.groupBox5.Controls.Add(this.txttaxrate);
            this.groupBox5.Controls.Add(this.txt_allowance);
            this.groupBox5.Controls.Add(this.txtothrpay);
            this.groupBox5.Controls.Add(this.txtotrate);
            this.groupBox5.Controls.Add(this.txt_othr);
            this.groupBox5.Controls.Add(this.txtnopay);
            this.groupBox5.Controls.Add(this.txtnopayleaves);
            this.groupBox5.Controls.Add(this.txtbasepayment);
            this.groupBox5.Controls.Add(this.label23);
            this.groupBox5.Controls.Add(this.txtpaydate);
            this.groupBox5.Controls.Add(this.label27);
            this.groupBox5.Controls.Add(this.label28);
            this.groupBox5.Controls.Add(this.label29);
            this.groupBox5.Controls.Add(this.label30);
            this.groupBox5.Controls.Add(this.label22);
            this.groupBox5.Controls.Add(this.label31);
            this.groupBox5.Controls.Add(this.label24);
            this.groupBox5.Controls.Add(this.label25);
            this.groupBox5.Controls.Add(this.label26);
            this.groupBox5.Controls.Add(this.label20);
            this.groupBox5.Controls.Add(this.label19);
            this.groupBox5.Controls.Add(this.label4);
            this.groupBox5.Location = new System.Drawing.Point(663, 104);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(617, 312);
            this.groupBox5.TabIndex = 1;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "calculation";
            this.groupBox5.Enter += new System.EventHandler(this.groupBox5_Enter);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(161, 33);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(75, 26);
            this.txtid.TabIndex = 61;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged_1);
            // 
            // txtworkerfk
            // 
            this.txtworkerfk.AutoSize = true;
            this.txtworkerfk.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtworkerfk.Location = new System.Drawing.Point(431, 190);
            this.txtworkerfk.Name = "txtworkerfk";
            this.txtworkerfk.Size = new System.Drawing.Size(74, 20);
            this.txtworkerfk.TabIndex = 97;
            this.txtworkerfk.Text = "Loading..";
            this.txtworkerfk.Click += new System.EventHandler(this.txtworkerfk_SelectedIndexChanged);
            // 
            // txtgrosssalary
            // 
            this.txtgrosssalary.AutoSize = true;
            this.txtgrosssalary.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtgrosssalary.Location = new System.Drawing.Point(432, 237);
            this.txtgrosssalary.Name = "txtgrosssalary";
            this.txtgrosssalary.Size = new System.Drawing.Size(74, 20);
            this.txtgrosssalary.TabIndex = 96;
            this.txtgrosssalary.Text = "Loading..";
            this.txtgrosssalary.TextChanged += new System.EventHandler(this.txtgrosssalary_TextChanged_1);
            this.txtgrosssalary.Click += new System.EventHandler(this.txtgrosssalary_Click);
            // 
            // txttaxvalue
            // 
            this.txttaxvalue.AutoSize = true;
            this.txttaxvalue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttaxvalue.Location = new System.Drawing.Point(431, 119);
            this.txttaxvalue.Name = "txttaxvalue";
            this.txttaxvalue.Size = new System.Drawing.Size(74, 20);
            this.txttaxvalue.TabIndex = 95;
            this.txttaxvalue.Text = "Loading..";
            this.txttaxvalue.TextChanged += new System.EventHandler(this.txttaxvalue_TextChanged_1);
            this.txttaxvalue.Click += new System.EventHandler(this.txttaxvalue_Click);
            // 
            // txttaxrate
            // 
            this.txttaxrate.AutoSize = true;
            this.txttaxrate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttaxrate.Location = new System.Drawing.Point(431, 79);
            this.txttaxrate.Name = "txttaxrate";
            this.txttaxrate.Size = new System.Drawing.Size(74, 20);
            this.txttaxrate.TabIndex = 94;
            this.txttaxrate.Text = "Loading..";
            this.txttaxrate.TextChanged += new System.EventHandler(this.txttaxrate_TextChanged_1);
            this.txttaxrate.Click += new System.EventHandler(this.txttaxrate_Click);
            // 
            // txt_allowance
            // 
            this.txt_allowance.AutoSize = true;
            this.txt_allowance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_allowance.Location = new System.Drawing.Point(431, 39);
            this.txt_allowance.Name = "txt_allowance";
            this.txt_allowance.Size = new System.Drawing.Size(74, 20);
            this.txt_allowance.TabIndex = 93;
            this.txt_allowance.Text = "Loading..";
            this.txt_allowance.TextChanged += new System.EventHandler(this.txt_allowance_TextChanged_1);
            this.txt_allowance.Click += new System.EventHandler(this.txt_allowance_Click);
            // 
            // txtothrpay
            // 
            this.txtothrpay.AutoSize = true;
            this.txtothrpay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtothrpay.Location = new System.Drawing.Point(162, 257);
            this.txtothrpay.Name = "txtothrpay";
            this.txtothrpay.Size = new System.Drawing.Size(74, 20);
            this.txtothrpay.TabIndex = 92;
            this.txtothrpay.Text = "Loading..";
            this.txtothrpay.TextChanged += new System.EventHandler(this.txtothrpay_TextChanged_1);
            this.txtothrpay.Click += new System.EventHandler(this.txtothrpay_Click);
            // 
            // txtotrate
            // 
            this.txtotrate.AutoSize = true;
            this.txtotrate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtotrate.Location = new System.Drawing.Point(162, 217);
            this.txtotrate.Name = "txtotrate";
            this.txtotrate.Size = new System.Drawing.Size(74, 20);
            this.txtotrate.TabIndex = 91;
            this.txtotrate.Text = "Loading..";
            this.txtotrate.TextChanged += new System.EventHandler(this.txtotrate_TextChanged_1);
            this.txtotrate.Click += new System.EventHandler(this.txtotrate_Click);
            // 
            // txt_othr
            // 
            this.txt_othr.AutoSize = true;
            this.txt_othr.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_othr.Location = new System.Drawing.Point(162, 178);
            this.txt_othr.Name = "txt_othr";
            this.txt_othr.Size = new System.Drawing.Size(74, 20);
            this.txt_othr.TabIndex = 90;
            this.txt_othr.Text = "Loading..";
            this.txt_othr.TextChanged += new System.EventHandler(this.txt_othr_TextChanged_1);
            // 
            // txtnopay
            // 
            this.txtnopay.AutoSize = true;
            this.txtnopay.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnopay.Location = new System.Drawing.Point(162, 143);
            this.txtnopay.Name = "txtnopay";
            this.txtnopay.Size = new System.Drawing.Size(74, 20);
            this.txtnopay.TabIndex = 89;
            this.txtnopay.Text = "Loading..";
            this.txtnopay.TextChanged += new System.EventHandler(this.txtnopay_TextChanged);
            this.txtnopay.Click += new System.EventHandler(this.txtnopay_Click);
            // 
            // txtnopayleaves
            // 
            this.txtnopayleaves.AutoSize = true;
            this.txtnopayleaves.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnopayleaves.Location = new System.Drawing.Point(162, 104);
            this.txtnopayleaves.Name = "txtnopayleaves";
            this.txtnopayleaves.Size = new System.Drawing.Size(74, 20);
            this.txtnopayleaves.TabIndex = 88;
            this.txtnopayleaves.Text = "Loading..";
            this.txtnopayleaves.TextChanged += new System.EventHandler(this.txtnopayleaves_TextChanged_1);
            this.txtnopayleaves.Click += new System.EventHandler(this.txtnopayleaves_Click);
            // 
            // txtbasepayment
            // 
            this.txtbasepayment.AutoSize = true;
            this.txtbasepayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbasepayment.Location = new System.Drawing.Point(162, 67);
            this.txtbasepayment.Name = "txtbasepayment";
            this.txtbasepayment.Size = new System.Drawing.Size(74, 20);
            this.txtbasepayment.TabIndex = 18;
            this.txtbasepayment.Text = "Loading..";
            this.txtbasepayment.TextChanged += new System.EventHandler(this.txtbasepayment_TextChanged);
            this.txtbasepayment.Click += new System.EventHandler(this.txtbasepayment_Click);
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(321, 237);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(105, 20);
            this.label23.TabIndex = 86;
            this.label23.Text = "Gross salary :";
            this.label23.Click += new System.EventHandler(this.label23_Click);
            // 
            // txtpaydate
            // 
            this.txtpaydate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtpaydate.Location = new System.Drawing.Point(431, 149);
            this.txtpaydate.Name = "txtpaydate";
            this.txtpaydate.Size = new System.Drawing.Size(168, 26);
            this.txtpaydate.TabIndex = 85;
            this.txtpaydate.ValueChanged += new System.EventHandler(this.txtpaydate_ValueChanged);
            // 
            // label27
            // 
            this.label27.AutoSize = true;
            this.label27.Location = new System.Drawing.Point(321, 78);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(74, 20);
            this.label27.TabIndex = 82;
            this.label27.Text = "Tax rate :";
            this.label27.Click += new System.EventHandler(this.label27_Click);
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Location = new System.Drawing.Point(321, 153);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(79, 20);
            this.label28.TabIndex = 81;
            this.label28.Text = "Pay date :";
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.Location = new System.Drawing.Point(321, 189);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(85, 20);
            this.label29.TabIndex = 80;
            this.label29.Text = "Worker fk :";
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Location = new System.Drawing.Point(321, 119);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(83, 20);
            this.label30.TabIndex = 78;
            this.label30.Text = "Tax value :";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(9, 104);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(115, 20);
            this.label22.TabIndex = 68;
            this.label22.Text = "No pay leaves :";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(9, 217);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(112, 20);
            this.label31.TabIndex = 76;
            this.label31.Text = "Overtime rate :";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(9, 143);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(66, 20);
            this.label24.TabIndex = 64;
            this.label24.Text = "No pay :";
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Location = new System.Drawing.Point(9, 68);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(119, 20);
            this.label25.TabIndex = 62;
            this.label25.Text = "Base payment :";
            this.label25.Click += new System.EventHandler(this.label25_Click);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Location = new System.Drawing.Point(9, 33);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(31, 20);
            this.label26.TabIndex = 60;
            this.label26.Text = "Id :";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(9, 179);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(109, 20);
            this.label20.TabIndex = 14;
            this.label20.Text = "ovetrimehour :";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(321, 39);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(89, 20);
            this.label19.TabIndex = 17;
            this.label19.Text = "Allowance :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(9, 257);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(142, 20);
            this.label4.TabIndex = 13;
            this.label4.Text = "ovetrime payment :";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.label_tax_rate);
            this.groupBox6.Controls.Add(this.label33);
            this.groupBox6.Controls.Add(this.label_overtime_rate);
            this.groupBox6.Controls.Add(this.label17);
            this.groupBox6.Controls.Add(this.label18);
            this.groupBox6.Controls.Add(this.label_month_salary);
            this.groupBox6.Controls.Add(this.label_allowance);
            this.groupBox6.Controls.Add(this.label21);
            this.groupBox6.Location = new System.Drawing.Point(12, 283);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(257, 185);
            this.groupBox6.TabIndex = 10;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "salary";
            this.groupBox6.Enter += new System.EventHandler(this.groupBox6_Enter);
            // 
            // label_tax_rate
            // 
            this.label_tax_rate.AutoSize = true;
            this.label_tax_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_tax_rate.Location = new System.Drawing.Point(162, 133);
            this.label_tax_rate.Name = "label_tax_rate";
            this.label_tax_rate.Size = new System.Drawing.Size(74, 20);
            this.label_tax_rate.TabIndex = 9;
            this.label_tax_rate.Text = "Loading..";
            this.label_tax_rate.Click += new System.EventHandler(this.label_tax_rate_Click);
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label33.Location = new System.Drawing.Point(18, 133);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(86, 20);
            this.label33.TabIndex = 8;
            this.label33.Text = "Tax Rate:";
            // 
            // label_overtime_rate
            // 
            this.label_overtime_rate.AutoSize = true;
            this.label_overtime_rate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_overtime_rate.Location = new System.Drawing.Point(162, 101);
            this.label_overtime_rate.Name = "label_overtime_rate";
            this.label_overtime_rate.Size = new System.Drawing.Size(74, 20);
            this.label_overtime_rate.TabIndex = 7;
            this.label_overtime_rate.Text = "Loading..";
            this.label_overtime_rate.Click += new System.EventHandler(this.label_overtime_rate_Click);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(18, 32);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(136, 20);
            this.label17.TabIndex = 6;
            this.label17.Text = "Monthly Salary :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(18, 101);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(134, 20);
            this.label18.TabIndex = 3;
            this.label18.Text = "Overtime Rate :";
            // 
            // label_month_salary
            // 
            this.label_month_salary.AutoSize = true;
            this.label_month_salary.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_month_salary.Location = new System.Drawing.Point(162, 32);
            this.label_month_salary.Name = "label_month_salary";
            this.label_month_salary.Size = new System.Drawing.Size(78, 20);
            this.label_month_salary.TabIndex = 5;
            this.label_month_salary.Text = "Loading...";
            this.label_month_salary.Click += new System.EventHandler(this.label_month_salary_Click);
            // 
            // label_allowance
            // 
            this.label_allowance.AutoSize = true;
            this.label_allowance.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_allowance.Location = new System.Drawing.Point(162, 67);
            this.label_allowance.Name = "label_allowance";
            this.label_allowance.Size = new System.Drawing.Size(74, 20);
            this.label_allowance.TabIndex = 3;
            this.label_allowance.Text = "Loading..";
            this.label_allowance.Click += new System.EventHandler(this.label_allowance_Click);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label21.Location = new System.Drawing.Point(18, 67);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(100, 20);
            this.label21.TabIndex = 4;
            this.label21.Text = "Allowance :";
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(1043, 444);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 60;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(920, 444);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 59;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(1153, 444);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 58;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(824, 444);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 57;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // loadGridViewworkersalary
            // 
            this.loadGridViewworkersalary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.loadGridViewworkersalary.Location = new System.Drawing.Point(43, 483);
            this.loadGridViewworkersalary.Name = "loadGridViewworkersalary";
            this.loadGridViewworkersalary.RowHeadersWidth = 62;
            this.loadGridViewworkersalary.RowTemplate.Height = 28;
            this.loadGridViewworkersalary.Size = new System.Drawing.Size(1396, 215);
            this.loadGridViewworkersalary.TabIndex = 98;
            this.loadGridViewworkersalary.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            // 
            // label_weekend
            // 
            this.label_weekend.AutoSize = true;
            this.label_weekend.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label_weekend.Location = new System.Drawing.Point(213, 187);
            this.label_weekend.Name = "label_weekend";
            this.label_weekend.Size = new System.Drawing.Size(74, 20);
            this.label_weekend.TabIndex = 21;
            this.label_weekend.Text = "Loading..";
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(21, 187);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(94, 20);
            this.label32.TabIndex = 20;
            this.label32.Text = "Weekend :";
            // 
            // Worker_Salary_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.loadGridViewworkersalary);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Worker_Salary_interface";
            this.Text = " Worker Salary";
            this.Load += new System.EventHandler(this.Worker_Salary_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loadGridViewworkersalary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button findBtn;
        private System.Windows.Forms.DateTimePicker findStartDate;
        private System.Windows.Forms.DateTimePicker findEndDate;
        private System.Windows.Forms.TextBox findEmployeeIDBox;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label_address;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label_name;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label_id;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label_twh;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label_awd;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label_holiday;
        private System.Windows.Forms.Label label_monthly_leave;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label_awh;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label_overtime_rate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label_month_salary;
        private System.Windows.Forms.Label label_allowance;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label_nopayleaves;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label_othr;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.DateTimePicker txtpaydate;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.Label label_tax_rate;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label_permonthworkassaign;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label txttaxvalue;
        private System.Windows.Forms.Label txttaxrate;
        private System.Windows.Forms.Label txt_allowance;
        private System.Windows.Forms.Label txtothrpay;
        private System.Windows.Forms.Label txtotrate;
        private System.Windows.Forms.Label txt_othr;
        private System.Windows.Forms.Label txtnopay;
        private System.Windows.Forms.Label txtnopayleaves;
        private System.Windows.Forms.Label txtbasepayment;
        private System.Windows.Forms.Label txtworkerfk;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label txtgrosssalary;
        private System.Windows.Forms.DataGridView loadGridViewworkersalary;
        private System.Windows.Forms.Label label_monthcount;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label_weekend;
        private System.Windows.Forms.Label label32;
    }
}