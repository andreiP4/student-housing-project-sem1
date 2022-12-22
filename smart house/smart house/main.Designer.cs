namespace smart_house
{
    partial class main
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
            this.buttonMainMain = new System.Windows.Forms.Button();
            this.buttonMainRules = new System.Windows.Forms.Button();
            this.buttonMainSchedule = new System.Windows.Forms.Button();
            this.buttonMainComplaints = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // buttonMainMain
            // 
            this.buttonMainMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonMainMain.Location = new System.Drawing.Point(50, 24);
            this.buttonMainMain.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonMainMain.Name = "buttonMainMain";
            this.buttonMainMain.Size = new System.Drawing.Size(95, 37);
            this.buttonMainMain.TabIndex = 0;
            this.buttonMainMain.Text = "main";
            this.buttonMainMain.UseVisualStyleBackColor = true;
            // 
            // buttonMainRules
            // 
            this.buttonMainRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonMainRules.Location = new System.Drawing.Point(188, 24);
            this.buttonMainRules.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonMainRules.Name = "buttonMainRules";
            this.buttonMainRules.Size = new System.Drawing.Size(95, 37);
            this.buttonMainRules.TabIndex = 1;
            this.buttonMainRules.Text = "rules";
            this.buttonMainRules.UseVisualStyleBackColor = true;
            this.buttonMainRules.Click += new System.EventHandler(this.buttonMainRules_Click);
            // 
            // buttonMainSchedule
            // 
            this.buttonMainSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonMainSchedule.Location = new System.Drawing.Point(334, 24);
            this.buttonMainSchedule.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonMainSchedule.Name = "buttonMainSchedule";
            this.buttonMainSchedule.Size = new System.Drawing.Size(95, 37);
            this.buttonMainSchedule.TabIndex = 2;
            this.buttonMainSchedule.Text = "schedule ";
            this.buttonMainSchedule.UseVisualStyleBackColor = true;
            this.buttonMainSchedule.Click += new System.EventHandler(this.buttonMainSchedule_Click);
            // 
            // buttonMainComplaints
            // 
            this.buttonMainComplaints.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonMainComplaints.Location = new System.Drawing.Point(475, 24);
            this.buttonMainComplaints.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.buttonMainComplaints.Name = "buttonMainComplaints";
            this.buttonMainComplaints.Size = new System.Drawing.Size(95, 37);
            this.buttonMainComplaints.TabIndex = 3;
            this.buttonMainComplaints.Text = "complaints";
            this.buttonMainComplaints.UseVisualStyleBackColor = true;
            this.buttonMainComplaints.Click += new System.EventHandler(this.buttonMainComplaints_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(47, 77);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 13);
            this.label1.TabIndex = 5;
            this.label1.Text = "Reminders";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Location = new System.Drawing.Point(50, 105);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(520, 162);
            this.flowLayoutPanel1.TabIndex = 6;
            // 
            // main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(600, 366);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonMainComplaints);
            this.Controls.Add(this.buttonMainSchedule);
            this.Controls.Add(this.buttonMainRules);
            this.Controls.Add(this.buttonMainMain);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "main";
            this.Text = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.main_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonMainMain;
        private System.Windows.Forms.Button buttonMainRules;
        private System.Windows.Forms.Button buttonMainSchedule;
        private System.Windows.Forms.Button buttonMainComplaints;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}

