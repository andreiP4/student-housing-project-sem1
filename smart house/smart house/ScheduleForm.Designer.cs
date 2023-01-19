namespace smart_house
{
    partial class ScheduleForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.buttonScheduleAddActivity = new System.Windows.Forms.Button();
            this.buttonAddTask = new System.Windows.Forms.Button();
            this.listBoxTasks = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.labelType = new System.Windows.Forms.Label();
            this.labelDate = new System.Windows.Forms.Label();
            this.labelPeople = new System.Windows.Forms.Label();
            this.labelName = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.buttonScheduleComplaints = new System.Windows.Forms.Button();
            this.buttonScheduleSchedule = new System.Windows.Forms.Button();
            this.buttonScheduleRules = new System.Windows.Forms.Button();
            this.buttonScheduleMain = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.listBoxSpecialEvents = new System.Windows.Forms.ListBox();
            this.listBoxActivities = new System.Windows.Forms.ListBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(176, 105);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 13);
            this.label1.TabIndex = 12;
            this.label1.Text = "Special Events";
            // 
            // buttonScheduleAddActivity
            // 
            this.buttonScheduleAddActivity.Location = new System.Drawing.Point(12, 43);
            this.buttonScheduleAddActivity.Margin = new System.Windows.Forms.Padding(2);
            this.buttonScheduleAddActivity.Name = "buttonScheduleAddActivity";
            this.buttonScheduleAddActivity.Size = new System.Drawing.Size(170, 26);
            this.buttonScheduleAddActivity.TabIndex = 13;
            this.buttonScheduleAddActivity.Text = "Create a new activity";
            this.buttonScheduleAddActivity.UseVisualStyleBackColor = true;
            this.buttonScheduleAddActivity.Click += new System.EventHandler(this.buttonScheduleAddActivity_Click);
            // 
            // buttonAddTask
            // 
            this.buttonAddTask.Location = new System.Drawing.Point(12, 16);
            this.buttonAddTask.Margin = new System.Windows.Forms.Padding(2);
            this.buttonAddTask.Name = "buttonAddTask";
            this.buttonAddTask.Size = new System.Drawing.Size(170, 24);
            this.buttonAddTask.TabIndex = 14;
            this.buttonAddTask.Text = "Create a new task";
            this.buttonAddTask.UseVisualStyleBackColor = true;
            this.buttonAddTask.Click += new System.EventHandler(this.buttonAddTask_Click);
            // 
            // listBoxTasks
            // 
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.HorizontalScrollbar = true;
            this.listBoxTasks.Location = new System.Drawing.Point(21, 120);
            this.listBoxTasks.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(75, 121);
            this.listBoxTasks.TabIndex = 15;
            this.listBoxTasks.SelectedIndexChanged += new System.EventHandler(this.listBoxTasks_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxDescription);
            this.groupBox1.Controls.Add(this.labelType);
            this.groupBox1.Controls.Add(this.labelDate);
            this.groupBox1.Controls.Add(this.labelPeople);
            this.groupBox1.Controls.Add(this.labelName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Century Gothic", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(264, 79);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(276, 236);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Information about event";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBoxDescription.Location = new System.Drawing.Point(78, 146);
            this.textBoxDescription.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxDescription.Size = new System.Drawing.Size(186, 86);
            this.textBoxDescription.TabIndex = 9;
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelType.Location = new System.Drawing.Point(55, 54);
            this.labelType.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(85, 13);
            this.labelType.TabIndex = 8;
            this.labelType.Text = "(not selected)";
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDate.Location = new System.Drawing.Point(55, 78);
            this.labelDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(85, 13);
            this.labelDate.TabIndex = 7;
            this.labelDate.Text = "(not selected)";
            // 
            // labelPeople
            // 
            this.labelPeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPeople.Location = new System.Drawing.Point(55, 99);
            this.labelPeople.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelPeople.Name = "labelPeople";
            this.labelPeople.Size = new System.Drawing.Size(209, 41);
            this.labelPeople.TabIndex = 6;
            this.labelPeople.Text = "(not selected)";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelName.Location = new System.Drawing.Point(55, 31);
            this.labelName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(85, 13);
            this.labelName.TabIndex = 5;
            this.labelName.Text = "(not selected)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 149);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 4;
            this.label6.Text = "Description:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 99);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(43, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "People:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 78);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 54);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Type:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 31);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.buttonAddTask);
            this.groupBox2.Controls.Add(this.buttonScheduleAddActivity);
            this.groupBox2.Location = new System.Drawing.Point(37, 252);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox2.Size = new System.Drawing.Size(193, 77);
            this.groupBox2.TabIndex = 17;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Create an event";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.buttonScheduleComplaints);
            this.panel1.Controls.Add(this.buttonScheduleSchedule);
            this.panel1.Controls.Add(this.buttonScheduleRules);
            this.panel1.Controls.Add(this.buttonScheduleMain);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.listBoxSpecialEvents);
            this.panel1.Controls.Add(this.listBoxActivities);
            this.panel1.Controls.Add(this.groupBox2);
            this.panel1.Controls.Add(this.listBoxTasks);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(16, 6);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(558, 337);
            this.panel1.TabIndex = 18;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(17, 77);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(108, 20);
            this.label9.TabIndex = 26;
            this.label9.Text = "My Schedule:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(112, 105);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(49, 13);
            this.label8.TabIndex = 25;
            this.label8.Text = "Activities";
            // 
            // buttonScheduleComplaints
            // 
            this.buttonScheduleComplaints.BackColor = System.Drawing.Color.MediumOrchid;
            this.buttonScheduleComplaints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleComplaints.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleComplaints.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleComplaints.Location = new System.Drawing.Point(426, 23);
            this.buttonScheduleComplaints.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonScheduleComplaints.Name = "buttonScheduleComplaints";
            this.buttonScheduleComplaints.Size = new System.Drawing.Size(102, 51);
            this.buttonScheduleComplaints.TabIndex = 24;
            this.buttonScheduleComplaints.Text = "Complaints";
            this.buttonScheduleComplaints.UseVisualStyleBackColor = false;
            this.buttonScheduleComplaints.Click += new System.EventHandler(this.buttonScheduleComplaints_Click);
            // 
            // buttonScheduleSchedule
            // 
            this.buttonScheduleSchedule.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonScheduleSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleSchedule.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleSchedule.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleSchedule.Location = new System.Drawing.Point(288, 23);
            this.buttonScheduleSchedule.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonScheduleSchedule.Name = "buttonScheduleSchedule";
            this.buttonScheduleSchedule.Size = new System.Drawing.Size(104, 51);
            this.buttonScheduleSchedule.TabIndex = 23;
            this.buttonScheduleSchedule.Text = "Schedule";
            this.buttonScheduleSchedule.UseVisualStyleBackColor = false;
            // 
            // buttonScheduleRules
            // 
            this.buttonScheduleRules.BackColor = System.Drawing.Color.LightSeaGreen;
            this.buttonScheduleRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleRules.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleRules.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleRules.Location = new System.Drawing.Point(148, 23);
            this.buttonScheduleRules.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonScheduleRules.Name = "buttonScheduleRules";
            this.buttonScheduleRules.Size = new System.Drawing.Size(106, 51);
            this.buttonScheduleRules.TabIndex = 22;
            this.buttonScheduleRules.Text = "House overview";
            this.buttonScheduleRules.UseVisualStyleBackColor = false;
            this.buttonScheduleRules.Click += new System.EventHandler(this.buttonScheduleRules_Click_1);
            // 
            // buttonScheduleMain
            // 
            this.buttonScheduleMain.BackColor = System.Drawing.Color.Salmon;
            this.buttonScheduleMain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleMain.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleMain.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleMain.Location = new System.Drawing.Point(22, 23);
            this.buttonScheduleMain.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.buttonScheduleMain.Name = "buttonScheduleMain";
            this.buttonScheduleMain.Size = new System.Drawing.Size(106, 51);
            this.buttonScheduleMain.TabIndex = 21;
            this.buttonScheduleMain.Text = "Reminders";
            this.buttonScheduleMain.UseVisualStyleBackColor = false;
            this.buttonScheduleMain.Click += new System.EventHandler(this.buttonScheduleMain_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(34, 105);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(36, 13);
            this.label7.TabIndex = 20;
            this.label7.Text = "Tasks";
            // 
            // listBoxSpecialEvents
            // 
            this.listBoxSpecialEvents.FormattingEnabled = true;
            this.listBoxSpecialEvents.HorizontalScrollbar = true;
            this.listBoxSpecialEvents.Location = new System.Drawing.Point(179, 120);
            this.listBoxSpecialEvents.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxSpecialEvents.Name = "listBoxSpecialEvents";
            this.listBoxSpecialEvents.Size = new System.Drawing.Size(75, 121);
            this.listBoxSpecialEvents.TabIndex = 19;
            this.listBoxSpecialEvents.SelectedIndexChanged += new System.EventHandler(this.listBoxSpecialEvents_SelectedIndexChanged);
            // 
            // listBoxActivities
            // 
            this.listBoxActivities.FormattingEnabled = true;
            this.listBoxActivities.HorizontalScrollbar = true;
            this.listBoxActivities.Location = new System.Drawing.Point(100, 120);
            this.listBoxActivities.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxActivities.Name = "listBoxActivities";
            this.listBoxActivities.Size = new System.Drawing.Size(75, 121);
            this.listBoxActivities.TabIndex = 18;
            this.listBoxActivities.SelectedIndexChanged += new System.EventHandler(this.listBoxActivities_SelectedIndexChanged);
            // 
            // ScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::smart_house.Properties.Resources.housing3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(587, 354);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "ScheduleForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Schedule";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.schedule_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonScheduleAddActivity;
        private System.Windows.Forms.Button buttonAddTask;
        private System.Windows.Forms.ListBox listBoxTasks;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.Label labelType;
        private System.Windows.Forms.Label labelDate;
        private System.Windows.Forms.Label labelPeople;
        private System.Windows.Forms.Label labelName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ListBox listBoxSpecialEvents;
        private System.Windows.Forms.ListBox listBoxActivities;
        private System.Windows.Forms.Button buttonScheduleMain;
        private System.Windows.Forms.Button buttonScheduleRules;
        private System.Windows.Forms.Button buttonScheduleSchedule;
        private System.Windows.Forms.Button buttonScheduleComplaints;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
    }
}