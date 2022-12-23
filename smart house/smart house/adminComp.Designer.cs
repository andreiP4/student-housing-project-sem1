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
            this.DateTextBoxAdmin = new System.Windows.Forms.TextBox();
            this.AdminComboProblem = new System.Windows.Forms.ComboBox();
            this.AdminComboPerson = new System.Windows.Forms.ComboBox();
            this.enterAdmin = new System.Windows.Forms.Button();
            this.backAdmin = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // CommTextBoxAdmin
            // 
            this.CommTextBoxAdmin.Location = new System.Drawing.Point(168, 223);
            this.CommTextBoxAdmin.Name = "CommTextBoxAdmin";
            this.CommTextBoxAdmin.Size = new System.Drawing.Size(100, 22);
            this.CommTextBoxAdmin.TabIndex = 21;
            // 
            // DateTextBoxAdmin
            // 
            this.DateTextBoxAdmin.Location = new System.Drawing.Point(168, 184);
            this.DateTextBoxAdmin.Name = "DateTextBoxAdmin";
            this.DateTextBoxAdmin.Size = new System.Drawing.Size(100, 22);
            this.DateTextBoxAdmin.TabIndex = 20;
            // 
            // AdminComboProblem
            // 
            this.AdminComboProblem.FormattingEnabled = true;
            this.AdminComboProblem.Location = new System.Drawing.Point(168, 138);
            this.AdminComboProblem.Name = "AdminComboProblem";
            this.AdminComboProblem.Size = new System.Drawing.Size(121, 24);
            this.AdminComboProblem.TabIndex = 19;
            // 
            // AdminComboPerson
            // 
            this.AdminComboPerson.FormattingEnabled = true;
            this.AdminComboPerson.Location = new System.Drawing.Point(168, 87);
            this.AdminComboPerson.Name = "AdminComboPerson";
            this.AdminComboPerson.Size = new System.Drawing.Size(121, 24);
            this.AdminComboPerson.TabIndex = 18;
            // 
            // enterAdmin
            // 
            this.enterAdmin.Location = new System.Drawing.Point(667, 362);
            this.enterAdmin.Name = "enterAdmin";
            this.enterAdmin.Size = new System.Drawing.Size(75, 55);
            this.enterAdmin.TabIndex = 17;
            this.enterAdmin.Text = "Enter";
            this.enterAdmin.UseVisualStyleBackColor = true;
            this.enterAdmin.Click += new System.EventHandler(this.enterAdmin_Click);
            // 
            // backAdmin
            // 
            this.backAdmin.Location = new System.Drawing.Point(541, 362);
            this.backAdmin.Name = "backAdmin";
            this.backAdmin.Size = new System.Drawing.Size(75, 56);
            this.backAdmin.TabIndex = 16;
            this.backAdmin.Text = "Go Back";
            this.backAdmin.UseVisualStyleBackColor = true;
            this.backAdmin.Click += new System.EventHandler(this.backAdmin_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(315, 32);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(184, 29);
            this.label5.TabIndex = 15;
            this.label5.Text = "Add Complaint";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(58, 223);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 16);
            this.label4.TabIndex = 14;
            this.label4.Text = "Comment";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(58, 184);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(36, 16);
            this.label3.TabIndex = 13;
            this.label3.Text = "Date";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(58, 146);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Problem:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(59, 90);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(107, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Person involved:";
            // 
            // adminComp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.CommTextBoxAdmin);
            this.Controls.Add(this.DateTextBoxAdmin);
            this.Controls.Add(this.AdminComboProblem);
            this.Controls.Add(this.AdminComboPerson);
            this.Controls.Add(this.enterAdmin);
            this.Controls.Add(this.backAdmin);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "adminComp";
            this.Text = "adminComp";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.adminComp_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox CommTextBoxAdmin;
        private System.Windows.Forms.TextBox DateTextBoxAdmin;
        private System.Windows.Forms.ComboBox AdminComboProblem;
        private System.Windows.Forms.ComboBox AdminComboPerson;
        private System.Windows.Forms.Button enterAdmin;
        private System.Windows.Forms.Button backAdmin;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
    }
}