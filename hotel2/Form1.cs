using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace hotel2
{


    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Guest guest = new Guest();
            guest.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Room room = new Room();
            room.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Booking booking = new Booking();
            booking.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            
            Statistika stat = new Statistika();
            stat.Show();
        }
    }
    
}
