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
using static hotel2.Room;

namespace hotel2
{
    public partial class Booking : Form
    {
        public class Bookings
        {
            public int ID { get; set; }
            public int GuestID { get; set; }
            public int RoomNumber { get; set; }
            public DateTime CheckIn { get; set; }
            public DateTime CheckOut { get; set; }
            public int NumberOfGuests { get; set; }
            public decimal TotalPrice { get; set; }
        }

        BindingList<Bookings> bookings = new BindingList<Bookings>();
        int index;

        public static void SaveBookings(BindingList<Bookings> bookings)
        {
            StreamWriter sw = new StreamWriter("foglalasok.cs");
            sw.WriteLine("Id;GuestId;RoomNumber;CheckIn;CheckOut;GuestCount;TotalPrice");
            foreach (Bookings f in bookings)
            {
                sw.WriteLine(
                    f.ID + ";" +
                    f.GuestID + ";" +
                    f.RoomNumber + ";" +
                    f.CheckIn.ToString("yyyy-MM-dd") + ";" +
                    f.CheckOut.ToString("yyyy-MM-dd") + ";" +
                    f.NumberOfGuests + ";" +
                    f.TotalPrice);
            }
            sw.Close();
        }

        public Booking()
        {
            
            InitializeComponent();
            this.Load += Booking_Load;
        }

        private void Booking_Load(object sender, EventArgs e)
        { 

            Guest.guests.Clear();
            

            if (File.Exists("vendegek.cs"))
            {
                string[] sorok = File.ReadAllLines("vendegek.cs");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] adatok = sorok[i].Split(';');

                    Guest.Vendeg v = new Guest.Vendeg();
                    v.ID = int.Parse(adatok[0]);
                    v.Name = adatok[1];
                    v.Phone = adatok[2];
                    v.Email = adatok[3];

                    Guest.guests.Add(v);
                }
            }

            Room.rooms.Clear();

            if (File.Exists("szobak.cs"))
            {
                string[] sorok = File.ReadAllLines("szobak.cs");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] adatok = sorok[i].Split(';');

                    Room.Szoba s = new Room.Szoba();
                    s.RoomNumber = int.Parse(adatok[0]);
                    s.Type = adatok[1];
                    s.Capacity = int.Parse(adatok[2]);
                    s.PricePerNight = decimal.Parse(adatok[3]);
                    s.Equipment = adatok[4];
                    s.IsActive = bool.Parse(adatok[5]);

