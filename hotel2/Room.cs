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
using System.Xml.Linq;

namespace hotel2
{
    public partial class Room : Form
    {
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

        public static BindingList<Room.Szoba> rooms = new BindingList<Room.Szoba>();
        int index;
        public Room()
        {
            InitializeComponent();
        }

        private void SaveRooms()
        {
            StreamWriter sw = new StreamWriter("szobak.cs");

            sw.WriteLine("RoomNumber;Type;Capacity;PricePerNight;Equipment;isActive");

            foreach (Szoba s in rooms)
            {
                sw.WriteLine(s.RoomNumber + ";" + s.Type + ";" + s.Capacity + ";" + s.PricePerNight + ";" + s.Equipment + ";" + s.IsActive);
            }

            sw.Close();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if(txtRoomNum.Text == "" || txtType.Text == "" || txtCap.Text == "" || txtPPN.Text == "" || txtEq.Text == "")
            {
                MessageBox.Show("Kérem töltse ki az összes mezőt!");
                return;
            }
            else
            {
                Szoba s = new Szoba();
                s.RoomNumber = int.Parse(txtRoomNum.Text);
                s.Type = txtType.Text;
                s.Capacity = int.Parse(txtCap.Text);
                s.PricePerNight = decimal.Parse(txtPPN.Text);
                s.Equipment = txtEq.Text;
                s.IsActive = checkAct.Checked;
                rooms.Add(s);
                SaveRooms();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = rooms;
                MessageBox.Show("A szoba hozzáadva!");
            }   
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Kérem válasszon ki egy szobát!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            rooms.RemoveAt(index);
            SaveRooms();


            dataGridView1.DataSource = null;
            dataGridView1.DataSource = rooms;

            MessageBox.Show("Szoba törölve!");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy vendéget!");
                return;
            }

            index = dataGridView1.CurrentRow.Index;

            txtRoomNum.Text = rooms[index].RoomNumber.ToString();
            txtType.Text = rooms[index].Type;
            txtCap.Text = rooms[index].Capacity.ToString();
            txtPPN.Text = rooms[index].PricePerNight.ToString();
            txtEq.Text = rooms[index].Equipment;
            checkAct.Checked = rooms[index].IsActive;


        }

        private void Room_Load(object sender, EventArgs e)
        {
            if (File.Exists("szobak.cs"))
            {
                string[] sorok = File.ReadAllLines("szobak.cs");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] darabok = sorok[i].Split(';');

                    Szoba s = new Szoba();
                    s.RoomNumber = int.Parse(darabok[0]);
                    s.Type = darabok[1];
                    s.Capacity = int.Parse(darabok[2]);
                    s.PricePerNight = decimal.Parse(darabok[3]);
                    s.Equipment = darabok[4];
                    s.IsActive = bool.Parse(darabok[5]);
                    rooms.Add(s);
                }
                dataGridView1.DataSource = rooms;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtRoomNum.Text == "" || txtCap.Text == "" || txtType.Text == "" || txtPPN.Text == "" || txtEq.Text == "")
            {
                MessageBox.Show("Töltsd ki az összes mezőt!");
                return;
            }

            rooms[index].RoomNumber = int.Parse(txtRoomNum.Text);
            rooms[index].Type = txtType.Text;
            rooms[index].Capacity = int.Parse(txtCap.Text);
            rooms[index].PricePerNight = decimal.Parse(txtPPN.Text);
            rooms[index].Equipment = txtEq.Text;
            rooms[index].IsActive = checkAct.Checked;
            SaveRooms();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = rooms;

            MessageBox.Show("Sikeres módosítás!");
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindingList<Szoba> talalatok = new BindingList<Szoba>();
            foreach (Szoba s in rooms)
            {
                if (s.RoomNumber.ToString().Contains(txtSearch.Text) ||
                    s.Type.ToLower().Contains(txtSearch.Text.ToLower()) ||
                    s.Capacity.ToString().Contains(txtSearch.Text) ||
                    s.PricePerNight.ToString().Contains(txtSearch.Text.ToLower()) ||
                    s.Equipment.ToLower().Contains(txtSearch.Text.ToLower()))
                {
                    talalatok.Add(s);
                }
            }
            dataGridView1.DataSource = talalatok;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dataGridView1.DataSource = rooms;
        }
    }
}
