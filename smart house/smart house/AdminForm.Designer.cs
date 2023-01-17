namespace smart_house
{
    partial class AdminForm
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
            this.listBoxComplaints = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonInfoOfComplaint = new System.Windows.Forms.Button();
            this.buttonRemoveComplaint = new System.Windows.Forms.Button();
            this.textBoxHouseRules = new System.Windows.Forms.TextBox();
            this.buttonChangeRules = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.buttonInfoEvent = new System.Windows.Forms.Button();
            this.buttonRemoveEvent = new System.Windows.Forms.Button();
            this.listBoxEvents = new System.Windows.Forms.ListBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.textBoxType = new System.Windows.Forms.TextBox();
            this.textBoxDescription = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.buttonCreateEvent = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F);
            this.label1.Location = new System.Drawing.Point(173, 11);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(115, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Admin Form";
            // 
            // listBoxComplaints
            // 
            this.listBoxComplaints.FormattingEnabled = true;
            this.listBoxComplaints.HorizontalScrollbar = true;
            this.listBoxComplaints.Location = new System.Drawing.Point(15, 10);
            this.listBoxComplaints.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxComplaints.Name = "listBoxComplaints";
            this.listBoxComplaints.Size = new System.Drawing.Size(154, 212);
            this.listBoxComplaints.TabIndex = 2;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonInfoOfComplaint);
            this.groupBox1.Controls.Add(this.buttonRemoveComplaint);
            this.groupBox1.Location = new System.Drawing.Point(196, 17);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox1.Size = new System.Drawing.Size(218, 86);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Actions";
            // 
            // buttonInfoOfComplaint
            // 
            this.buttonInfoOfComplaint.Location = new System.Drawing.Point(3, 56);
            this.buttonInfoOfComplaint.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInfoOfComplaint.Name = "buttonInfoOfComplaint";
            this.buttonInfoOfComplaint.Size = new System.Drawing.Size(206, 22);
            this.buttonInfoOfComplaint.TabIndex = 5;
            this.buttonInfoOfComplaint.Text = "Show info of selected complaint";
            this.buttonInfoOfComplaint.UseVisualStyleBackColor = true;
            this.buttonInfoOfComplaint.Click += new System.EventHandler(this.buttonInfoOfComplaint_Click);
            // 
            // buttonRemoveComplaint
            // 
            this.buttonRemoveComplaint.Location = new System.Drawing.Point(3, 33);
            this.buttonRemoveComplaint.Margin = new System.Windows.Forms.Padding(2);
            this.buttonRemoveComplaint.Name = "buttonRemoveComplaint";
            this.buttonRemoveComplaint.Size = new System.Drawing.Size(206, 20);
            this.buttonRemoveComplaint.TabIndex = 3;
            this.buttonRemoveComplaint.Text = "Remove complaint";
            this.buttonRemoveComplaint.UseVisualStyleBackColor = true;
            this.buttonRemoveComplaint.Click += new System.EventHandler(this.buttonRemoveComplaint_Click);
            // 
            // textBoxHouseRules
            // 
            this.textBoxHouseRules.Location = new System.Drawing.Point(13, 32);
            this.textBoxHouseRules.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxHouseRules.Multiline = true;
            this.textBoxHouseRules.Name = "textBoxHouseRules";
            this.textBoxHouseRules.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.textBoxHouseRules.Size = new System.Drawing.Size(391, 140);
            this.textBoxHouseRules.TabIndex = 0;
            // 
            // buttonChangeRules
            // 
            this.buttonChangeRules.Location = new System.Drawing.Point(13, 185);
            this.buttonChangeRules.Margin = new System.Windows.Forms.Padding(2);
            this.buttonChangeRules.Name = "buttonChangeRules";
            this.buttonChangeRules.Size = new System.Drawing.Size(144, 30);
            this.buttonChangeRules.TabIndex = 1;
            this.buttonChangeRules.Text = "Change rules";
            this.buttonChangeRules.UseVisualStyleBackColor = true;
            this.buttonChangeRules.Click += new System.EventHandler(this.buttonChangeRules_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.buttonInfoEvent);
            this.groupBox3.Controls.Add(this.buttonRemoveEvent);
            this.groupBox3.Location = new System.Drawing.Point(21, 138);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox3.Size = new System.Drawing.Size(178, 77);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Actions";
            // 
            // buttonInfoEvent
            // 
            this.buttonInfoEvent.Location = new System.Drawing.Point(3, 46);
            this.buttonInfoEvent.Margin = new System.Windows.Forms.Padding(2);
            this.buttonInfoEvent.Name = "buttonInfoEvent";
            this.buttonInfoEvent.Size = new System.Drawing.Size(171, 22);
            this.buttonInfoEvent.TabIndex = 2;
            this.buttonInfoEvent.Text = "Show info of selected event";
            this.buttonInfoEvent.UseVisualStyleBackColor = true;
            this.buttonInfoEvent.Click += new System.EventHandler(this.buttonInfoEvent_Click);
            // 
            // buttonRemoveEvent
            // 
            this.buttonRemoveEvent.Location = new System.Drawing.Point(4, 22);
            this.buttonRemoveEvent.Margin = new System.Windows.Forms.Padding(2);
            this.buttonRemoveEvent.Name = "buttonRemoveEvent";
            this.buttonRemoveEvent.Size = new System.Drawing.Size(171, 21);
            this.buttonRemoveEvent.TabIndex = 1;
            this.buttonRemoveEvent.Text = "Remove event";
            this.buttonRemoveEvent.UseVisualStyleBackColor = true;
            this.buttonRemoveEvent.Click += new System.EventHandler(this.buttonRemoveEvent_Click);
            // 
            // listBoxEvents
            // 
            this.listBoxEvents.FormattingEnabled = true;
            this.listBoxEvents.HorizontalScrollbar = true;
            this.listBoxEvents.Location = new System.Drawing.Point(21, 16);
            this.listBoxEvents.Margin = new System.Windows.Forms.Padding(2);
            this.listBoxEvents.Name = "listBoxEvents";
            this.listBoxEvents.Size = new System.Drawing.Size(178, 121);
            this.listBoxEvents.TabIndex = 0;
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dateTimePicker1);
            this.groupBox4.Controls.Add(this.textBoxType);
            this.groupBox4.Controls.Add(this.textBoxDescription);
            this.groupBox4.Controls.Add(this.textBoxName);
            this.groupBox4.Controls.Add(this.buttonCreateEvent);
            this.groupBox4.Controls.Add(this.label3);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Controls.Add(this.label4);
            this.groupBox4.Controls.Add(this.label5);
            this.groupBox4.Location = new System.Drawing.Point(202, 16);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(2);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(2);
            this.groupBox4.Size = new System.Drawing.Size(214, 199);
            this.groupBox4.TabIndex = 10;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Create a new special event";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(48, 40);
            this.dateTimePicker1.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(157, 20);
            this.dateTimePicker1.TabIndex = 9;
            this.dateTimePicker1.Value = new System.DateTime(2023, 1, 16, 22, 13, 59, 0);
            // 
            // textBoxType
            // 
            this.textBoxType.Location = new System.Drawing.Point(48, 64);
            this.textBoxType.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxType.Name = "textBoxType";
            this.textBoxType.Size = new System.Drawing.Size(157, 20);
            this.textBoxType.TabIndex = 8;
            // 
            // textBoxDescription
            // 
            this.textBoxDescription.Location = new System.Drawing.Point(78, 88);
            this.textBoxDescription.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxDescription.Multiline = true;
            this.textBoxDescription.Name = "textBoxDescription";
            this.textBoxDescription.Size = new System.Drawing.Size(127, 66);
            this.textBoxDescription.TabIndex = 6;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(48, 16);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(2);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.Size = new System.Drawing.Size(157, 20);
            this.textBoxName.TabIndex = 5;
            // 
            // buttonCreateEvent
            // 
            this.buttonCreateEvent.Location = new System.Drawing.Point(14, 161);
            this.buttonCreateEvent.Margin = new System.Windows.Forms.Padding(2);
            this.buttonCreateEvent.Name = "buttonCreateEvent";
            this.buttonCreateEvent.Size = new System.Drawing.Size(178, 22);
            this.buttonCreateEvent.TabIndex = 4;
            this.buttonCreateEvent.Text = "Create a special event";
            this.buttonCreateEvent.UseVisualStyleBackColor = true;
            this.buttonCreateEvent.Click += new System.EventHandler(this.buttonCreateEvent_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(11, 91);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 13);
            this.label3.TabIndex = 1;
            this.label3.Text = "Description:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 19);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "Name:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 44);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 2;
            this.label4.Text = "Date:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(10, 67);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(34, 13);
            this.label5.TabIndex = 3;
            this.label5.Text = "Type:";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(24, 52);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(433, 263);
            this.tabControl1.TabIndex = 11;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.listBoxComplaints);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(425, 237);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Complaints";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.groupBox4);
            this.tabPage2.Controls.Add(this.listBoxEvents);
            this.tabPage2.Controls.Add(this.groupBox3);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(425, 237);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Special events";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.label6);
            this.tabPage3.Controls.Add(this.buttonChangeRules);
            this.tabPage3.Controls.Add(this.textBoxHouseRules);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage3.Size = new System.Drawing.Size(425, 237);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "House rules";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 10);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(66, 13);
            this.label6.TabIndex = 2;
            this.label6.Text = "House rules:";
            // 
            // AdminForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(475, 321);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "AdminForm";
            this.Text = "AdminForm";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AdminForm_FormClosing);
            this.groupBox1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox listBoxComplaints;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonInfoOfComplaint;
        private System.Windows.Forms.Button buttonRemoveComplaint;
        private System.Windows.Forms.Button buttonChangeRules;
        private System.Windows.Forms.TextBox textBoxHouseRules;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListBox listBoxEvents;
        private System.Windows.Forms.Button buttonRemoveEvent;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBoxDescription;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Button buttonCreateEvent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button buttonInfoEvent;
        private System.Windows.Forms.TextBox textBoxType;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}