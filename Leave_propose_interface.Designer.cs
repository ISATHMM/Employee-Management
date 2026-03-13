namespace Grifindo_programming_
{
    partial class Leave_propose_interface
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
            this.leaveproposeGridView = new System.Windows.Forms.DataGridView();
            this.updatebtn = new System.Windows.Forms.Button();
            this.deletebtn = new System.Windows.Forms.Button();
            this.clearbtn = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.savebtn = new System.Windows.Forms.Button();
            this.txtid = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpurpose = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtworkerfk = new System.Windows.Forms.ComboBox();
            this.txtleavedate = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.leaveproposeGridView)).BeginInit();
            this.SuspendLayout();
            // 
            // leaveproposeGridView
            // 
            this.leaveproposeGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.leaveproposeGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.leaveproposeGridView.Location = new System.Drawing.Point(480, 77);
            this.leaveproposeGridView.Name = "leaveproposeGridView";
            this.leaveproposeGridView.RowHeadersWidth = 62;
            this.leaveproposeGridView.RowTemplate.Height = 28;
            this.leaveproposeGridView.Size = new System.Drawing.Size(685, 357);
            this.leaveproposeGridView.TabIndex = 38;
            this.leaveproposeGridView.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.leaveproposeGridView_CellClick);
            this.leaveproposeGridView.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.leaveproposeGridView_CellContentClick);
            // 
            // updatebtn
            // 
            this.updatebtn.Location = new System.Drawing.Point(265, 401);
            this.updatebtn.Name = "updatebtn";
            this.updatebtn.Size = new System.Drawing.Size(89, 33);
            this.updatebtn.TabIndex = 37;
            this.updatebtn.Text = "Update";
            this.updatebtn.UseVisualStyleBackColor = true;
            this.updatebtn.Click += new System.EventHandler(this.updatebtn_Click);
            // 
            // deletebtn
            // 
            this.deletebtn.Location = new System.Drawing.Point(138, 401);
            this.deletebtn.Name = "deletebtn";
            this.deletebtn.Size = new System.Drawing.Size(100, 33);
            this.deletebtn.TabIndex = 36;
            this.deletebtn.Text = "Delete";
            this.deletebtn.UseVisualStyleBackColor = true;
            this.deletebtn.Click += new System.EventHandler(this.deletebtn_Click);
            // 
            // clearbtn
            // 
            this.clearbtn.Location = new System.Drawing.Point(373, 401);
            this.clearbtn.Name = "clearbtn";
            this.clearbtn.Size = new System.Drawing.Size(75, 33);
            this.clearbtn.TabIndex = 35;
            this.clearbtn.Text = "Clear";
            this.clearbtn.UseVisualStyleBackColor = true;
            this.clearbtn.Click += new System.EventHandler(this.clearbtn_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(161, 227);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(77, 20);
            this.label4.TabIndex = 33;
            this.label4.Text = "Worker fk";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(150, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 20);
            this.label2.TabIndex = 29;
            this.label2.Text = "Leave date";
            // 
            // savebtn
            // 
            this.savebtn.Location = new System.Drawing.Point(31, 405);
            this.savebtn.Name = "savebtn";
            this.savebtn.Size = new System.Drawing.Size(75, 33);
            this.savebtn.TabIndex = 28;
            this.savebtn.Text = "Save";
            this.savebtn.UseVisualStyleBackColor = true;
            this.savebtn.Click += new System.EventHandler(this.savebtn_Click);
            // 
            // txtid
            // 
            this.txtid.Location = new System.Drawing.Point(254, 83);
            this.txtid.Name = "txtid";
            this.txtid.Size = new System.Drawing.Size(100, 26);
            this.txtid.TabIndex = 27;
            this.txtid.TextChanged += new System.EventHandler(this.txtid_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(215, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(23, 20);
            this.label1.TabIndex = 26;
            this.label1.Text = "Id";
            // 
            // txtpurpose
            // 
            this.txtpurpose.Location = new System.Drawing.Point(254, 171);
            this.txtpurpose.Name = "txtpurpose";
            this.txtpurpose.Size = new System.Drawing.Size(100, 26);
            this.txtpurpose.TabIndex = 42;
            this.txtpurpose.TextChanged += new System.EventHandler(this.txtpurpose_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(170, 177);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 20);
            this.label6.TabIndex = 41;
            this.label6.Text = "Purpose";
            // 
            // txtworkerfk
            // 
            this.txtworkerfk.FormattingEnabled = true;
            this.txtworkerfk.Location = new System.Drawing.Point(254, 224);
            this.txtworkerfk.Name = "txtworkerfk";
            this.txtworkerfk.Size = new System.Drawing.Size(100, 28);
            this.txtworkerfk.TabIndex = 43;
            this.txtworkerfk.SelectedIndexChanged += new System.EventHandler(this.txtworkerfk_SelectedIndexChanged);
            // 
            // txtleavedate
            // 
            this.txtleavedate.Location = new System.Drawing.Point(254, 126);
            this.txtleavedate.Name = "txtleavedate";
            this.txtleavedate.Size = new System.Drawing.Size(100, 26);
            this.txtleavedate.TabIndex = 44;
            this.txtleavedate.ValueChanged += new System.EventHandler(this.txtlst_ValueChanged);
            // 
            // Leave_propose_interface
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1451, 710);
            this.Controls.Add(this.txtleavedate);
            this.Controls.Add(this.txtworkerfk);
            this.Controls.Add(this.txtpurpose);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.leaveproposeGridView);
            this.Controls.Add(this.updatebtn);
            this.Controls.Add(this.deletebtn);
            this.Controls.Add(this.clearbtn);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.savebtn);
            this.Controls.Add(this.txtid);
            this.Controls.Add(this.label1);
            this.Name = "Leave_propose_interface";
            this.Text = "Leave_propose_interface";
            this.Load += new System.EventHandler(this.Leave_propose_interface_Load);
            ((System.ComponentModel.ISupportInitialize)(this.leaveproposeGridView)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView leaveproposeGridView;
        private System.Windows.Forms.Button updatebtn;
        private System.Windows.Forms.Button deletebtn;
        private System.Windows.Forms.Button clearbtn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button savebtn;
        private System.Windows.Forms.TextBox txtid;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpurpose;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox txtworkerfk;
        private System.Windows.Forms.DateTimePicker txtleavedate;
    }
}