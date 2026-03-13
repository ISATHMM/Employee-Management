namespace Grifindo_programming_
{
    partial class Report_interface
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
            this.GridView_report = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.txtreport = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtreportyear = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpaymentfk = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.GridView_report)).BeginInit();
            this.SuspendLayout();
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(55, 231);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(88, 20);
            this.label6.TabIndex = 87;
            this.label6.Text = "Payment fk";
            // 
            // GridView_report
            // 
            this.GridView_report.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridView_report.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridView_report.Location = new System.Drawing.Point(495, 72);
            this.GridView_report.Name = "GridView_report";
            this.GridView_report.RowHeadersWidth = 62;
            this.GridView_report.RowTemplate.Height = 28;
            this.GridView_report.Size = new System.Drawing.Size(594, 357);
            this.GridView_report.TabIndex = 84;
            this.GridView_report.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridView_report_CellClick);
            this.GridView_report.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridView_report_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(595, 451);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 83;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(489, 451);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 82;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(690, 451);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 81;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // txtreport
            // 
            this.txtreport.Location = new System.Drawing.Point(167, 192);
            this.txtreport.Name = "txtreport";
            this.txtreport.Size = new System.Drawing.Size(223, 26);
            this.txtreport.TabIndex = 78;
            this.txtreport.TextChanged += new System.EventHandler(this.txtreport_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(85, 192);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 77;
            this.label3.Text = "Report";
            // 
            // txtreportyear
            // 
            this.txtreportyear.Location = new System.Drawing.Point(167, 156);
            this.txtreportyear.Name = "txtreportyear";
            this.txtreportyear.Size = new System.Drawing.Size(223, 26);
            this.txtreportyear.TabIndex = 76;
            this.txtreportyear.TextChanged += new System.EventHandler(this.txtreportyear_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(51, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 20);
            this.label2.TabIndex = 75;
            this.label2.Text = "Report year";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(404, 451);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 74;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(167, 123);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(223, 26);
            this.txtid.TabIndex = 73;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(120, 126);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 72;
            this.label1.Text = "Id";
            // 
            // txtpaymentfk
            // 
            this.txtpaymentfk.FormattingEnabled = true;
            this.txtpaymentfk.Location = new System.Drawing.Point(167, 231);
            this.txtpaymentfk.Name = "txtpaymentfk";
            this.txtpaymentfk.Size = new System.Drawing.Size(121, 28);
            this.txtpaymentfk.TabIndex = 88;
            this.txtpaymentfk.SelectedIndexChanged += new System.EventHandler(this.txtpaymentfk_SelectedIndexChanged);
            // 
            // Report_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtpaymentfk);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.GridView_report);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.txtreport);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtreportyear);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Report_interface";
            this.Text = "Report_interface";
            this.Load += new System.EventHandler(this.Report_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridView_report)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView GridView_report;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtreportyear;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox txtpaymentfk;
        private System.Windows.Forms.TextBox txtreport;
    }
}