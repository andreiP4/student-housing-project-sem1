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
    public partial class StudentDetailsForm : Form
    {
        Student student;
        public StudentDetailsForm(Student student)
        {
            InitializeComponent();
            this.student = student;

            label6.Text = student.FirstName;
            label7.Text = student.LastName;
            label8.Text = student.Phone;
            label9.Text = student.AddressID.ToString();
            label10.Text = student.RoomNumber.ToString();

        }
    }
}
