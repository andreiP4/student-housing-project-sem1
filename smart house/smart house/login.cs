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
    public partial class login : Form
    {
        List<string> sql_data = new List<string>()
            {
                "IDA", "ida", "ANDREI", "andrei", "LEON", "leon", "CATALIN", "catalin"
            };

        List<string> usernames_list = new List<string>();
        List<string> passwords_list = new List<string>();

        public login()
        {
            InitializeComponent();
            int count = 0;
            for (int i = 0; i < sql_data.Count; i = i + 2)
            {
                if (count % 2 == 0)
                {
                    usernames_list.Add(sql_data[i]);
                }
                else
                {
                    passwords_list.Add(sql_data[i]);
                }
                count++;
            }
        }

        private void buttonLogin_Click(object sender, EventArgs e)
        {
            string entered_name, entered_password, correct_name, correct_password;
            bool is_name_correct, is_password_correct;
            entered_name = textBoxLoginName.Text;
            entered_password = textBoxLoginPassword.Text;


            is_name_correct = false;
            is_password_correct = false;


            for (int i = 0; i < sql_data.Count; i = i + 2)
            {
                if (string.Compare(entered_name, sql_data[i]) == 0)
                {
                    correct_name = sql_data[i];
                    is_name_correct = true;
                }
            }

            for (int i = 1; i < sql_data.Count; i = i + 2)
            {
                if (string.Compare(entered_password, sql_data[i]) == 0)
                {
                    correct_password = sql_data[i];
                    is_password_correct = true;
                }
            }
            if (is_name_correct == true && is_password_correct == true)
            {
                main f1 = new main();
                this.Hide();
                f1.Show();
            }
            else
            {
                MessageBox.Show("The authentication details are incorrect.");
            }

        }
    }
}
