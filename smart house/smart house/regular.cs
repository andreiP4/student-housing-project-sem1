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
        private App app;
        private login login;
        List<Student> students = new List<Student>();
        List<Student> peopleInvolved = new List<Student>();
        public regular(App app, login login)
        {
            InitializeComponent();
            //this.comboProblem.DataSource = Enum.GetValues(typeof(ComplaintType));
            //this.comboProblem.SelectedIndex = -1;
            this.app = app;
            this.login = login;

            students = app.Students;
            foreach (var person in students)
            {
                comboPerson.Items.Add(person.FirstName + " " + person.LastName);
            }

            foreach (var compaintType in Enum.GetValues(typeof(ComplaintType)))
            {
                comboProblem.Items.Add(compaintType);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }


        private void back_Click(object sender, EventArgs e)
        {
            complaints f4= new complaints(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void comboPerson_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = comboPerson.SelectedIndex;
            peopleInvolved.Add(students[index]);
        }

        private void enter_Click(object sender, EventArgs e)
        {
            Enum.TryParse(comboProblem.SelectedItem.ToString(), out ComplaintType selectedComplaintType);

            string date = DateTextBox.Text;
            string comment = CommTextBox.Text;

            bool anonymity = checkBoxAnonimity.Checked;

            //Complaint1 c = new Complaint1(date, comment, peopleInvolved, anonymity, selectedComplaintType, app.GetStudent(app.LoggedInUser));
            //app.AddComplaint(c);

            var PATH = Path.Combine(Directory.GetCurrentDirectory(), "Complaints.csv");
            StreamWriter sw = new StreamWriter(PATH, true);

            //app.GetStudent(app.LoggedInUser).AddComplaint(c);

            //foreach (Student s in peopleInvolved)
            //{
            //    s.ReceiveComplaint(c);
            //}

            List<string> idsToJoinList = new List<string>();

            //foreach(Student student in peopleInvolved)
            //{
            //    idsToJoinList.Add(student.GetStudentID().ToString());
            //}
            //string idsPeopleInvolved = string.Join(",", idsToJoinList.ToArray());

            //string[] csvDataArray = { "1", selectedComplaintType.ToString(), date, comment, app.GetStudent(app.LoggedInUser).GetStudentID().ToString(), idsPeopleInvolved, anonymity.ToString()};

            //string csvDataString = string.Join(";", csvDataArray);
            //sw.WriteLine(csvDataString);
            sw.Close();


            main f1 = new main(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }
        public void regularComplaint_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }

        private void regular_Load(object sender, EventArgs e)
        {

        }
    }
}
