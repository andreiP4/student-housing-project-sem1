using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace smart_house
{
    public partial class adminComp : Form
    {
        private App _app;
        private login _login;
        private Student user;
        List<Student> students = new List<Student>();
        List<Student> peopleInvolved = new List<Student>();

        public adminComp(App app, login login)
        {
            InitializeComponent();
            AdminComboProblem.DataSource = Enum.GetValues(typeof(ComplaintType));
            AdminComboProblem.SelectedIndex = -1;
            AdminComboPerson.SelectedIndex = -1;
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
                AdminComboPerson.Items.Add(s.FirstName + " " + s.LastName);
            }
        }

        private void backAdmin_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(_app, _login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void enterAdmin_Click(object sender, EventArgs e)
        {
            Enum.TryParse(AdminComboProblem.SelectedItem.ToString(), out ComplaintType selectedComplaintType);

            string date = DateTextBoxAdmin.Text;
            string comment = CommTextBoxAdmin.Text;

            Complaint c = new Complaint();
            c.ComplaintID = c.ComplaintIDSeeder;
            c.ComplaintIDSeeder++;
            c.Comment = comment;
            c.Date = date;
            c.Anonymity = false;
            c.ToAdmin = true;
            c.Type = selectedComplaintType;
            c.Creator = user;
            c.PeopleInvolved = peopleInvolved;
            _app.AddComplaint(c);

            main f1 = new main(_app, _login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }
        public void adminComp_FormClosing(object sender, EventArgs e)
        {
            _login.Close();
        }

        private void AdminComboProblem_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = AdminComboPerson.SelectedIndex;
            if (index != -1)
                peopleInvolved.Add(students[index]);
        }
    }
}
