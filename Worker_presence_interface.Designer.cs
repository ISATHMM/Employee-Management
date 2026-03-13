namespace Grifindo_programming_
{
    partial class Worker_presence_interface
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
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.GridView_presence = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtworkerfk = new System.Windows.Forms.ComboBox();
            this.txtintime = new System.Windows.Forms.DateTimePicker();
            this.txtouttime = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtworkingday = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.GridView_presence)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(0, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 20);
            this.label6.TabIndex = 102;
            this.label6.Text = "Working day";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 216);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(73, 20);
            this.label5.TabIndex = 100;
            this.label5.Text = "worker fk";
            // 
            // GridView_presence
            // 
            this.GridView_presence.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridView_presence.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView_presence.Location = new System.Drawing.Point(435, 23);
            this.GridView_presence.Name = "GridView_presence";
            this.GridView_presence.RowHeadersWidth = 62;
            this.GridView_presence.RowTemplate.Height = 28;
            this.GridView_presence.Size = new System.Drawing.Size(1004, 410);
            this.GridView_presence.TabIndex = 99;
            this.GridView_presence.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridView_presence_CellClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(112, 465);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 98;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(311, 465);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 97;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(221, 465);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 96;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(14, 465);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 91;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(115, 23);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(296, 26);
            this.txtid.TabIndex = 90;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(73, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 89;
            this.label1.Text = "Id";
            // 
            // txtworkerfk
            // 
            this.txtworkerfk.FormattingEnabled = true;
            this.txtworkerfk.Location = new System.Drawing.Point(115, 208);
            this.txtworkerfk.Name = "txtworkerfk";
            this.txtworkerfk.Size = new System.Drawing.Size(296, 28);
            this.txtworkerfk.TabIndex = 104;
            this.txtworkerfk.SelectedIndexChanged += new System.EventHandler(this.txtworkerfk_SelectedIndexChanged);
            // 
            // txtintime
            // 
            this.txtintime.CustomFormat = "MM/dd/yyyy hh:mm";
            this.txtintime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtintime.Location = new System.Drawing.Point(115, 125);
            this.txtintime.Name = "txtintime";
            this.txtintime.Size = new System.Drawing.Size(296, 26);
            this.txtintime.TabIndex = 105;
            this.txtintime.ValueChanged += new System.EventHandler(this.txtintime_ValueChanged);
            // 
            // txtouttime
            // 
            this.txtouttime.CustomFormat = "MM/dd/yyyy hh:mm";
            this.txtouttime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.txtouttime.Location = new System.Drawing.Point(115, 167);
            this.txtouttime.Name = "txtouttime";
            this.txtouttime.Size = new System.Drawing.Size(296, 26);
            this.txtouttime.TabIndex = 106;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(41, 125);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 20);
            this.label2.TabIndex = 107;
            this.label2.Text = "in time";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 20);
            this.label3.TabIndex = 108;
            this.label3.Text = "out time";
            // 
            // txtworkingday
            // 
            this.txtworkingday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtworkingday.Location = new System.Drawing.Point(115, 74);
            this.txtworkingday.Name = "txtworkingday";
            this.txtworkingday.Size = new System.Drawing.Size(296, 26);
            this.txtworkingday.TabIndex = 109;
            this.txtworkingday.ValueChanged += new System.EventHandler(this.txtworkingday_ValueChanged);
            // 
            // Worker_presence_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtworkingday);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtouttime);
            this.Controls.Add(this.txtintime);
            this.Controls.Add(this.txtworkerfk);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.GridView_presence);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Worker_presence_interface";
            this.Text = "Worker_presence";
            this.Load += new System.EventHandler(this.Worker_presence_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridView_presence)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView GridView_presence;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox txtworkerfk;
        private System.Windows.Forms.DateTimePicker txtintime;
        private System.Windows.Forms.DateTimePicker txtouttime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker txtworkingday;
    }
}