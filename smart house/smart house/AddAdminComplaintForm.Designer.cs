namespace smart_house
{
    partial class AddAdminComplaintForm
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
            this.CommTextBoxAdmin = new System.Windows.Forms.TextBox();
            this.AdminComboProblem = new System.Windows.Forms.ComboBox();
            this.AdminComboPerson = new System.Windows.Forms.ComboBox();
            this.enterAdmin = new System.Windows.Forms.Button();
            this.backAdmin = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CommTextBoxAdmin
            // 
            this.CommTextBoxAdmin.Location = new System.Drawing.Point(127, 154);
            this.CommTextBoxAdmin.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.CommTextBoxAdmin.Multiline = true;
            this.CommTextBoxAdmin.Name = "CommTextBoxAdmin";
            this.CommTextBoxAdmin.Size = new System.Drawing.Size(92, 42);
            this.CommTextBoxAdmin.TabIndex = 21;
            // 
            // AdminComboProblem
            // 
            this.AdminComboProblem.FormattingEnabled = true;
            this.AdminComboProblem.Location = new System.Drawing.Point(127, 59);
            this.AdminComboProblem.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.AdminComboProblem.Name = "AdminComboProblem";
            this.AdminComboProblem.Size = new System.Drawing.Size(92, 21);
            this.AdminComboProblem.TabIndex = 19;
            // 
            // AdminComboPerson
            // 
            this.AdminComboPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdminComboPerson.FormattingEnabled = true;
            this.AdminComboPerson.Location = new System.Drawing.Point(127, 94);
            this.AdminComboPerson.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.AdminComboPerson.Name = "AdminComboPerson";
            this.AdminComboPerson.Size = new System.Drawing.Size(92, 21);
            this.AdminComboPerson.TabIndex = 18;
            this.AdminComboPerson.SelectedIndexChanged += new System.EventHandler(this.AdminComboPerson_SelectedIndexChanged);
            // 
            // enterAdmin
            // 
            this.enterAdmin.Location = new System.Drawing.Point(150, 216);
            this.enterAdmin.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.enterAdmin.Name = "enterAdmin";
            this.enterAdmin.Size = new System.Drawing.Size(69, 46);
            this.enterAdmin.TabIndex = 17;
            this.enterAdmin.Text = "Enter";
            this.enterAdmin.UseVisualStyleBackColor = true;
            this.enterAdmin.Click += new System.EventHandler(this.enterAdmin_Click);
            // 
            // backAdmin
            // 
            this.backAdmin.Location = new System.Drawing.Point(34, 216);
            this.backAdmin.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.backAdmin.Name = "backAdmin";
            this.backAdmin.Size = new System.Drawing.Size(69, 46);
            this.backAdmin.TabIndex = 16;
            this.backAdmin.Text = "Go Back";
            this.backAdmin.UseVisualStyleBackColor = true;
            this.backAdmin.Click += new System.EventHandler(this.backAdmin_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(20, 10);
            this.label5.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(218, 25);
            this.label5.TabIndex = 15;
            this.label5.Text = "Add Admin Complaint";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(31, 157);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Comment:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(32, 123);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 62);
            this.label2.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 13);
            this.label2.TabIndex = 12;
            this.label2.Text = "Problem:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(127, 120);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(92, 20);
            this.dateTimePicker1.TabIndex = 22;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(31, 94);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(86, 13);
            this.label6.TabIndex = 23;
            this.label6.Text = "People involved:";
            // 
            // AddAdminComplaintForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(257, 290);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.CommTextBoxAdmin);
            this.Controls.Add(this.AdminComboProblem);
            this.Controls.Add(this.AdminComboPerson);
            this.Controls.Add(this.enterAdmin);
            this.Controls.Add(this.backAdmin);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(1, 2, 1, 2);
            this.Name = "AddAdminComplaintForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Add Admin Complaint";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.adminComp_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox CommTextBoxAdmin;
        private System.Windows.Forms.ComboBox AdminComboProblem;
        private System.Windows.Forms.ComboBox AdminComboPerson;
        private System.Windows.Forms.Button enterAdmin;
        private System.Windows.Forms.Button backAdmin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label6;
    }
}