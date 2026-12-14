
namespace hotel2
{
    partial class Room
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtRoomNum;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtCap;
        private System.Windows.Forms.TextBox txtPPN;
        private System.Windows.Forms.TextBox txtEq;
        private System.Windows.Forms.TextBox txtSearch;

        private System.Windows.Forms.CheckBox checkAct;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnSave;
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
            this.txtRoomNum = new System.Windows.Forms.TextBox();
            this.txtType = new System.Windows.Forms.TextBox();
            this.txtCap = new System.Windows.Forms.TextBox();
            this.txtPPN = new System.Windows.Forms.TextBox();
            this.txtEq = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();

            this.checkAct = new System.Windows.Forms.CheckBox();

            this.btnAdd = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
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
            this.Text = "Hotel - Szobakezelő";
            this.ClientSize = new System.Drawing.Size(1050, 650);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Beige;
            this.Font = new System.Drawing.Font("Arial", 10F);

            // TITLE
            this.label1.Text = "HOTEL SZOBAKEZELŐ";
            this.label1.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(350, 20);
            this.label1.AutoSize = true;

            // ROOM NUMBER
            this.label2.Text = "Szobaszám:";
            this.label2.Location = new System.Drawing.Point(30, 95);
            this.label2.AutoSize = true;

            this.txtRoomNum.Location = new System.Drawing.Point(30, 120);
            this.txtRoomNum.Size = new System.Drawing.Size(230, 25);

            // TYPE
            this.label3.Text = "Szoba típusa:";
            this.label3.Location = new System.Drawing.Point(30, 160);
            this.label3.AutoSize = true;

            this.txtType.Location = new System.Drawing.Point(30, 185);
            this.txtType.Size = new System.Drawing.Size(230, 25);

            // CAPACITY
            this.label4.Text = "Férőhelyek száma:";
            this.label4.Location = new System.Drawing.Point(30, 225);
            this.label4.AutoSize = true;

            this.txtCap.Location = new System.Drawing.Point(30, 250);
            this.txtCap.Size = new System.Drawing.Size(230, 25);

            // PRICE
            this.label5.Text = "Ár / éjszaka:";
            this.label5.Location = new System.Drawing.Point(30, 290);
            this.label5.AutoSize = true;

            this.txtPPN.Location = new System.Drawing.Point(30, 315);
            this.txtPPN.Size = new System.Drawing.Size(230, 25);

            // EQUIPMENT
            this.label6.Text = "Felszereltség:";
            this.label6.Location = new System.Drawing.Point(30, 355);
            this.label6.AutoSize = true;

            this.txtEq.Location = new System.Drawing.Point(30, 380);
            this.txtEq.Size = new System.Drawing.Size(230, 25);

            // ACTIVE CHECKBOX
            this.checkAct.Text = "Aktív szoba";
            this.checkAct.Location = new System.Drawing.Point(30, 420);
            this.checkAct.AutoSize = true;

            // ADD BUTTON
            this.btnAdd.Text = "Szoba hozzáadása";
            this.btnAdd.Location = new System.Drawing.Point(30, 465);
            this.btnAdd.Size = new System.Drawing.Size(230, 35);
            this.btnAdd.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // EDIT BUTTON
            this.btnEdit.Text = "Adatok betöltése";
            this.btnEdit.Location = new System.Drawing.Point(30, 510);
            this.btnEdit.Size = new System.Drawing.Size(110, 35);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // SAVE BUTTON
            this.btnSave.Text = "Módosítás mentése";
            this.btnSave.Location = new System.Drawing.Point(150, 510);
            this.btnSave.Size = new System.Drawing.Size(110, 35);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // DELETE BUTTON
            this.btnDelete.Text = "Szoba törlése";
            this.btnDelete.Location = new System.Drawing.Point(30, 555);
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

            // SEARCH LABEL
            this.label7.Text = "Keresés:";
            this.label7.Location = new System.Drawing.Point(300, 525);
            this.label7.AutoSize = true;

            // SEARCH TEXTBOX
            this.txtSearch.Location = new System.Drawing.Point(380, 520);
            this.txtSearch.Size = new System.Drawing.Size(280, 25);

            // SEARCH BUTTON
            this.btnSearch.Text = "Keresés";
            this.btnSearch.Location = new System.Drawing.Point(680, 517);
            this.btnSearch.Size = new System.Drawing.Size(130, 32);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // CLEAR BUTTON
            this.btnClear.Text = "Összes szoba";
            this.btnClear.Location = new System.Drawing.Point(830, 517);
            this.btnClear.Size = new System.Drawing.Size(150, 32);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ADD CONTROLS
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);

            this.Controls.Add(this.txtRoomNum);
            this.Controls.Add(this.txtType);
            this.Controls.Add(this.txtCap);
            this.Controls.Add(this.txtPPN);
            this.Controls.Add(this.txtEq);
            this.Controls.Add(this.txtSearch);

            this.Controls.Add(this.checkAct);

            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);

            this.Controls.Add(this.dataGridView1);

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
