namespace Grifindo_programming_
{
    partial class Structure_interface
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
            this.GridViewstructure = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtdaterange = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtsystemuserfk = new System.Windows.Forms.ComboBox();
            this.txtstartdate = new System.Windows.Forms.DateTimePicker();
            this.txtenddate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.GridViewstructure)).BeginInit();
            this.SuspendLayout();
            // 
            // GridViewstructure
            // 
            this.GridViewstructure.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.GridViewstructure.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GridViewstructure.Location = new System.Drawing.Point(480, 77);
            this.GridViewstructure.Name = "GridViewstructure";
            this.GridViewstructure.RowHeadersWidth = 62;
            this.GridViewstructure.RowTemplate.Height = 28;
            this.GridViewstructure.Size = new System.Drawing.Size(594, 357);
            this.GridViewstructure.TabIndex = 36;
            this.GridViewstructure.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GridViewstructure_CellClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(247, 354);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 35;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(124, 354);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 34;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(359, 354);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 33;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(135, 183);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(80, 20);
            this.label3.TabIndex = 31;
            this.label3.Text = "Start date";
            // 
            // txtdaterange
            // 
            this.txtdaterange.Location = new System.Drawing.Point(237, 127);
            this.txtdaterange.Name = "txtdaterange";
            this.txtdaterange.Size = new System.Drawing.Size(197, 26);
            this.txtdaterange.TabIndex = 30;
            this.txtdaterange.TextChanged += new System.EventHandler(this.txtdaterange_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(126, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 20);
            this.label2.TabIndex = 29;
            this.label2.Text = "Date range";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(31, 354);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(84, 33);
            this.savebtn.TabIndex = 28;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(237, 74);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(197, 26);
            this.txtid.TabIndex = 27;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(192, 74);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 26;
            this.label1.Text = "Id";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(141, 233);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 20);
            this.label4.TabIndex = 37;
            this.label4.Text = "End date";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(109, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 20);
            this.label5.TabIndex = 39;
            this.label5.Text = "System user fk";
            // 
            // txtsystemuserfk
            // 
            this.txtsystemuserfk.FormattingEnabled = true;
            this.txtsystemuserfk.Location = new System.Drawing.Point(234, 281);
            this.txtsystemuserfk.Name = "txtsystemuserfk";
            this.txtsystemuserfk.Size = new System.Drawing.Size(200, 28);
            this.txtsystemuserfk.TabIndex = 40;
            this.txtsystemuserfk.SelectedIndexChanged += new System.EventHandler(this.txtsysemuserfk_SelectedIndexChanged);
            // 
            // txtstartdate
            // 
            this.txtstartdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtstartdate.Location = new System.Drawing.Point(234, 177);
            this.txtstartdate.Name = "txtstartdate";
            this.txtstartdate.Size = new System.Drawing.Size(200, 26);
            this.txtstartdate.TabIndex = 41;
            this.txtstartdate.ValueChanged += new System.EventHandler(this.txtstartdate_ValueChanged);
            // 
            // txtenddate
            // 
            this.txtenddate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtenddate.Location = new System.Drawing.Point(234, 228);
            this.txtenddate.Name = "txtenddate";
            this.txtenddate.Size = new System.Drawing.Size(200, 26);
            this.txtenddate.TabIndex = 42;
            this.txtenddate.ValueChanged += new System.EventHandler(this.txtenddate_ValueChanged);
            // 
            // Structure_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtenddate);
            this.Controls.Add(this.txtstartdate);
            this.Controls.Add(this.txtsystemuserfk);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.GridViewstructure);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtdaterange);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Structure_interface";
            this.Text = "Structure_interface";
            this.Load += new System.EventHandler(this.Structure_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GridViewstructure)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GridViewstructure;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtdaterange;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox txtsystemuserfk;
        private System.Windows.Forms.DateTimePicker txtstartdate;
        private System.Windows.Forms.DateTimePicker txtenddate;
    }
}