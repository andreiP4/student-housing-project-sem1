namespace smart_house
{
    partial class UserManagerForm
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
            this.groupBoxAddStudent = new System.Windows.Forms.GroupBox();
            this.groupBoxAddAdmin = new System.Windows.Forms.GroupBox();
            this.labelStudentUsername = new System.Windows.Forms.Label();
            this.labelStudentPassword = new System.Windows.Forms.Label();
            this.labelStudentFirstName = new System.Windows.Forms.Label();
            this.labelStudentLastName = new System.Windows.Forms.Label();
            this.labelStudentPhone = new System.Windows.Forms.Label();
            this.labelStudentAddressID = new System.Windows.Forms.Label();
            this.labelStudentRoomNumber = new System.Windows.Forms.Label();
            this.textBoxStudentUsername = new System.Windows.Forms.TextBox();
            this.textBoxStudentPassword = new System.Windows.Forms.TextBox();
            this.textBoxStudentFirstName = new System.Windows.Forms.TextBox();
            this.textBoxStudentLastName = new System.Windows.Forms.TextBox();
            this.textBoxStudentPhone = new System.Windows.Forms.TextBox();
            this.textBoxStudentAddressID = new System.Windows.Forms.TextBox();
            this.textBoxStudentRoomNumber = new System.Windows.Forms.TextBox();
            this.textBoxAdminPassword = new System.Windows.Forms.TextBox();
            this.textBoxAdminUsername = new System.Windows.Forms.TextBox();
            this.labelAdminPassword = new System.Windows.Forms.Label();
            this.labelAdminUsername = new System.Windows.Forms.Label();
            this.buttonAddStudent = new System.Windows.Forms.Button();
            this.buttonAddAdmin = new System.Windows.Forms.Button();
            this.buttonBackToLogin = new System.Windows.Forms.Button();
            this.groupBoxAddStudent.SuspendLayout();
            this.groupBoxAddAdmin.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxAddStudent
            // 
            this.groupBoxAddStudent.Controls.Add(this.buttonAddStudent);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentRoomNumber);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentAddressID);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentPhone);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentLastName);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentFirstName);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentPassword);
            this.groupBoxAddStudent.Controls.Add(this.textBoxStudentUsername);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentRoomNumber);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentAddressID);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentPhone);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentLastName);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentFirstName);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentPassword);
            this.groupBoxAddStudent.Controls.Add(this.labelStudentUsername);
            this.groupBoxAddStudent.Location = new System.Drawing.Point(12, 12);
            this.groupBoxAddStudent.Name = "groupBoxAddStudent";
            this.groupBoxAddStudent.Size = new System.Drawing.Size(381, 379);
            this.groupBoxAddStudent.TabIndex = 0;
            this.groupBoxAddStudent.TabStop = false;
            this.groupBoxAddStudent.Text = "Add a student";
            // 
            // groupBoxAddAdmin
            // 
            this.groupBoxAddAdmin.Controls.Add(this.buttonAddAdmin);
            this.groupBoxAddAdmin.Controls.Add(this.textBoxAdminPassword);
            this.groupBoxAddAdmin.Controls.Add(this.textBoxAdminUsername);
            this.groupBoxAddAdmin.Controls.Add(this.labelAdminPassword);
            this.groupBoxAddAdmin.Controls.Add(this.labelAdminUsername);
            this.groupBoxAddAdmin.Location = new System.Drawing.Point(399, 12);
            this.groupBoxAddAdmin.Name = "groupBoxAddAdmin";
            this.groupBoxAddAdmin.Size = new System.Drawing.Size(389, 379);
            this.groupBoxAddAdmin.TabIndex = 1;
            this.groupBoxAddAdmin.TabStop = false;
            this.groupBoxAddAdmin.Text = "Add an admin";
            // 
            // labelStudentUsername
            // 
            this.labelStudentUsername.AutoSize = true;
            this.labelStudentUsername.Location = new System.Drawing.Point(7, 48);
            this.labelStudentUsername.Name = "labelStudentUsername";
            this.labelStudentUsername.Size = new System.Drawing.Size(73, 16);
            this.labelStudentUsername.TabIndex = 0;
            this.labelStudentUsername.Text = "Username:";
            // 
            // labelStudentPassword
            // 
            this.labelStudentPassword.AutoSize = true;
            this.labelStudentPassword.Location = new System.Drawing.Point(7, 83);
            this.labelStudentPassword.Name = "labelStudentPassword";
            this.labelStudentPassword.Size = new System.Drawing.Size(70, 16);
            this.labelStudentPassword.TabIndex = 1;
            this.labelStudentPassword.Text = "Password:";
            // 
            // labelStudentFirstName
            // 
            this.labelStudentFirstName.AutoSize = true;
            this.labelStudentFirstName.Location = new System.Drawing.Point(7, 119);
            this.labelStudentFirstName.Name = "labelStudentFirstName";
            this.labelStudentFirstName.Size = new System.Drawing.Size(72, 16);
            this.labelStudentFirstName.TabIndex = 2;
            this.labelStudentFirstName.Text = "First name:";
            // 
            // labelStudentLastName
            // 
            this.labelStudentLastName.AutoSize = true;
            this.labelStudentLastName.Location = new System.Drawing.Point(7, 152);
            this.labelStudentLastName.Name = "labelStudentLastName";
            this.labelStudentLastName.Size = new System.Drawing.Size(72, 16);
            this.labelStudentLastName.TabIndex = 3;
            this.labelStudentLastName.Text = "Last name:";
            // 
            // labelStudentPhone
            // 
            this.labelStudentPhone.AutoSize = true;
            this.labelStudentPhone.Location = new System.Drawing.Point(7, 186);
            this.labelStudentPhone.Name = "labelStudentPhone";
            this.labelStudentPhone.Size = new System.Drawing.Size(49, 16);
            this.labelStudentPhone.TabIndex = 4;
            this.labelStudentPhone.Text = "Phone:";
            // 
            // labelStudentAddressID
            // 
            this.labelStudentAddressID.AutoSize = true;
            this.labelStudentAddressID.Location = new System.Drawing.Point(7, 222);
            this.labelStudentAddressID.Name = "labelStudentAddressID";
            this.labelStudentAddressID.Size = new System.Drawing.Size(77, 16);
            this.labelStudentAddressID.TabIndex = 5;
            this.labelStudentAddressID.Text = "Address ID:";
            // 
            // labelStudentRoomNumber
            // 
            this.labelStudentRoomNumber.AutoSize = true;
            this.labelStudentRoomNumber.Location = new System.Drawing.Point(7, 258);
            this.labelStudentRoomNumber.Name = "labelStudentRoomNumber";
            this.labelStudentRoomNumber.Size = new System.Drawing.Size(95, 16);
            this.labelStudentRoomNumber.TabIndex = 6;
            this.labelStudentRoomNumber.Text = "Room number:";
            // 
            // textBoxStudentUsername
            // 
            this.textBoxStudentUsername.Location = new System.Drawing.Point(108, 45);
            this.textBoxStudentUsername.Name = "textBoxStudentUsername";
            this.textBoxStudentUsername.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentUsername.TabIndex = 7;
            // 
            // textBoxStudentPassword
            // 
            this.textBoxStudentPassword.Location = new System.Drawing.Point(108, 80);
            this.textBoxStudentPassword.Name = "textBoxStudentPassword";
            this.textBoxStudentPassword.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentPassword.TabIndex = 8;
            // 
            // textBoxStudentFirstName
            // 
            this.textBoxStudentFirstName.Location = new System.Drawing.Point(108, 116);
            this.textBoxStudentFirstName.Name = "textBoxStudentFirstName";
            this.textBoxStudentFirstName.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentFirstName.TabIndex = 9;
            // 
            // textBoxStudentLastName
            // 
            this.textBoxStudentLastName.Location = new System.Drawing.Point(108, 149);
            this.textBoxStudentLastName.Name = "textBoxStudentLastName";
            this.textBoxStudentLastName.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentLastName.TabIndex = 10;
            // 
            // textBoxStudentPhone
            // 
            this.textBoxStudentPhone.Location = new System.Drawing.Point(108, 183);
            this.textBoxStudentPhone.Name = "textBoxStudentPhone";
            this.textBoxStudentPhone.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentPhone.TabIndex = 11;
            // 
            // textBoxStudentAddressID
            // 
            this.textBoxStudentAddressID.Location = new System.Drawing.Point(108, 219);
            this.textBoxStudentAddressID.Name = "textBoxStudentAddressID";
            this.textBoxStudentAddressID.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentAddressID.TabIndex = 12;
            // 
            // textBoxStudentRoomNumber
            // 
            this.textBoxStudentRoomNumber.Location = new System.Drawing.Point(108, 255);
            this.textBoxStudentRoomNumber.Name = "textBoxStudentRoomNumber";
            this.textBoxStudentRoomNumber.Size = new System.Drawing.Size(267, 22);
            this.textBoxStudentRoomNumber.TabIndex = 13;
            // 
            // textBoxAdminPassword
            // 
            this.textBoxAdminPassword.Location = new System.Drawing.Point(116, 77);
            this.textBoxAdminPassword.Name = "textBoxAdminPassword";
            this.textBoxAdminPassword.Size = new System.Drawing.Size(267, 22);
            this.textBoxAdminPassword.TabIndex = 12;
            // 
            // textBoxAdminUsername
            // 
            this.textBoxAdminUsername.Location = new System.Drawing.Point(116, 42);
            this.textBoxAdminUsername.Name = "textBoxAdminUsername";
            this.textBoxAdminUsername.Size = new System.Drawing.Size(267, 22);
            this.textBoxAdminUsername.TabIndex = 11;
            // 
            // labelAdminPassword
            // 
            this.labelAdminPassword.AutoSize = true;
            this.labelAdminPassword.Location = new System.Drawing.Point(15, 80);
            this.labelAdminPassword.Name = "labelAdminPassword";
            this.labelAdminPassword.Size = new System.Drawing.Size(70, 16);
            this.labelAdminPassword.TabIndex = 10;
            this.labelAdminPassword.Text = "Password:";
            // 
            // labelAdminUsername
            // 
            this.labelAdminUsername.AutoSize = true;
            this.labelAdminUsername.Location = new System.Drawing.Point(15, 45);
            this.labelAdminUsername.Name = "labelAdminUsername";
            this.labelAdminUsername.Size = new System.Drawing.Size(73, 16);
            this.labelAdminUsername.TabIndex = 9;
            this.labelAdminUsername.Text = "Username:";
            // 
            // buttonAddStudent
            // 
            this.buttonAddStudent.Location = new System.Drawing.Point(108, 319);
            this.buttonAddStudent.Name = "buttonAddStudent";
            this.buttonAddStudent.Size = new System.Drawing.Size(163, 46);
            this.buttonAddStudent.TabIndex = 14;
            this.buttonAddStudent.Text = "Add student";
            this.buttonAddStudent.UseVisualStyleBackColor = true;
            this.buttonAddStudent.Click += new System.EventHandler(this.buttonAddStudent_Click);
            // 
            // buttonAddAdmin
            // 
            this.buttonAddAdmin.Location = new System.Drawing.Point(116, 319);
            this.buttonAddAdmin.Name = "buttonAddAdmin";
            this.buttonAddAdmin.Size = new System.Drawing.Size(163, 46);
            this.buttonAddAdmin.TabIndex = 15;
            this.buttonAddAdmin.Text = "Add admin";
            this.buttonAddAdmin.UseVisualStyleBackColor = true;
            this.buttonAddAdmin.Click += new System.EventHandler(this.buttonAddAdmin_Click);
            // 
            // buttonBackToLogin
            // 
            this.buttonBackToLogin.Location = new System.Drawing.Point(327, 397);
            this.buttonBackToLogin.Name = "buttonBackToLogin";
            this.buttonBackToLogin.Size = new System.Drawing.Size(139, 41);
            this.buttonBackToLogin.TabIndex = 2;
            this.buttonBackToLogin.Text = "Back to login";
            this.buttonBackToLogin.UseVisualStyleBackColor = true;
            this.buttonBackToLogin.Click += new System.EventHandler(this.buttonBackToLogin_Click);
            // 
            // UserManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.buttonBackToLogin);
            this.Controls.Add(this.groupBoxAddAdmin);
            this.Controls.Add(this.groupBoxAddStudent);
            this.Name = "UserManager";
            this.Text = "UserManager";
            this.groupBoxAddStudent.ResumeLayout(false);
            this.groupBoxAddStudent.PerformLayout();
            this.groupBoxAddAdmin.ResumeLayout(false);
            this.groupBoxAddAdmin.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxAddStudent;
        private System.Windows.Forms.GroupBox groupBoxAddAdmin;
        private System.Windows.Forms.Label labelStudentPassword;
        private System.Windows.Forms.Label labelStudentUsername;
        private System.Windows.Forms.Label labelStudentLastName;
        private System.Windows.Forms.Label labelStudentFirstName;
        private System.Windows.Forms.Label labelStudentPhone;
        private System.Windows.Forms.TextBox textBoxStudentRoomNumber;
        private System.Windows.Forms.TextBox textBoxStudentAddressID;
        private System.Windows.Forms.TextBox textBoxStudentPhone;
        private System.Windows.Forms.TextBox textBoxStudentLastName;
        private System.Windows.Forms.TextBox textBoxStudentFirstName;
        private System.Windows.Forms.TextBox textBoxStudentPassword;
        private System.Windows.Forms.TextBox textBoxStudentUsername;
        private System.Windows.Forms.Label labelStudentRoomNumber;
        private System.Windows.Forms.Label labelStudentAddressID;
        private System.Windows.Forms.Button buttonAddStudent;
        private System.Windows.Forms.Button buttonAddAdmin;
        private System.Windows.Forms.TextBox textBoxAdminPassword;
        private System.Windows.Forms.TextBox textBoxAdminUsername;
        private System.Windows.Forms.Label labelAdminPassword;
        private System.Windows.Forms.Label labelAdminUsername;
        private System.Windows.Forms.Button buttonBackToLogin;
    }
}