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
    public partial class rules : Form
    {
        private App app;
        public rules()
        {
            InitializeComponent();
        }

        private void buttonRulesMain_Click(object sender, EventArgs e)
        {
            main f1 = new main(app);
            this.Hide();
            f1.Show();
        }

        private void buttonRulesSchedule_Click(object sender, EventArgs e)
        {
            schedule f3 = new schedule();
            this.Hide();
            f3.Show();
        }

        private void buttonRulesComplaints_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app);
            f4.Show();
        }
    }
}
