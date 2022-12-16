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
    public partial class schedule : Form
    {
        private App app;
        public schedule()
        {
            InitializeComponent();
        }

        private void buttonScheduleMaim_Click(object sender, EventArgs e)
        {
            main f1 = new main(app);
            this.Hide();
            f1.Show();
        }

        private void buttonScheduleRules_Click(object sender, EventArgs e)
        {
            rules f2 = new rules();
            this.Hide();
            f2.Show();
        }
        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void buttonScheduleComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app);
            this.Hide();
            f4.Show();
        }
    }
}
