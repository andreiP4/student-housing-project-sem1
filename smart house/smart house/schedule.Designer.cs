namespace smart_house
{
    partial class schedule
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
            this.buttonScheduleComplaints = new System.Windows.Forms.Button();
            this.buttonScheduleSchedule = new System.Windows.Forms.Button();
            this.buttonScheduleRules = new System.Windows.Forms.Button();
            this.buttonScheduleMain = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // buttonScheduleComplaints
            // 
            this.buttonScheduleComplaints.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleComplaints.Location = new System.Drawing.Point(813, 64);
            this.buttonScheduleComplaints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonScheduleComplaints.Name = "buttonScheduleComplaints";
            this.buttonScheduleComplaints.Size = new System.Drawing.Size(170, 50);
            this.buttonScheduleComplaints.TabIndex = 11;
            this.buttonScheduleComplaints.Text = "complaints";
            this.buttonScheduleComplaints.UseVisualStyleBackColor = true;
            this.buttonScheduleComplaints.Click += new System.EventHandler(this.buttonScheduleComplaints_Click);
            // 
            // buttonScheduleSchedule
            // 
            this.buttonScheduleSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleSchedule.Location = new System.Drawing.Point(614, 64);
            this.buttonScheduleSchedule.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonScheduleSchedule.Name = "buttonScheduleSchedule";
            this.buttonScheduleSchedule.Size = new System.Drawing.Size(170, 50);
            this.buttonScheduleSchedule.TabIndex = 10;
            this.buttonScheduleSchedule.Text = "schedule ";
            this.buttonScheduleSchedule.UseVisualStyleBackColor = true;
            this.buttonScheduleSchedule.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonScheduleRules
            // 
            this.buttonScheduleRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleRules.Location = new System.Drawing.Point(420, 64);
            this.buttonScheduleRules.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonScheduleRules.Name = "buttonScheduleRules";
            this.buttonScheduleRules.Size = new System.Drawing.Size(170, 50);
            this.buttonScheduleRules.TabIndex = 9;
            this.buttonScheduleRules.Text = "rules";
            this.buttonScheduleRules.UseVisualStyleBackColor = true;
            this.buttonScheduleRules.Click += new System.EventHandler(this.buttonScheduleRules_Click);
            // 
            // buttonScheduleMain
            // 
            this.buttonScheduleMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleMain.Location = new System.Drawing.Point(200, 64);
            this.buttonScheduleMain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonScheduleMain.Name = "buttonScheduleMain";
            this.buttonScheduleMain.Size = new System.Drawing.Size(170, 50);
            this.buttonScheduleMain.TabIndex = 8;
            this.buttonScheduleMain.Text = "main";
            this.buttonScheduleMain.UseVisualStyleBackColor = true;
            this.buttonScheduleMain.Click += new System.EventHandler(this.buttonScheduleMaim_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(195, 172);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Schedule";
            // 
            // schedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonScheduleComplaints);
            this.Controls.Add(this.buttonScheduleSchedule);
            this.Controls.Add(this.buttonScheduleRules);
            this.Controls.Add(this.buttonScheduleMain);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "schedule";
            this.Text = "schedule";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonScheduleComplaints;
        private System.Windows.Forms.Button buttonScheduleSchedule;
        private System.Windows.Forms.Button buttonScheduleRules;
        private System.Windows.Forms.Button buttonScheduleMain;
        private System.Windows.Forms.Label label1;
    }
}