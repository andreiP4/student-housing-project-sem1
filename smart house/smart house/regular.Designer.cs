namespace smart_house
{
    partial class regular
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.back = new System.Windows.Forms.Button();
            this.enter = new System.Windows.Forms.Button();
            this.comboPerson = new System.Windows.Forms.ComboBox();
            this.comboProblem = new System.Windows.Forms.ComboBox();
            this.DateTextBox = new System.Windows.Forms.TextBox();
            this.CommTextBox = new System.Windows.Forms.TextBox();
            this.checkBoxAnonimity = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(94, 129);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Person involved:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(92, 215);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Problem:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(92, 275);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(57, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(92, 337);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(103, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Comment";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label5.Location = new System.Drawing.Point(478, 38);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(275, 42);
            this.label5.TabIndex = 4;
            this.label5.Text = "Add Complaint";
            // 
            // back
            // 
            this.back.Location = new System.Drawing.Point(818, 554);
            this.back.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.back.Name = "back";
            this.back.Size = new System.Drawing.Size(112, 88);
            this.back.TabIndex = 5;
            this.back.Text = "Go Back";
            this.back.UseVisualStyleBackColor = true;
            this.back.Click += new System.EventHandler(this.back_Click);
            // 
            // enter
            // 
            this.enter.Location = new System.Drawing.Point(1006, 554);
            this.enter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.enter.Name = "enter";
            this.enter.Size = new System.Drawing.Size(112, 87);
            this.enter.TabIndex = 6;
            this.enter.Text = "Enter";
            this.enter.UseVisualStyleBackColor = true;
            this.enter.Click += new System.EventHandler(this.enter_Click);
            // 
            // comboPerson
            // 
            this.comboPerson.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPerson.FormattingEnabled = true;
            this.comboPerson.Location = new System.Drawing.Point(258, 123);
            this.comboPerson.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboPerson.Name = "comboPerson";
            this.comboPerson.Size = new System.Drawing.Size(180, 33);
            this.comboPerson.TabIndex = 7;
            this.comboPerson.SelectedIndexChanged += new System.EventHandler(this.comboPerson_SelectedIndexChanged);
            // 
            // comboProblem
            // 
            this.comboProblem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboProblem.FormattingEnabled = true;
            this.comboProblem.Location = new System.Drawing.Point(258, 204);
            this.comboProblem.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.comboProblem.Name = "comboProblem";
            this.comboProblem.Size = new System.Drawing.Size(180, 33);
            this.comboProblem.TabIndex = 8;
            // 
            // DateTextBox
            // 
            this.DateTextBox.Location = new System.Drawing.Point(258, 275);
            this.DateTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.DateTextBox.Name = "DateTextBox";
            this.DateTextBox.Size = new System.Drawing.Size(148, 31);
            this.DateTextBox.TabIndex = 9;
            // 
            // CommTextBox
            // 
            this.CommTextBox.Location = new System.Drawing.Point(258, 337);
            this.CommTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.CommTextBox.Name = "CommTextBox";
            this.CommTextBox.Size = new System.Drawing.Size(148, 31);
            this.CommTextBox.TabIndex = 10;
            // 
            // checkBoxAnonimity
            // 
            this.checkBoxAnonimity.AutoSize = true;
            this.checkBoxAnonimity.Location = new System.Drawing.Point(98, 431);
            this.checkBoxAnonimity.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.checkBoxAnonimity.Name = "checkBoxAnonimity";
            this.checkBoxAnonimity.Size = new System.Drawing.Size(214, 29);
            this.checkBoxAnonimity.TabIndex = 11;
            this.checkBoxAnonimity.Text = "Make anonymous";
            this.checkBoxAnonimity.UseVisualStyleBackColor = true;
            // 
            // regular
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 704);
            this.Controls.Add(this.checkBoxAnonimity);
            this.Controls.Add(this.CommTextBox);
            this.Controls.Add(this.DateTextBox);
            this.Controls.Add(this.comboProblem);
            this.Controls.Add(this.comboPerson);
            this.Controls.Add(this.enter);
            this.Controls.Add(this.back);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "regular";
            this.Text = "regular";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.regularComplaint_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button back;
        private System.Windows.Forms.Button enter;
        private System.Windows.Forms.ComboBox comboPerson;
        private System.Windows.Forms.ComboBox comboProblem;
        private System.Windows.Forms.TextBox DateTextBox;
        private System.Windows.Forms.TextBox CommTextBox;
        private System.Windows.Forms.CheckBox checkBoxAnonimity;
    }
}