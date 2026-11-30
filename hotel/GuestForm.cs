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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace hotel
{
    public partial class GuestForm : Form
    {
        private BindingList<Guest> guest = new BindingList<Guest>();
        public GuestForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtID.Text == "" || txtName.Text == "" || txtPhone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
                return;
            }
            else
            {
                Guest guest = new Guest();
                guest.ID = guest.Count + 1;
                guest.Name = txtName.Text;
                guest.Phone = txtPhone.Text;
                guest.Email = txtEmail.Text;
                guest.Add(guest);
                StreamWriter sw = new StreamWriter("guests.csv", true);
                sw.WriteLine(guest.ToString());
                sw.Close();
            }

            dataGridView1.DataSource = guest;
        }

        

    }
}
