namespace smart_house
{
    partial class MainForm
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.flowLayoutPanelRemiders = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonMainMain
            // 
            this.buttonMainMain.BackColor = System.Drawing.Color.Salmon;
            this.buttonMainMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMainMain.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonMainMain.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMainMain.Location = new System.Drawing.Point(22, 23);
            this.buttonMainMain.Margin = new System.Windows.Forms.Padding(2);
            this.buttonMainMain.Name = "buttonMainMain";
            this.buttonMainMain.Size = new System.Drawing.Size(100, 50);
            this.buttonMainMain.TabIndex = 0;
            this.buttonMainMain.Text = "Reminders";
            this.buttonMainMain.UseVisualStyleBackColor = false;
            // 
            // buttonMainRules
            // 
            this.buttonMainRules.BackColor = System.Drawing.Color.LightSeaGreen;
            this.buttonMainRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMainRules.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonMainRules.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMainRules.Location = new System.Drawing.Point(148, 23);
            this.buttonMainRules.Margin = new System.Windows.Forms.Padding(2);
            this.buttonMainRules.Name = "buttonMainRules";
            this.buttonMainRules.Size = new System.Drawing.Size(110, 50);
            this.buttonMainRules.TabIndex = 1;
            this.buttonMainRules.Text = "House Overview";
            this.buttonMainRules.UseVisualStyleBackColor = false;
            this.buttonMainRules.Click += new System.EventHandler(this.buttonMainRules_Click);
            // 
            // buttonMainSchedule
            // 
            this.buttonMainSchedule.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonMainSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMainSchedule.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonMainSchedule.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMainSchedule.Location = new System.Drawing.Point(288, 23);
            this.buttonMainSchedule.Margin = new System.Windows.Forms.Padding(2);
            this.buttonMainSchedule.Name = "buttonMainSchedule";
            this.buttonMainSchedule.Size = new System.Drawing.Size(108, 50);
            this.buttonMainSchedule.TabIndex = 2;
            this.buttonMainSchedule.Text = "Schedule";
            this.buttonMainSchedule.UseVisualStyleBackColor = false;
            this.buttonMainSchedule.Click += new System.EventHandler(this.buttonMainSchedule_Click);
            // 
            // buttonMainComplaints
            // 
            this.buttonMainComplaints.BackColor = System.Drawing.Color.MediumOrchid;
            this.buttonMainComplaints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonMainComplaints.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonMainComplaints.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonMainComplaints.Location = new System.Drawing.Point(426, 23);
            this.buttonMainComplaints.Margin = new System.Windows.Forms.Padding(2);
            this.buttonMainComplaints.Name = "buttonMainComplaints";
            this.buttonMainComplaints.Size = new System.Drawing.Size(104, 50);
            this.buttonMainComplaints.TabIndex = 3;
            this.buttonMainComplaints.Text = "Complaints";
            this.buttonMainComplaints.UseVisualStyleBackColor = false;
            this.buttonMainComplaints.Click += new System.EventHandler(this.buttonMainComplaints_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 85);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 20);
            this.label1.TabIndex = 5;
            this.label1.Text = "My reminders:";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.flowLayoutPanelRemiders);
            this.panel1.Controls.Add(this.buttonMainRules);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.buttonMainMain);
            this.panel1.Controls.Add(this.buttonMainSchedule);
            this.panel1.Controls.Add(this.buttonMainComplaints);
            this.panel1.Location = new System.Drawing.Point(19, 21);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(557, 339);
            this.panel1.TabIndex = 7;
            // 
            // flowLayoutPanelRemiders
            // 
            this.flowLayoutPanelRemiders.AutoScroll = true;
            this.flowLayoutPanelRemiders.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanelRemiders.Location = new System.Drawing.Point(22, 116);
            this.flowLayoutPanelRemiders.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanelRemiders.Name = "flowLayoutPanelRemiders";
            this.flowLayoutPanelRemiders.Size = new System.Drawing.Size(525, 210);
            this.flowLayoutPanelRemiders.TabIndex = 7;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::smart_house.Properties.Resources.housing3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(600, 371);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Home screen";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.main_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button buttonMainMain;
        private System.Windows.Forms.Button buttonMainRules;
        private System.Windows.Forms.Button buttonMainSchedule;
        private System.Windows.Forms.Button buttonMainComplaints;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanelRemiders;
    }
}

