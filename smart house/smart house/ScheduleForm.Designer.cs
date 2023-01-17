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
            this.label1.Location = new System.Drawing.Point(352, 202);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(155, 25);
            this.label1.TabIndex = 12;
            this.label1.Text = "Special Events";
            // 
            // buttonScheduleAddActivity
            // 
            this.buttonScheduleAddActivity.Location = new System.Drawing.Point(24, 83);
            this.buttonScheduleAddActivity.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonScheduleAddActivity.Name = "buttonScheduleAddActivity";
            this.buttonScheduleAddActivity.Size = new System.Drawing.Size(340, 50);
            this.buttonScheduleAddActivity.TabIndex = 13;
            this.buttonScheduleAddActivity.Text = "Create a new activity";
            this.buttonScheduleAddActivity.UseVisualStyleBackColor = true;
            this.buttonScheduleAddActivity.Click += new System.EventHandler(this.buttonScheduleAddActivity_Click);
            // 
            // buttonAddTask
            // 
            this.buttonAddTask.Location = new System.Drawing.Point(24, 31);
            this.buttonAddTask.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.buttonAddTask.Name = "buttonAddTask";
            this.buttonAddTask.Size = new System.Drawing.Size(340, 46);
            this.buttonAddTask.TabIndex = 14;
            this.buttonAddTask.Text = "Create a new task";
            this.buttonAddTask.UseVisualStyleBackColor = true;
            this.buttonAddTask.Click += new System.EventHandler(this.buttonAddTask_Click);
            // 
            // listBoxTasks
            // 
            this.listBoxTasks.FormattingEnabled = true;
            this.listBoxTasks.ItemHeight = 25;
            this.listBoxTasks.Location = new System.Drawing.Point(42, 231);
            this.listBoxTasks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxTasks.Name = "listBoxTasks";
            this.listBoxTasks.Size = new System.Drawing.Size(146, 229);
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
            this.groupBox1.Location = new System.Drawing.Point(528, 190);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(552, 415);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Information about event";
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(152, 213);
            this.textBoxDescription.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.ReadOnly = true;
            this.textBoxDescription.Size = new System.Drawing.Size(368, 141);
            this.textBoxDescription.TabIndex = 9;
            // 
            // labelType
            // 
            this.labelType.AutoSize = true;
            this.labelType.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelType.Location = new System.Drawing.Point(106, 85);
            this.labelType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelType.Name = "labelType";
            this.labelType.Size = new System.Drawing.Size(157, 25);
            this.labelType.TabIndex = 8;
            this.labelType.Text = "(not selected)";
            // 
            // labelDate
            // 
            this.labelDate.AutoSize = true;
            this.labelDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelDate.Location = new System.Drawing.Point(106, 131);
            this.labelDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelDate.Name = "labelDate";
            this.labelDate.Size = new System.Drawing.Size(157, 25);
            this.labelDate.TabIndex = 7;
            this.labelDate.Text = "(not selected)";
            // 
            // labelPeople
            // 
            this.labelPeople.AutoSize = true;
            this.labelPeople.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelPeople.Location = new System.Drawing.Point(106, 171);
            this.labelPeople.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelPeople.Name = "labelPeople";
            this.labelPeople.Size = new System.Drawing.Size(157, 25);
            this.labelPeople.TabIndex = 6;
            this.labelPeople.Text = "(not selected)";
            // 
            // labelName
            // 
            this.labelName.AutoSize = true;
            this.labelName.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelName.Location = new System.Drawing.Point(106, 40);
            this.labelName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelName.Name = "labelName";
            this.labelName.Size = new System.Drawing.Size(157, 25);
            this.labelName.TabIndex = 5;
            this.labelName.Text = "(not selected)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 215);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 25);
            this.label6.TabIndex = 4;
            this.label6.Text = "Description:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 171);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 25);
            this.label5.TabIndex = 3;
            this.label5.Text = "People:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(20, 131);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 25);
            this.label4.TabIndex = 2;
            this.label4.Text = "Date:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 85);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 25);
            this.label3.TabIndex = 1;
            this.label3.Text = "Type:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 40);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.buttonAddTask);
            this.groupBox2.Controls.Add(this.buttonScheduleAddActivity);
            this.groupBox2.Location = new System.Drawing.Point(74, 485);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(386, 148);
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
            this.panel1.Location = new System.Drawing.Point(32, 12);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1116, 648);
            this.panel1.TabIndex = 18;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Century Gothic", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label9.Location = new System.Drawing.Point(34, 148);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(207, 36);
            this.label9.TabIndex = 26;
            this.label9.Text = "My Schedule:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(224, 202);
            this.label8.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(98, 25);
            this.label8.TabIndex = 25;
            this.label8.Text = "Activities";
            // 
            // buttonScheduleComplaints
            // 
            this.buttonScheduleComplaints.BackColor = System.Drawing.Color.MediumOrchid;
            this.buttonScheduleComplaints.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleComplaints.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleComplaints.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleComplaints.Location = new System.Drawing.Point(852, 44);
            this.buttonScheduleComplaints.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonScheduleComplaints.Name = "buttonScheduleComplaints";
            this.buttonScheduleComplaints.Size = new System.Drawing.Size(204, 98);
            this.buttonScheduleComplaints.TabIndex = 24;
            this.buttonScheduleComplaints.Text = "Complaints page";
            this.buttonScheduleComplaints.UseVisualStyleBackColor = false;
            this.buttonScheduleComplaints.Click += new System.EventHandler(this.buttonScheduleComplaints_Click);
            // 
            // buttonScheduleSchedule
            // 
            this.buttonScheduleSchedule.BackColor = System.Drawing.Color.MediumSeaGreen;
            this.buttonScheduleSchedule.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleSchedule.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleSchedule.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleSchedule.Location = new System.Drawing.Point(576, 44);
            this.buttonScheduleSchedule.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonScheduleSchedule.Name = "buttonScheduleSchedule";
            this.buttonScheduleSchedule.Size = new System.Drawing.Size(208, 98);
            this.buttonScheduleSchedule.TabIndex = 23;
            this.buttonScheduleSchedule.Text = "Schedule page";
            this.buttonScheduleSchedule.UseVisualStyleBackColor = false;
            // 
            // buttonScheduleRules
            // 
            this.buttonScheduleRules.BackColor = System.Drawing.Color.LightSeaGreen;
            this.buttonScheduleRules.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScheduleRules.Font = new System.Drawing.Font("Century Gothic", 9.875F);
            this.buttonScheduleRules.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.buttonScheduleRules.Location = new System.Drawing.Point(296, 44);
            this.buttonScheduleRules.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonScheduleRules.Name = "buttonScheduleRules";
            this.buttonScheduleRules.Size = new System.Drawing.Size(212, 98);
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
            this.buttonScheduleMain.Location = new System.Drawing.Point(44, 44);
            this.buttonScheduleMain.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.buttonScheduleMain.Name = "buttonScheduleMain";
            this.buttonScheduleMain.Size = new System.Drawing.Size(212, 98);
            this.buttonScheduleMain.TabIndex = 21;
            this.buttonScheduleMain.Text = "Main page";
            this.buttonScheduleMain.UseVisualStyleBackColor = false;
            this.buttonScheduleMain.Click += new System.EventHandler(this.buttonScheduleMain_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(68, 202);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(70, 25);
            this.label7.TabIndex = 20;
            this.label7.Text = "Tasks";
            // 
            // listBoxSpecialEvents
            // 
            this.listBoxSpecialEvents.FormattingEnabled = true;
            this.listBoxSpecialEvents.ItemHeight = 25;
            this.listBoxSpecialEvents.Location = new System.Drawing.Point(358, 231);
            this.listBoxSpecialEvents.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxSpecialEvents.Name = "listBoxSpecialEvents";
            this.listBoxSpecialEvents.Size = new System.Drawing.Size(146, 229);
            this.listBoxSpecialEvents.TabIndex = 19;
            this.listBoxSpecialEvents.SelectedIndexChanged += new System.EventHandler(this.listBoxSpecialEvents_SelectedIndexChanged);
            // 
            // listBoxActivities
            // 
            this.listBoxActivities.FormattingEnabled = true;
            this.listBoxActivities.ItemHeight = 25;
            this.listBoxActivities.Location = new System.Drawing.Point(200, 231);
            this.listBoxActivities.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.listBoxActivities.Name = "listBoxActivities";
            this.listBoxActivities.Size = new System.Drawing.Size(146, 229);
            this.listBoxActivities.TabIndex = 18;
            this.listBoxActivities.SelectedIndexChanged += new System.EventHandler(this.listBoxActivities_SelectedIndexChanged);
            // 
            // ScheduleForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::smart_house.Properties.Resources.housing3;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1174, 681);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
            this.Name = "ScheduleForm";
            this.Text = "schedule";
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