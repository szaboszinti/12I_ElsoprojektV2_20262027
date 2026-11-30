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

        public class Guest
        {
            public int ID { get; set; }
            public string Name { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }

            public string ToString()
            {
                return this.ID + ";" + this.Name + ";" + this.Phone + ";" + this.Email;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "" || txtName.Text == "" || txtPhone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
                return;
            }
            else
            {
                Guest g = new Guest();
                g.ID = guest.Count + 1;
                g.Name = txtName.Text;
                g.Phone = txtPhone.Text;
                g.Email = txtEmail.Text;
                guest.Add(g);
                StreamWriter sw = new StreamWriter("guests.csv", true);
                sw.WriteLine(guest.ToString());
                sw.Close();
            }

            dataGridView1.DataSource = guest;
        }


        private void GuestForm_Load(object sender, EventArgs e)
        {
            string[] s = File.ReadAllLines("guests.csv");
            for (int i = 0; i < s.Length; i++)
            {
                string[] d = s[i].Split(';');
                Guest g = new Guest();
                g.ID = int.Parse(d[0]);
                g.Name = d[1];
                g.Phone = d[2];
                g.Email = d[3];
                guest.Add(g);
            }

            dataGridView1.DataSource = guest;
        }
    }
}
