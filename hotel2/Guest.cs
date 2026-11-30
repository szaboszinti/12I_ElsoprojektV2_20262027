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

namespace hotel2
{
    public partial class Guest : Form
    {
        private BindingList<Guest> guests = new BindingList<Guest>();

        public class Guests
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
        public Guest()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtId.Text == "" || txtName.Text == "" || txtPhone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
                return;
            }
            else
            {
                Guests g = new Guests();
                g.ID = int.Parse(txtId.Text);
                g.Name = txtName.Text;
                g.Phone = txtPhone.Text;
                g.Email = txtEmail.Text;
                guests.Add(g);
                StreamWriter sw = new StreamWriter("vendegek.csv", true);
                sw.WriteLine(g.ToString());
                sw.Close();
            }
        }
    }
}
