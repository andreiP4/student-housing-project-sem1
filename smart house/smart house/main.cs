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
    public partial class main : Form
    {
        private App app;
        public main(App app)
        {
            InitializeComponent();
            this.app = app;
            //MessageBox.Show(app.GetStudent(app.LoggedInUser).ComplaintsReceived.ToString());
        }

        private void buttonMainRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules();
            this.Hide();
            f2.Show();
        }

        private void buttonMainSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule();
            this.Hide();
            f3.Show();
        }

        private void buttonMainComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app);
            this.Hide();
            f4.Show();
        }
    }
}
