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
    public partial class regular : Form
    {
        private App _app;
        private login _login;
        private Student user;
        List<Student> students = new List<Student>();
        List<Student> peopleInvolved = new List<Student>();

        public regular(App app, login login)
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
                if (s != user)
                    students.Add(s);
            }

            foreach (Student s in students)
            {
                comboPerson.Items.Add(s.FirstName + " " + s.LastName);
            }

        }

        private void back_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(_app, _login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void comboPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboPerson.SelectedIndex;
            if (index != -1)
                peopleInvolved.Add(students[index]);
        }

        private void enter_Click(object sender, EventArgs e)
        {
            Enum.TryParse(comboProblem.SelectedItem.ToString(), out ComplaintType selectedComplaintType);

            string date = dateTimePicker1.Text;
            string comment = CommTextBox.Text;
            bool anonymity = checkBoxAnonimity.Checked;
            
            Complaint c = new Complaint();
            c.ComplaintID = c.ComplaintIDSeeder;
            c.ComplaintIDSeeder++;
            c.Comment = comment;
            c.Date = date;
            c.Anonymity = anonymity;
            c.ToAdmin = false;
            c.Type = selectedComplaintType;
            c.Creator = user;
            c.PeopleInvolved = peopleInvolved;
            _app.AddComplaint(c);

            main f1 = new main(_app, _login);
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
