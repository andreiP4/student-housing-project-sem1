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
        private App1 app;
        private login login;
        public adminComp(App1 app, login login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;
        }

        private void backAdmin_Click(object sender, EventArgs e)
        {
            complaints f4 = new complaints(app, login);
            this.Hide();
            f4.ShowDialog();
            this.Close();
        }

        private void enterAdmin_Click(object sender, EventArgs e)
        {
            main f1 = new main(app, login);
            this.Hide();
            f1.ShowDialog();
            this.Close();
        }
        public void adminComp_FormClosing(object sender, EventArgs e)
        {
            login.Close();
        }
    }
}
