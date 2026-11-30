using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Windows.Forms;
using System.IO;

namespace hotel
{
    public partial class Form1 : Form
    {
        public Form1()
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
    

        private void btnGuest_Click(object sender, EventArgs e)
        {
            new GuestForm().Show();
        }
    }
}
