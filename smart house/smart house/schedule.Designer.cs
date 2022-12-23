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
            this.buttonScheduleComplaints.Location = new System.Drawing.Point(620, 49);
            this.buttonScheduleComplaints.Name = "buttonScheduleComplaints";
            this.buttonScheduleComplaints.Size = new System.Drawing.Size(127, 49);
            this.buttonScheduleComplaints.TabIndex = 11;
            this.buttonScheduleComplaints.Text = "complaints";
            this.buttonScheduleComplaints.UseVisualStyleBackColor = true;
            this.buttonScheduleComplaints.Click += new System.EventHandler(this.buttonScheduleComplaints_Click);
            // 
            // buttonScheduleSchedule
            // 
            this.buttonScheduleSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleSchedule.Location = new System.Drawing.Point(433, 49);
            this.buttonScheduleSchedule.Name = "buttonScheduleSchedule";
            this.buttonScheduleSchedule.Size = new System.Drawing.Size(127, 45);
            this.buttonScheduleSchedule.TabIndex = 10;
            this.buttonScheduleSchedule.Text = "schedule ";
            this.buttonScheduleSchedule.UseVisualStyleBackColor = true;
            this.buttonScheduleSchedule.Click += new System.EventHandler(this.button3_Click);
            // 
            // buttonScheduleRules
            // 
            this.buttonScheduleRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleRules.Location = new System.Drawing.Point(238, 49);
            this.buttonScheduleRules.Name = "buttonScheduleRules";
            this.buttonScheduleRules.Size = new System.Drawing.Size(127, 45);
            this.buttonScheduleRules.TabIndex = 9;
            this.buttonScheduleRules.Text = "rules";
            this.buttonScheduleRules.UseVisualStyleBackColor = true;
            this.buttonScheduleRules.Click += new System.EventHandler(this.buttonScheduleRules_Click);
            // 
            // buttonScheduleMain
            // 
            this.buttonScheduleMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonScheduleMain.Location = new System.Drawing.Point(53, 49);
            this.buttonScheduleMain.Name = "buttonScheduleMain";
            this.buttonScheduleMain.Size = new System.Drawing.Size(127, 45);
            this.buttonScheduleMain.TabIndex = 8;
            this.buttonScheduleMain.Text = "main";
            this.buttonScheduleMain.UseVisualStyleBackColor = true;
            this.buttonScheduleMain.Click += new System.EventHandler(this.buttonScheduleMaim_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(130, 131);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 16);
            this.label1.TabIndex = 12;
            this.label1.Text = "Schedule";
            // 
            // schedule
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonScheduleComplaints);
            this.Controls.Add(this.buttonScheduleSchedule);
            this.Controls.Add(this.buttonScheduleRules);
            this.Controls.Add(this.buttonScheduleMain);
            this.Name = "schedule";
            this.Text = "schedule";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.schedule_FormClosing);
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