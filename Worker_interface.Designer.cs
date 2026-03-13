namespace Grifindo_programming_
{
    partial class Worker_interface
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
            this.txtmonthlysalary = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.GridView_worker = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtsysemuserfk = new System.Windows.Forms.ComboBox();
            this.txtallowance = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtovertimerateforhour = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GridView_worker)).BeginInit();
            this.SuspendLayout();
            // 
            // txtmonthlysalary
            // 
            this.txtmonthlysalary.Location = new System.Drawing.Point(173, 140);
            this.txtmonthlysalary.Name = "txtmonthlysalary";
            this.txtmonthlysalary.Size = new System.Drawing.Size(101, 26);
            this.txtmonthlysalary.TabIndex = 103;
            this.txtmonthlysalary.TextChanged += new System.EventHandler(this.txtmonthlysalary_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(56, 143);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 20);
            this.label6.TabIndex = 102;
            this.label6.Text = "Monthly salary";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(51, 252);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 20);
            this.label5.TabIndex = 100;
            this.label5.Text = "System user fk";
            // 
            // GridView_worker
            // 
            this.GridView_worker.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridView_worker.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView_worker.Location = new System.Drawing.Point(280, 35);
            this.GridView_worker.Name = "GridView_worker";
            this.GridView_worker.RowHeadersWidth = 62;
            this.GridView_worker.RowTemplate.Height = 28;
            this.GridView_worker.Size = new System.Drawing.Size(1159, 357);
            this.GridView_worker.TabIndex = 99;
            this.GridView_worker.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridView_worker_CellClick);
            this.GridView_worker.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridView_worker_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(239, 415);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 98;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(117, 415);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 97;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(351, 415);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 96;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // txtaddress
            // 
            this.txtaddress.Location = new System.Drawing.Point(173, 104);
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(101, 26);
            this.txtaddress.TabIndex = 95;
            this.txtaddress.TextChanged += new System.EventHandler(this.txtaddress_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(97, 104);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 20);
            this.label3.TabIndex = 94;
            this.label3.Text = "Address";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(173, 68);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(101, 26);
            this.txtname.TabIndex = 93;
            this.txtname.TextChanged += new System.EventHandler(this.txtname_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(114, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 92;
            this.label2.Text = "Name";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(25, 415);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 91;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(173, 35);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(101, 26);
            this.txtid.TabIndex = 90;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(142, 38);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 89;
            this.label1.Text = "Id";
            // 
            // txtsysemuserfk
            // 
            this.txtsysemuserfk.FormattingEnabled = true;
            this.txtsysemuserfk.Location = new System.Drawing.Point(173, 252);
            this.txtsysemuserfk.Name = "txtsysemuserfk";
            this.txtsysemuserfk.Size = new System.Drawing.Size(101, 28);
            this.txtsysemuserfk.TabIndex = 108;
            this.txtsysemuserfk.SelectedIndexChanged += new System.EventHandler(this.txtsysemuserfk_SelectedIndexChanged);
            // 
            // txtallowance
            // 
            this.txtallowance.Location = new System.Drawing.Point(173, 210);
            this.txtallowance.Name = "txtallowance";
            this.txtallowance.Size = new System.Drawing.Size(101, 26);
            this.txtallowance.TabIndex = 112;
            this.txtallowance.TextChanged += new System.EventHandler(this.txtallowance_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(84, 213);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(81, 20);
            this.label4.TabIndex = 111;
            this.label4.Text = "Allowance";
            // 
            // txtovertimerateforhour
            // 
            this.txtovertimerateforhour.Location = new System.Drawing.Point(173, 174);
            this.txtovertimerateforhour.Name = "txtovertimerateforhour";
            this.txtovertimerateforhour.Size = new System.Drawing.Size(101, 26);
            this.txtovertimerateforhour.TabIndex = 110;
            this.txtovertimerateforhour.TextChanged += new System.EventHandler(this.txtovertimerateforhour_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(2, 174);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(163, 20);
            this.label7.TabIndex = 109;
            this.label7.Text = "Overtime rate for hour";
            // 
            // Worker_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtallowance);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtovertimerateforhour);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtsysemuserfk);
            this.Controls.Add(this.txtmonthlysalary);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.GridView_worker);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.txtaddress);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Worker_interface";
            this.Text = "Worker_interface";
            this.Load += new System.EventHandler(this.Worker_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridView_worker)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtmonthlysalary;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView GridView_worker;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox txtsysemuserfk;
        private System.Windows.Forms.TextBox txtallowance;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtovertimerateforhour;
        private System.Windows.Forms.Label label7;
    }
}