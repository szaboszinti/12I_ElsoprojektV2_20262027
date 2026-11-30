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

        private void btnGuest_Click(object sender, EventArgs e)
        {
            new GuestForm().Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new RoomForm().Show();
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            new BookingForm().Show();
        }
    }
}
