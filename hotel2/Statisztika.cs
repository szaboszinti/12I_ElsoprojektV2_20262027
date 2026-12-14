
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace hotel2
{
    public partial class Statistika : Form
    {
        public Statistika()
        {
            InitializeComponent();

            this.Text = "Statisztika";
            this.Size = new Size(400, 350);

            Label lblTitle = new Label();
            lblTitle.Text = "Szállodai statisztika";
            lblTitle.Font = new Font("Arial", 16, FontStyle.Bold);
            lblTitle.Location = new Point(70, 25);
            lblTitle.AutoSize = true;
            this.Controls.Add(lblTitle);

            int vendeg = SorokSzama("vendegek.cs");
            int szoba = SorokSzama("szobak.cs");
            int foglalas = SorokSzama("foglalasok.cs");

            decimal bevetel = 0;

            if (File.Exists("foglalasok.cs"))
            {
                string[] sorok = File.ReadAllLines("foglalasok.cs");

                for (int i = 1; i < sorok.Length; i++)
                {
                    string[] adatok = sorok[i].Split(';');

                    if (adatok.Length >= 7)
                    {
                        decimal ar;

                        if (decimal.TryParse(adatok[6], out ar))
                        {
                            bevetel += ar;
                        }
                    }
                }
            }

            Label lblVendeg = new Label();
            lblVendeg.Text = "Vendégek száma: " + vendeg;
            lblVendeg.Location = new Point(50, 90);
            lblVendeg.AutoSize = true;
            this.Controls.Add(lblVendeg);

            Label lblSzoba = new Label();
            lblSzoba.Text = "Szobák száma: " + szoba;
            lblSzoba.Location = new Point(50, 130);
            lblSzoba.AutoSize = true;
            this.Controls.Add(lblSzoba);

            Label lblFoglalas = new Label();
            lblFoglalas.Text = "Foglalások száma: " + foglalas;
            lblFoglalas.Location = new Point(50, 170);
            lblFoglalas.AutoSize = true;
            this.Controls.Add(lblFoglalas);

            Label lblBevetel = new Label();
            lblBevetel.Text = "Összes bevétel: " + bevetel + " Ft";
            lblBevetel.Location = new Point(50, 210);
            lblBevetel.AutoSize = true;
            this.Controls.Add(lblBevetel);
        }

        private int SorokSzama(string fajl)
        {
            if (!File.Exists(fajl))
                return 0;

            return Math.Max(0, File.ReadAllLines(fajl).Length - 1);
        }
    }
}
