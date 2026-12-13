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
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace hotel2
{
    public partial class Guest : Form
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
        public static BindingList<Guest.Vendeg> guests = new BindingList<Guest.Vendeg>();
        int index;
        public Guest()
        {
            InitializeComponent();
        }
        private void Mentes()
        {
            StreamWriter sw = new StreamWriter("vendegek.cs");

            sw.WriteLine("ID;Name;Phone;Email");

            foreach (Vendeg v in guests)
            {
                sw.WriteLine(v.ID + ";" + v.Name + ";" + v.Phone + ";" + v.Email);
            }

            sw.Close();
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
                Vendeg v = new Vendeg();
                v.ID = int.Parse(txtId.Text);
                v.Name = txtName.Text;
                v.Phone = txtPhone.Text;
                v.Email = txtEmail.Text;
                guests.Add(v);
               Mentes();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = guests;
                MessageBox.Show("A vendég hozzáadva!");

            }
            
            

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Kérem válasszon ki egy vendéget!");
                return;
            }

            int index = dataGridView1.SelectedRows[0].Index;

            guests.RemoveAt(index);
            Mentes();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = guests;

            MessageBox.Show("A vendég törölve!");

        }

        private void Guest_Load(object sender, EventArgs e)
        {
            if (File.Exists("vendegek.cs"))
            {
                string[] sorok = File.ReadAllLines("vendegek.cs");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] darabok = sorok[i].Split(';');

                    Vendeg v = new Vendeg();
                    v.ID = int.Parse(darabok[0]);
                    v.Name = darabok[1];
                    v.Phone = darabok[2];
                    v.Email = darabok[3];

                    guests.Add(v);
                }
            }

            dataGridView1.DataSource = guests;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy vendéget!");
                return;
            }

            index = dataGridView1.CurrentRow.Index;

            txtId.Text = guests[index].ID.ToString();
            txtName.Text = guests[index].Name;
            txtPhone.Text = guests[index].Phone;
            txtEmail.Text = guests[index].Email;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtName.Text == "" ||
                txtPhone.Text == "" || txtEmail.Text == "")
            {
                MessageBox.Show("Töltsd ki az összes mezőt!");
                return;
            }

            guests[index].ID = int.Parse(txtId.Text);
            guests[index].Name = txtName.Text;
            guests[index].Phone = txtPhone.Text;
            guests[index].Email = txtEmail.Text;

            Mentes();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = guests;

            MessageBox.Show("Sikeres módosítás!");
           
        }
        

        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindingList<Vendeg> talalatok = new BindingList<Vendeg>();

            foreach (Vendeg v in guests)
            {
                if (v.ID.ToString().Contains(txtSearch.Text) ||
                    v.Name.ToLower().Contains(txtSearch.Text.ToLower()) ||
                    v.Phone.Contains(txtSearch.Text) ||
                    v.Email.ToLower().Contains(txtSearch.Text.ToLower()))
                {
                    talalatok.Add(v);
                }
            }

            dataGridView1.DataSource = talalatok;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dataGridView1.DataSource = guests;
        }


        
    }
    
}
