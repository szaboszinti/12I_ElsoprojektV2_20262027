
namespace hotel2
{
    partial class Booking
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.TextBox txtGuestCount;
        private System.Windows.Forms.TextBox txtSearch;

        private System.Windows.Forms.ComboBox cmbGuest;
        private System.Windows.Forms.ComboBox cmbRoom;

        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.DateTimePicker dtpCheckOut;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.DataGridView dataGridView1;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtID = new System.Windows.Forms.TextBox();
            this.txtGuestCount = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();

            this.cmbGuest = new System.Windows.Forms.ComboBox();
            this.cmbRoom = new System.Windows.Forms.ComboBox();

            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.dtpCheckOut = new System.Windows.Forms.DateTimePicker();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.dataGridView1 = new System.Windows.Forms.DataGridView();

            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.Text = "Hotel - Foglaláskezelő";
            this.ClientSize = new System.Drawing.Size(1050, 680);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Beige;
            this.Font = new System.Drawing.Font("Arial", 10F);

            // TITLE
            this.label1.Text = "HOTEL FOGLALÁSKEZELŐ";
            this.label1.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(320, 20);
            this.label1.AutoSize = true;

            // ID
            this.label2.Text = "Foglalás azonosító:";
            this.label2.Location = new System.Drawing.Point(30, 90);
            this.label2.AutoSize = true;

            this.txtID.Location = new System.Drawing.Point(30, 115);
            this.txtID.Size = new System.Drawing.Size(230, 25);

            // GUEST
            this.label3.Text = "Vendég:";
            this.label3.Location = new System.Drawing.Point(30, 155);
            this.label3.AutoSize = true;

            this.cmbGuest.Location = new System.Drawing.Point(30, 180);
            this.cmbGuest.Size = new System.Drawing.Size(230, 25);
            this.cmbGuest.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // ROOM
            this.label4.Text = "Szobaszám:";
            this.label4.Location = new System.Drawing.Point(30, 220);
            this.label4.AutoSize = true;

            this.cmbRoom.Location = new System.Drawing.Point(30, 245);
            this.cmbRoom.Size = new System.Drawing.Size(230, 25);
            this.cmbRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // CHECK IN
            this.label5.Text = "Bejelentkezés:";
            this.label5.Location = new System.Drawing.Point(30, 285);
            this.label5.AutoSize = true;

            this.dtpCheckIn.Location = new System.Drawing.Point(30, 310);
            this.dtpCheckIn.Size = new System.Drawing.Size(230, 25);
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // CHECK OUT
            this.label6.Text = "Kijelentkezés:";
            this.label6.Location = new System.Drawing.Point(30, 350);
            this.label6.AutoSize = true;

            this.dtpCheckOut.Location = new System.Drawing.Point(30, 375);
            this.dtpCheckOut.Size = new System.Drawing.Size(230, 25);
            this.dtpCheckOut.Format = System.Windows.Forms.DateTimePickerFormat.Short;

            // GUEST COUNT
            this.label7.Text = "Vendégek száma:";
            this.label7.Location = new System.Drawing.Point(30, 415);
            this.label7.AutoSize = true;

            this.txtGuestCount.Location = new System.Drawing.Point(30, 440);
            this.txtGuestCount.Size = new System.Drawing.Size(230, 25);

            // ADD BUTTON
            this.btnAdd.Text = "Foglalás hozzáadása";
            this.btnAdd.Location = new System.Drawing.Point(30, 490);
            this.btnAdd.Size = new System.Drawing.Size(230, 35);
            this.btnAdd.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // EDIT BUTTON
            this.btnEdit.Text = "Adatok betöltése";
            this.btnEdit.Location = new System.Drawing.Point(30, 535);
            this.btnEdit.Size = new System.Drawing.Size(110, 35);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // SAVE BUTTON
            this.btnSave.Text = "Módosítás mentése";
            this.btnSave.Location = new System.Drawing.Point(150, 535);
            this.btnSave.Size = new System.Drawing.Size(110, 35);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // DELETE BUTTON
            this.btnDelete.Text = "Foglalás törlése";
            this.btnDelete.Location = new System.Drawing.Point(30, 580);
            this.btnDelete.Size = new System.Drawing.Size(230, 35);
            this.btnDelete.BackColor = System.Drawing.Color.LightCoral;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // DATAGRIDVIEW
            this.dataGridView1.Location = new System.Drawing.Point(300, 100);
            this.dataGridView1.Size = new System.Drawing.Size(720, 390);
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.RowHeadersVisible = false;

            // SEARCH
            this.txtSearch.Location = new System.Drawing.Point(380, 530);
            this.txtSearch.Size = new System.Drawing.Size(280, 25);

            // SEARCH BUTTON
            this.btnSearch.Text = "Keresés";
            this.btnSearch.Location = new System.Drawing.Point(680, 527);
            this.btnSearch.Size = new System.Drawing.Size(130, 32);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // CLEAR BUTTON
            this.btnClear.Text = "Összes foglalás";
            this.btnClear.Location = new System.Drawing.Point(830, 527);
            this.btnClear.Size = new System.Drawing.Size(150, 32);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // SEARCH LABEL
            System.Windows.Forms.Label lblSearch = new System.Windows.Forms.Label();
            lblSearch.Text = "Keresés:";
            lblSearch.Location = new System.Drawing.Point(300, 535);
            lblSearch.AutoSize = true;

            // ADD CONTROLS
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(lblSearch);

            this.Controls.Add(this.txtID);
            this.Controls.Add(this.txtGuestCount);
            this.Controls.Add(this.txtSearch);

            this.Controls.Add(this.cmbGuest);
            this.Controls.Add(this.cmbRoom);

            this.Controls.Add(this.dtpCheckIn);
            this.Controls.Add(this.dtpCheckOut);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);

            this.Controls.Add(this.dataGridView1);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
