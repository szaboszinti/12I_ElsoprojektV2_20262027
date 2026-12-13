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
    public class Vendeg
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public override string ToString()
        {
            return this.ID + ";" + this.Name + ";" + this.Phone + ";" + this.Email;
        }
    }


    public class Szoba
    {
        public int RoomNumber { get; set; }
        public string Type { get; set; }
        public int Capacity { get; set; }
        public decimal PricePerNight { get; set; }
        public string Equipment { get; set; }
        public bool IsActive { get; set; }
        public override string ToString()
        {
            return this.RoomNumber + ";" + this.Type + ";" + this.Capacity + ";" + this.PricePerNight + ";" + this.Equipment + ";" + this.IsActive;
        }
    }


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
    }
}
