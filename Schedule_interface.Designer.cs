namespace Grifindo_programming_
{
    partial class Schedule_interface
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
            this.txtdatetimeline = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.GridView_schedule = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtworkerfk = new System.Windows.Forms.ComboBox();
            this.txtst = new System.Windows.Forms.DateTimePicker();
            this.txtet = new System.Windows.Forms.DateTimePicker();
            this.txtdepartment = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GridView_schedule)).BeginInit();
            this.SuspendLayout();
            // 
            // txtdatetimeline
            // 
            this.txtdatetimeline.Location = new System.Drawing.Point(200, 168);
            this.txtdatetimeline.Name = "txtdatetimeline";
            this.txtdatetimeline.Size = new System.Drawing.Size(223, 26);
            this.txtdatetimeline.TabIndex = 88;
            this.txtdatetimeline.TextChanged += new System.EventHandler(this.txtdatetimeline_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(54, 171);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(102, 20);
            this.label6.TabIndex = 87;
            this.label6.Text = "Date timeline";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(68, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(77, 20);
            this.label5.TabIndex = 85;
            this.label5.Text = "Worker fk";
            // 
            // GridView_schedule
            // 
            this.GridView_schedule.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridView_schedule.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView_schedule.Location = new System.Drawing.Point(473, 66);
            this.GridView_schedule.Name = "GridView_schedule";
            this.GridView_schedule.RowHeadersWidth = 62;
            this.GridView_schedule.RowTemplate.Height = 28;
            this.GridView_schedule.Size = new System.Drawing.Size(594, 357);
            this.GridView_schedule.TabIndex = 84;
            this.GridView_schedule.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.GridView_schedule.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(253, 425);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 83;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(132, 425);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 82;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(368, 425);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 81;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(84, 316);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 20);
            this.label3.TabIndex = 77;
            this.label3.Text = "End time";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(78, 271);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 75;
            this.label2.Text = "Start time";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(34, 425);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 74;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(200, 66);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(223, 26);
            this.txtid.TabIndex = 73;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(133, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 72;
            this.label1.Text = "Id";
            // 
            // txtworkerfk
            // 
            this.txtworkerfk.FormattingEnabled = true;
            this.txtworkerfk.Location = new System.Drawing.Point(200, 216);
            this.txtworkerfk.Name = "txtworkerfk";
            this.txtworkerfk.Size = new System.Drawing.Size(223, 28);
            this.txtworkerfk.TabIndex = 89;
            this.txtworkerfk.SelectedIndexChanged += new System.EventHandler(this.txtsysemuserfk_SelectedIndexChanged);
            // 
            // txtst
            // 
            this.txtst.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtst.Location = new System.Drawing.Point(200, 275);
            this.txtst.Name = "txtst";
            this.txtst.Size = new System.Drawing.Size(223, 26);
            this.txtst.TabIndex = 90;
            this.txtst.ValueChanged += new System.EventHandler(this.txtst_ValueChanged);
            // 
            // txtet
            // 
            this.txtet.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtet.Location = new System.Drawing.Point(200, 322);
            this.txtet.Name = "txtet";
            this.txtet.Size = new System.Drawing.Size(223, 26);
            this.txtet.TabIndex = 91;
            this.txtet.ValueChanged += new System.EventHandler(this.txtet_ValueChanged);
            // 
            // txtdepartment
            // 
            this.txtdepartment.Location = new System.Drawing.Point(200, 120);
            this.txtdepartment.Name = "txtdepartment";
            this.txtdepartment.Size = new System.Drawing.Size(223, 26);
            this.txtdepartment.TabIndex = 93;
            this.txtdepartment.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(68, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 20);
            this.label4.TabIndex = 92;
            this.label4.Text = "department";
            // 
            // Schedule_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtdepartment);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtet);
            this.Controls.Add(this.txtst);
            this.Controls.Add(this.txtworkerfk);
            this.Controls.Add(this.txtdatetimeline);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.GridView_schedule);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Schedule_interface";
            this.Text = "Schedule_interface";
            this.Load += new System.EventHandler(this.Schedule_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridView_schedule)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtdatetimeline;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView GridView_schedule;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox txtworkerfk;
        private System.Windows.Forms.DateTimePicker txtst;
        private System.Windows.Forms.DateTimePicker txtet;
        private System.Windows.Forms.TextBox txtdepartment;
        private System.Windows.Forms.Label label4;
    }
}