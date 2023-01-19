using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class AddComplaintForm : Form
    {
        private App _app;
        private LoginForm _login;
        private Student user;
        List<Student> students = new List<Student>();
        List<Student> peopleInvolved = new List<Student>();

        public AddComplaintForm(App app, LoginForm login)
        {
            InitializeComponent();
            comboProblem.DataSource = Enum.GetValues(typeof(ComplaintType));
            comboProblem.SelectedIndex = -1;
            comboPerson.SelectedIndex = -1;
            _app = app;
            _login = login;

            user = _login.LoggedInStudent;
            foreach (Student s in _app.Students)
            {
                if (s != user && s.AddressID == user.AddressID)
                    students.Add(s);
            }

            foreach (Student s in students)
            {
                comboPerson.Items.Add(s.FirstName + " " + s.LastName);
            }

        }

        private void back_Click(object sender, EventArgs e)
        {
            ComplaintsForm f4 = new ComplaintsForm(_app, _login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void comboPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboPerson.SelectedIndex;
            if (index != -1)
            {
                bool personFound = false;
                foreach (Student s in peopleInvolved)
                {
                    if (students[comboPerson.SelectedIndex] == s)
                        personFound = true;
                }
                if (!personFound)
                    peopleInvolved.Add(students[index]);
            }
        }

        private void enter_Click(object sender, EventArgs e)
        {
            Enum.TryParse(comboProblem.SelectedItem.ToString(), out ComplaintType selectedComplaintType);

            string date = dateTimePicker1.Text;
            string comment = CommTextBox.Text;
            bool anonymity = checkBoxAnonimity.Checked;
            
            Complaint c = new Complaint();
            c.Comment = comment;
            c.Date = date;
            c.Anonymity = anonymity;
            c.ToAdmin = false;
            c.Type = selectedComplaintType;
            c.Creator = user;
            c.PeopleInvolved = peopleInvolved;
            _app.AddComplaint(c);

            MainForm f1 = new MainForm(_app, _login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }
        public void regularComplaint_FormClosing(object sender, EventArgs e)
        {
            _login.Close();
        }
    }
}