                    Room.rooms.Add(s);
                }
            }


            cmbGuest.DataSource = Guest.guests;
            cmbGuest.DisplayMember = "Name";
            cmbGuest.ValueMember = "ID";

            cmbRoom.DataSource = Room.rooms;
            cmbRoom.DisplayMember = "RoomNumber";
            cmbRoom.ValueMember = "RoomNumber";

    
            if (File.Exists("foglalasok.cs"))
            {
                if (File.Exists("foglalasok.cs"))
                {
                    string[] sorok = File.ReadAllLines("foglalasok.cs");

                    for (int i = 1; i < sorok.Length; i++)
                    {
                        string[] adatok = sorok[i].Split(';');

                        Bookings f = new Bookings();
                        f.ID = int.Parse(adatok[0]);
                        f.GuestID = int.Parse(adatok[1]);
                        f.RoomNumber = int.Parse(adatok[2]);
                        f.CheckIn = DateTime.Parse(adatok[3]);
                        f.CheckOut = DateTime.Parse(adatok[4]);
                        f.NumberOfGuests = int.Parse(adatok[5]);
                        f.TotalPrice = decimal.Parse(adatok[6]);

                        bookings.Add(f);
                    }
                    dataGridView1.DataSource = bookings;
                }
            }
        }

        

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtID.Text == "" || cmbGuest.SelectedItem == null || cmbRoom.SelectedItem == null || dtpCheckIn.Value == DateTime.MinValue || dtpCheckOut.Value == DateTime.MinValue || txtGuestCount.Text == "")
            {
                MessageBox.Show("Töltsd ki az összes mezőt!");
                return;
            }

            bookings[index].ID = int.Parse(txtID.Text);
            bookings[index].GuestID = Convert.ToInt32(cmbGuest.SelectedValue);
            bookings[index].RoomNumber = Convert.ToInt32(cmbRoom.SelectedValue);
            bookings[index].CheckIn = dtpCheckIn.Value.Date;
            bookings[index].CheckOut = dtpCheckOut.Value.Date;
            bookings[index].NumberOfGuests = int.Parse(txtGuestCount.Text);

            SaveBookings(bookings);
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bookings;

            MessageBox.Show("Sikeres módosítás!");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(cmbGuest.SelectedItem == null || cmbRoom.SelectedItem == null || dtpCheckIn.Value == DateTime.MinValue || dtpCheckOut.Value == DateTime.MinValue || txtGuestCount.Text == "")
            {
                MessageBox.Show("Válassz vendéget és szobát!");
                return;
            }

            if(txtGuestCount.Text == "")
            {
                MessageBox.Show("Add meg a vendégek számát!");
                return;
            }

            int guestCount;
            if(!int.TryParse(txtGuestCount.Text, out guestCount))
            {
                MessageBox.Show("Hibás vendégszám!");
                return;
            }
            if (guestCount <= 0)
            {
                MessageBox.Show("Legalább 1 vendéget kell választanod!");
                return;
            }

            int GuestID = Convert.ToInt32(cmbGuest.SelectedValue);
            int RoomNumber = Convert.ToInt32(cmbRoom.SelectedValue);

            DateTime from = dtpCheckIn.Value.Date;
            DateTime to = dtpCheckOut.Value.Date;

            if (from >= to)
            {
                MessageBox.Show("A bejelentkezési dátum nem lehet nagyobb vagy egyenlő a kijelentkezési dátummal!");
                return;
            }

            Room.Szoba room = null;
            foreach(Room.Szoba s in Room.rooms)
            {
                if (s.RoomNumber == RoomNumber)
                {
                    room = s;
                    break;
                }
            }

            if (room == null || room.IsActive == false)
            {
                MessageBox.Show("Ez a szoba nem aktív!");
                return;
            }

            if (guestCount > room.Capacity)
            {
                MessageBox.Show("Túl sok vendég ehhez a szobához!");
                return;
            }

            foreach (Bookings f in bookings)
            {
                if (f.RoomNumber == RoomNumber &&
                    f.CheckIn < to && f.CheckOut > from)
                {
                    MessageBox.Show("A szoba már foglalt!");
                    return;
                }
            }

            Bookings booking = new Bookings();
            

            booking.ID = bookings.Count + 1;
            booking.GuestID = GuestID;
            booking.RoomNumber = RoomNumber;
            booking.CheckIn = from;
            booking.CheckOut = to;
            booking.NumberOfGuests = guestCount;

            int napok = (to - from).Days;

            booking.TotalPrice = room.PricePerNight * napok;

            bookings.Add(booking);

            StreamWriter sw = new StreamWriter("foglalasok.cs");

            sw.WriteLine("Id;GuestId;RoomNumber;CheckIn;CheckOut;GuestCount;TotalPrice");

            foreach (Bookings f in bookings)
            {
                sw.WriteLine(
                    f.ID + ";" +
                    f.GuestID + ";" +
                    f.RoomNumber + ";" +
                    f.CheckIn.ToString("yyyy-MM-dd") + ";" +
                    f.CheckOut.ToString("yyyy-MM-dd") + ";" +
                    f.NumberOfGuests + ";" +
                    f.TotalPrice);
            }

            sw.Close();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bookings;
            MessageBox.Show("Foglalás sikeresen létrehozva!");





        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy foglalást!");
                return;
            }

            index = dataGridView1.CurrentRow.Index;

            txtID.Text = bookings[index].ID.ToString();
            cmbGuest.Text = bookings[index].GuestID.ToString();
            cmbRoom.Text = bookings[index].RoomNumber.ToString();
            dtpCheckIn.Text = bookings[index].CheckIn.ToString();
            dtpCheckOut.Text = bookings[index].CheckOut.ToString();
            txtGuestCount.Text = bookings[index].NumberOfGuests.ToString();
          


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Kérem válasszon ki egy Foglalást!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            bookings.RemoveAt(index);
            SaveBookings(bookings);


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = bookings;

            MessageBox.Show("Foglalás törölve!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindingList<Bookings> talalatok = new BindingList<Bookings>();
            foreach (Bookings b in bookings)
            {
                if (b.RoomNumber.ToString().Contains(txtSearch.Text) ||
                    b.GuestID.ToString().Contains(txtSearch.Text) ||
                    b.CheckIn.ToString().Contains(txtSearch.Text) ||
                    b.CheckOut.ToString().Contains(txtSearch.Text))
                {
                    talalatok.Add(b);
                }
            }
            dataGridView1.DataSource = talalatok;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dataGridView1.DataSource = bookings;
        }
    }
}
