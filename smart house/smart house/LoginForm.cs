using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace smart_house
{
    public partial class LoginForm : Form
    {
        private FileManager fm = new FileManager();
        private App _app = new App();
        private bool _openedManager = false;
        private Student loggedInStudent = null;
        private Admin loggedInAdmin = null;

        public LoginForm(App app, bool openedManager)
        {
            InitializeComponent();
            _app = app;
            _openedManager = openedManager;

            _app = fm.LoadData();

        }

        public Student LoggedInStudent
        {
            get => loggedInStudent;
            set => loggedInStudent = value;
        }

        public Admin LoggedInAdmin
        {
            get => loggedInAdmin;
            set => LoggedInAdmin = value;
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string enteredName, enteredPassword;

            bool studentFound = false;
            bool adminFound = false;

            enteredName = textBoxLoginName.Text;
            enteredPassword = textBoxLoginPassword.Text;
            
            if (enteredName == "mgr" && enteredPassword == "123")
            {
                _openedManager = true;
                UserManagerForm mgr = new UserManagerForm(_app, this);
                textBoxLoginName.Clear();
                textBoxLoginPassword.Clear();
                this.Hide();
                mgr.ShowDialog();
                //this.Close();
            }
            else
            {
                foreach (Student s in _app.Students)
                {
                    if (string.Compare(enteredName, s.Username) == 0 && string.Compare(enteredPassword, s.Password) == 0)
                    {
                        loggedInStudent = s;
                        studentFound = true;
                    }
                }

                if (!studentFound)
                {
                    foreach (Admin a in _app.Admins)
                    {
                        if (string.Compare(enteredName, a.Username) == 0 &&
                            string.Compare(enteredPassword, a.Password) == 0)
                        {
                            loggedInAdmin = a;
                            adminFound = true;
                        }
                    }

                    if (adminFound)
                    {
                        AdminForm f1 = new AdminForm(_app, this);
                        this.Hide();
                        f1.ShowDialog();
                    }

                    else
                    {
                        MessageBox.Show("The authentication details are incorrect.");
                    }
                }

                else
                {
                    MainForm f1 = new MainForm(_app, this);
                    this.Hide();
                    f1.ShowDialog();
                }
            }
        }

        public void login_FormClosing(object sender, EventArgs e)
        {
            fm.WriteData(_app);
        }

    }
}

