namespace Grifindo_programming_
{
    partial class Holiday_interface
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
            this.loadGridViewholiday = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtholiday = new System.Windows.Forms.DateTimePicker();
            this.txtsystemuserfk = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.loadGridViewholiday)).BeginInit();
            this.SuspendLayout();
            // 
            // loadGridViewholiday
            // 
            this.loadGridViewholiday.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.loadGridViewholiday.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.loadGridViewholiday.Location = new System.Drawing.Point(499, 30);
            this.loadGridViewholiday.Name = "loadGridViewholiday";
            this.loadGridViewholiday.RowHeadersWidth = 62;
            this.loadGridViewholiday.RowTemplate.Height = 28;
            this.loadGridViewholiday.Size = new System.Drawing.Size(594, 357);
            this.loadGridViewholiday.TabIndex = 25;
            this.loadGridViewholiday.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.loadGridViewholiday_CellClick);
            this.loadGridViewholiday.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.loadGridView_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(243, 354);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 24;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(130, 354);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 23;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(352, 354);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 22;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(148, 235);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 20);
            this.label4.TabIndex = 20;
            this.label4.Text = "System user fk";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(201, 187);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(61, 20);
            this.label3.TabIndex = 18;
            this.label3.Text = "Holiday";
            // 
            // txtname
            // 
            this.txtname.Location = new System.Drawing.Point(278, 131);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(171, 26);
            this.txtname.TabIndex = 17;
            this.txtname.TextChanged += new System.EventHandler(this.txtname_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(211, 131);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "Name";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(31, 354);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 15;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(278, 78);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(171, 26);
            this.txtid.TabIndex = 14;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(239, 78);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Id";
            // 
            // txtholiday
            // 
            this.txtholiday.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtholiday.Location = new System.Drawing.Point(278, 182);
            this.txtholiday.Name = "txtholiday";
            this.txtholiday.Size = new System.Drawing.Size(171, 26);
            this.txtholiday.TabIndex = 27;
            this.txtholiday.ValueChanged += new System.EventHandler(this.txtholiday_ValueChanged);
            // 
            // txtsystemuserfk
            // 
            this.txtsystemuserfk.FormattingEnabled = true;
            this.txtsystemuserfk.Location = new System.Drawing.Point(278, 226);
            this.txtsystemuserfk.Name = "txtsystemuserfk";
            this.txtsystemuserfk.Size = new System.Drawing.Size(171, 28);
            this.txtsystemuserfk.TabIndex = 26;
            this.txtsystemuserfk.SelectedIndexChanged += new System.EventHandler(this.txtsystemuserfk_SelectedIndexChanged);
            // 
            // Holiday_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtholiday);
            this.Controls.Add(this.txtsystemuserfk);
            this.Controls.Add(this.loadGridViewholiday);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Holiday_interface";
            this.Text = "holiday_interface";
            this.Load += new System.EventHandler(this.Holiday_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.loadGridViewholiday)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView loadGridViewholiday;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker txtholiday;
        private System.Windows.Forms.ComboBox txtsystemuserfk;
    }
}