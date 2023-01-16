namespace smart_house
{
    partial class adminComp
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
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // CommTextBoxAdmin
            // 
            this.CommTextBoxAdmin.Location = new System.Drawing.Point(252, 348);
            this.CommTextBoxAdmin.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.CommTextBoxAdmin.Name = "CommTextBoxAdmin";
            this.CommTextBoxAdmin.Size = new System.Drawing.Size(148, 31);
            this.CommTextBoxAdmin.TabIndex = 21;
            // 
            // AdminComboProblem
            // 
            this.AdminComboProblem.FormattingEnabled = true;
            this.AdminComboProblem.Location = new System.Drawing.Point(252, 215);
            this.AdminComboProblem.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.AdminComboProblem.Name = "AdminComboProblem";
            this.AdminComboProblem.Size = new System.Drawing.Size(180, 33);
            this.AdminComboProblem.TabIndex = 19;
            this.AdminComboProblem.SelectedIndexChanged += new System.EventHandler(this.AdminComboProblem_SelectedIndexChanged);
            // 
            // AdminComboPerson
            // 
            this.AdminComboPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.AdminComboPerson.FormattingEnabled = true;
            this.AdminComboPerson.Location = new System.Drawing.Point(252, 137);
            this.AdminComboPerson.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.AdminComboPerson.Name = "AdminComboPerson";
            this.AdminComboPerson.Size = new System.Drawing.Size(180, 33);
            this.AdminComboPerson.TabIndex = 18;
            // 
            // enterAdmin
            // 
            this.enterAdmin.Location = new System.Drawing.Point(1000, 565);
            this.enterAdmin.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.enterAdmin.Name = "enterAdmin";
            this.enterAdmin.Size = new System.Drawing.Size(112, 87);
            this.enterAdmin.TabIndex = 17;
            this.enterAdmin.Text = "Enter";
            this.enterAdmin.UseVisualStyleBackColor = true;
            this.enterAdmin.Click += new System.EventHandler(this.enterAdmin_Click);
            // 
            // backAdmin
            // 
            this.backAdmin.Location = new System.Drawing.Point(812, 565);
            this.backAdmin.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.backAdmin.Name = "backAdmin";
            this.backAdmin.Size = new System.Drawing.Size(112, 88);
            this.backAdmin.TabIndex = 16;
            this.backAdmin.Text = "Go Back";
            this.backAdmin.UseVisualStyleBackColor = true;
            this.backAdmin.Click += new System.EventHandler(this.backAdmin_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(472, 50);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(275, 42);
            this.label5.TabIndex = 15;
            this.label5.Text = "Add Complaint";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(88, 348);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 25);
            this.label4.TabIndex = 14;
            this.label4.Text = "Comment";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(88, 288);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 25);
            this.label3.TabIndex = 13;
            this.label3.Text = "Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(88, 229);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 12;
            this.label2.Text = "Problem:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(88, 140);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "Person involved:";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(153, 281);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 31);
            this.dateTimePicker1.TabIndex = 22;
            // 
            // adminComp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 704);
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
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "adminComp";
            this.Text = "adminComp";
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
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}