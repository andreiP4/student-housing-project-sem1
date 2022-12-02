namespace smart_house
{
    partial class complaints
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
            this.buttonComplaintsComplaints = new System.Windows.Forms.Button();
            this.buttonComplaintsSchedule = new System.Windows.Forms.Button();
            this.buttonComplaintsRules = new System.Windows.Forms.Button();
            this.buttonComplaintsMain = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonComplaintsComplaints
            // 
            this.buttonComplaintsComplaints.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonComplaintsComplaints.Location = new System.Drawing.Point(830, 61);
            this.buttonComplaintsComplaints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonComplaintsComplaints.Name = "buttonComplaintsComplaints";
            this.buttonComplaintsComplaints.Size = new System.Drawing.Size(164, 70);
            this.buttonComplaintsComplaints.TabIndex = 7;
            this.buttonComplaintsComplaints.Text = "complaints";
            this.buttonComplaintsComplaints.UseVisualStyleBackColor = true;
            // 
            // buttonComplaintsSchedule
            // 
            this.buttonComplaintsSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonComplaintsSchedule.Location = new System.Drawing.Point(622, 61);
            this.buttonComplaintsSchedule.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonComplaintsSchedule.Name = "buttonComplaintsSchedule";
            this.buttonComplaintsSchedule.Size = new System.Drawing.Size(164, 70);
            this.buttonComplaintsSchedule.TabIndex = 6;
            this.buttonComplaintsSchedule.Text = "schedule ";
            this.buttonComplaintsSchedule.UseVisualStyleBackColor = true;
            this.buttonComplaintsSchedule.Click += new System.EventHandler(this.buttonComplaintsSchedule_Click);
            // 
            // buttonComplaintsRules
            // 
            this.buttonComplaintsRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonComplaintsRules.Location = new System.Drawing.Point(429, 61);
            this.buttonComplaintsRules.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonComplaintsRules.Name = "buttonComplaintsRules";
            this.buttonComplaintsRules.Size = new System.Drawing.Size(164, 70);
            this.buttonComplaintsRules.TabIndex = 5;
            this.buttonComplaintsRules.Text = "rules";
            this.buttonComplaintsRules.UseVisualStyleBackColor = true;
            this.buttonComplaintsRules.Click += new System.EventHandler(this.buttonComplaintsRules_Click);
            // 
            // buttonComplaintsMain
            // 
            this.buttonComplaintsMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonComplaintsMain.Location = new System.Drawing.Point(208, 61);
            this.buttonComplaintsMain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonComplaintsMain.Name = "buttonComplaintsMain";
            this.buttonComplaintsMain.Size = new System.Drawing.Size(164, 70);
            this.buttonComplaintsMain.TabIndex = 4;
            this.buttonComplaintsMain.Text = "main";
            this.buttonComplaintsMain.UseVisualStyleBackColor = true;
            this.buttonComplaintsMain.Click += new System.EventHandler(this.buttonComplaintsMain_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(204, 192);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "my complaints";
            // 
            // complaints
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonComplaintsComplaints);
            this.Controls.Add(this.buttonComplaintsSchedule);
            this.Controls.Add(this.buttonComplaintsRules);
            this.Controls.Add(this.buttonComplaintsMain);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "complaints";
            this.Text = "complaints";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonComplaintsComplaints;
        private System.Windows.Forms.Button buttonComplaintsSchedule;
        private System.Windows.Forms.Button buttonComplaintsRules;
        private System.Windows.Forms.Button buttonComplaintsMain;
        private System.Windows.Forms.Label label1;
    }
}