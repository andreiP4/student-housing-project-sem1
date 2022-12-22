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
        private login login;
        public main(App app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;
        }

        private void buttonMainRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules(app, login);
            this.Hide();
            f2.ShowDialog();
            this.Close();
        }

        private void buttonMainSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule(app, login);
            this.Hide();
            f3.ShowDialog();
            this.Close();
        }

        private void buttonMainComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }
        public void main_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }
    }
}
