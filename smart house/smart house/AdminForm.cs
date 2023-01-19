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
    public partial class AdminForm : Form
    {
        App app;
        LoginForm login;
        List<Complaint> adminComplaints = new List<Complaint>();
        public AdminForm(App app, LoginForm login)
        {
            InitializeComponent();
            this.app = app;
            this.login = login;

            foreach(var complaint in app.Complaints)
            {
                if(complaint.ToAdmin == true)
                {
                    listBoxComplaints.Items.Add(complaint.Type.ToString() + " on " + complaint.Date);
                    adminComplaints.Add(complaint);
                }
            }

            foreach(var e in app.SpecialEvents)
            {
                listBoxEvents.Items.Add(e.Name);
            }

            textBoxHouseRules.Text = app.HouseRules;
        }

        private void buttonRemoveComplaint_Click(object sender, EventArgs e)
        {
            Complaint complaint = adminComplaints[listBoxComplaints.SelectedIndex];

            app.RemoveComplaint(complaint);
            adminComplaints.Remove(complaint);

            listBoxComplaints.Items.Clear();
            foreach(var c in adminComplaints)
            {
                listBoxComplaints.Items.Add(complaint.Type.ToString() + " on " + complaint.Date);
            }
        }

        private void buttonInfoOfComplaint_Click(object sender, EventArgs e)
        {
            if (listBoxComplaints.SelectedIndex != -1)
            {
                Complaint complaint = adminComplaints[listBoxComplaints.SelectedIndex];
                MessageBox.Show(complaint.GetAdminInfo());
            }
        }

        private void buttonRemoveEvent_Click(object sender, EventArgs e)
        {
            SpecialEvent specEvent = app.SpecialEvents[listBoxEvents.SelectedIndex];

            app.RemoveSpecialEvent(specEvent);

            listBoxEvents.Items.Clear();
            foreach(var ev in app.SpecialEvents)
            {
                listBoxEvents.Items.Add(ev.Name);
            }
        }
        
        private void buttonCreateEvent_Click(object sender, EventArgs e)
        {
            SpecialEvent newEvent = new SpecialEvent();

            newEvent.Name = textBoxName.Text;
            newEvent.Description = textBoxDescription.Text;
            newEvent.Date = dateTimePicker1.Text;
            newEvent.Type = textBoxType.Text;

            app.AddSpecialEvent(newEvent);

            listBoxEvents.Items.Clear();
            foreach (var ev in app.SpecialEvents)
            {
                listBoxEvents.Items.Add(ev.Name);
            }


            textBoxName.Clear();
            textBoxDescription.Clear();
            textBoxType.Clear();
            dateTimePicker1.Value = DateTimePicker.MinimumDateTime;
        }

        private void buttonChangeRules_Click(object sender, EventArgs e)
        {
            app.HouseRules = textBoxHouseRules.Text;

            textBoxHouseRules.Clear();
            textBoxHouseRules.Text = app.HouseRules;
        }

        private void AdminForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            login.Close();
        }

        private void buttonInfoEvent_Click(object sender, EventArgs e)
        {
            if (listBoxEvents.SelectedIndex != -1)
            {
                SpecialEvent specEvent = app.SpecialEvents[listBoxEvents.SelectedIndex];
                
                MessageBox.Show(specEvent.GetInfo());
            }
        }
    }
}

