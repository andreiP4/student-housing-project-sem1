namespace smart_house
{
    partial class rules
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(rules));
            this.label1 = new System.Windows.Forms.Label();
            this.buttonRulesComplaints = new System.Windows.Forms.Button();
            this.buttonRulesSchedule = new System.Windows.Forms.Button();
            this.buttonRulesRules = new System.Windows.Forms.Button();
            this.buttonRulesMain = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listBoxStudents = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(72, 172);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "House rules";
            // 
            // buttonRulesComplaints
            // 
            this.buttonRulesComplaints.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonRulesComplaints.Location = new System.Drawing.Point(930, 50);
            this.buttonRulesComplaints.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonRulesComplaints.Name = "buttonRulesComplaints";
            this.buttonRulesComplaints.Size = new System.Drawing.Size(190, 70);
            this.buttonRulesComplaints.TabIndex = 7;
            this.buttonRulesComplaints.Text = "complaints";
            this.buttonRulesComplaints.UseVisualStyleBackColor = true;
            this.buttonRulesComplaints.Click += new System.EventHandler(this.buttonRulesComplaints_Click);
            // 
            // buttonRulesSchedule
            // 
            this.buttonRulesSchedule.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonRulesSchedule.Location = new System.Drawing.Point(650, 50);
            this.buttonRulesSchedule.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonRulesSchedule.Name = "buttonRulesSchedule";
            this.buttonRulesSchedule.Size = new System.Drawing.Size(190, 70);
            this.buttonRulesSchedule.TabIndex = 6;
            this.buttonRulesSchedule.Text = "schedule ";
            this.buttonRulesSchedule.UseVisualStyleBackColor = true;
            this.buttonRulesSchedule.Click += new System.EventHandler(this.buttonRulesSchedule_Click);
            // 
            // buttonRulesRules
            // 
            this.buttonRulesRules.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonRulesRules.Location = new System.Drawing.Point(357, 50);
            this.buttonRulesRules.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonRulesRules.Name = "buttonRulesRules";
            this.buttonRulesRules.Size = new System.Drawing.Size(190, 70);
            this.buttonRulesRules.TabIndex = 5;
            this.buttonRulesRules.Text = "rules";
            this.buttonRulesRules.UseVisualStyleBackColor = true;
            // 
            // buttonRulesMain
            // 
            this.buttonRulesMain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.buttonRulesMain.Location = new System.Drawing.Point(80, 50);
            this.buttonRulesMain.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.buttonRulesMain.Name = "buttonRulesMain";
            this.buttonRulesMain.Size = new System.Drawing.Size(190, 70);
            this.buttonRulesMain.TabIndex = 4;
            this.buttonRulesMain.Text = "main";
            this.buttonRulesMain.UseVisualStyleBackColor = true;
            this.buttonRulesMain.Click += new System.EventHandler(this.buttonRulesMain_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label2.Location = new System.Drawing.Point(642, 172);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(251, 37);
            this.label2.TabIndex = 8;
            this.label2.Text = "House members";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(74, 238);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(764, 350);
            this.label3.TabIndex = 9;
            this.label3.Text = resources.GetString("label3.Text");
            // 
            // listBoxStudents
            // 
            this.listBoxStudents.FormattingEnabled = true;
            this.listBoxStudents.ItemHeight = 25;
            this.listBoxStudents.Location = new System.Drawing.Point(871, 238);
            this.listBoxStudents.Name = "listBoxStudents";
            this.listBoxStudents.Size = new System.Drawing.Size(249, 154);
            this.listBoxStudents.TabIndex = 10;
            this.listBoxStudents.DoubleClick += new System.EventHandler(this.listBoxStudents_DoubleClick);
            // 
            // rules
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 703);
            this.Controls.Add(this.listBoxStudents);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.buttonRulesComplaints);
            this.Controls.Add(this.buttonRulesSchedule);
            this.Controls.Add(this.buttonRulesRules);
            this.Controls.Add(this.buttonRulesMain);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "rules";
            this.Text = "Form2";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.rules_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button buttonRulesComplaints;
        private System.Windows.Forms.Button buttonRulesSchedule;
        private System.Windows.Forms.Button buttonRulesRules;
        private System.Windows.Forms.Button buttonRulesMain;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ListBox listBoxStudents;
    }
}