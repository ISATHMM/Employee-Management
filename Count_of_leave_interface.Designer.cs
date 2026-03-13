namespace Grifindo_programming_
{
    partial class Count_of_leave_interface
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
            this.countofleaveGridView = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtworkerfk = new System.Windows.Forms.ComboBox();
            this.txtmontlyleaves = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.countofleaveGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // countofleaveGridView
            // 
            this.countofleaveGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.countofleaveGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.countofleaveGridView.Location = new System.Drawing.Point(507, 12);
            this.countofleaveGridView.Name = "countofleaveGridView";
            this.countofleaveGridView.RowHeadersWidth = 62;
            this.countofleaveGridView.RowTemplate.Height = 28;
            this.countofleaveGridView.Size = new System.Drawing.Size(839, 357);
            this.countofleaveGridView.TabIndex = 25;
            this.countofleaveGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.countofleaveGridView_CellClick);
            this.countofleaveGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(250, 354);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 24;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(127, 354);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 23;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(360, 354);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 22;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(150, 226);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 18;
            this.label3.Text = "Worker fk";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(114, 170);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "Monthly leaves";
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
            this.txtid.Location = new System.Drawing.Point(278, 117);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(100, 26);
            this.txtid.TabIndex = 14;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(201, 117);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 13;
            this.label1.Text = "Id";
            // 
            // txtworkerfk
            // 
            this.txtworkerfk.FormattingEnabled = true;
            this.txtworkerfk.Location = new System.Drawing.Point(278, 226);
            this.txtworkerfk.Name = "txtworkerfk";
            this.txtworkerfk.Size = new System.Drawing.Size(121, 28);
            this.txtworkerfk.TabIndex = 26;
            this.txtworkerfk.SelectedIndexChanged += new System.EventHandler(this.txtworkerfk_SelectedIndexChanged);
            // 
            // txtmontlyleaves
            // 
            this.txtmontlyleaves.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.txtmontlyleaves.Location = new System.Drawing.Point(278, 170);
            this.txtmontlyleaves.Name = "txtmontlyleaves";
            this.txtmontlyleaves.Size = new System.Drawing.Size(100, 26);
            this.txtmontlyleaves.TabIndex = 27;
            this.txtmontlyleaves.ValueChanged += new System.EventHandler(this.txtmontlyleaves_ValueChanged);
            // 
            // Count_of_leave_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtmontlyleaves);
            this.Controls.Add(this.txtworkerfk);
            this.Controls.Add(this.countofleaveGridView);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Count_of_leave_interface";
            this.Text = "Count_of_leave_interface";
            this.Load += new System.EventHandler(this.Count_of_leave_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.countofleaveGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView countofleaveGridView;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox txtworkerfk;
        private System.Windows.Forms.DateTimePicker txtmontlyleaves;
    }
}