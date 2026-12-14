
namespace hotel2
{
    partial class Guest
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtSearch;

        private System.Windows.Forms.Button button1;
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
            this.txtId = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtSearch = new System.Windows.Forms.TextBox();

            this.button1 = new System.Windows.Forms.Button();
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

            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();

            // FORM
            this.Text = "Hotel - Vendégkezelő";
            this.ClientSize = new System.Drawing.Size(950, 600);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.Beige;
            this.Font = new System.Drawing.Font("Arial", 10F);

            // TITLE
            this.label1.Text = "HOTEL VENDÉGKEZELŐ";
            this.label1.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.SaddleBrown;
            this.label1.Location = new System.Drawing.Point(280, 20);
            this.label1.AutoSize = true;

            // ID
            this.label2.Text = "Azonosító:";
            this.label2.Location = new System.Drawing.Point(30, 100);
            this.label2.AutoSize = true;

            this.txtId.Location = new System.Drawing.Point(30, 125);
            this.txtId.Size = new System.Drawing.Size(220, 25);

            // NAME
            this.label3.Text = "Név:";
            this.label3.Location = new System.Drawing.Point(30, 165);
            this.label3.AutoSize = true;

            this.txtName.Location = new System.Drawing.Point(30, 190);
            this.txtName.Size = new System.Drawing.Size(220, 25);

            // PHONE
            this.label4.Text = "Telefonszám:";
            this.label4.Location = new System.Drawing.Point(30, 230);
            this.label4.AutoSize = true;

            this.txtPhone.Location = new System.Drawing.Point(30, 255);
            this.txtPhone.Size = new System.Drawing.Size(220, 25);

            // EMAIL
            this.label5.Text = "E-mail:";
            this.label5.Location = new System.Drawing.Point(30, 295);
            this.label5.AutoSize = true;

            this.txtEmail.Location = new System.Drawing.Point(30, 320);
            this.txtEmail.Size = new System.Drawing.Size(220, 25);

            // ADD BUTTON
            this.button1.Text = "Hozzáadás";
            this.button1.Location = new System.Drawing.Point(30, 370);
            this.button1.Size = new System.Drawing.Size(220, 35);
            this.button1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // EDIT BUTTON
            this.btnEdit.Text = "Adatok betöltése";
            this.btnEdit.Location = new System.Drawing.Point(30, 415);
            this.btnEdit.Size = new System.Drawing.Size(105, 35);
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // SAVE BUTTON
            this.btnSave.Text = "Mentés";
            this.btnSave.Location = new System.Drawing.Point(145, 415);
            this.btnSave.Size = new System.Drawing.Size(105, 35);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // DELETE BUTTON
            this.btnDelete.Text = "Törlés";
            this.btnDelete.Location = new System.Drawing.Point(30, 460);
            this.btnDelete.Size = new System.Drawing.Size(220, 35);
            this.btnDelete.BackColor = System.Drawing.Color.LightCoral;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // DATAGRIDVIEW
            this.dataGridView1.Location = new System.Drawing.Point(290, 100);
            this.dataGridView1.Size = new System.Drawing.Size(630, 350);
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.MultiSelect = false;
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.RowHeadersVisible = false;

            // SEARCH
            this.label6.Text = "Keresés:";
            this.label6.Location = new System.Drawing.Point(290, 480);
            this.label6.AutoSize = true;

            this.txtSearch.Location = new System.Drawing.Point(365, 475);
            this.txtSearch.Size = new System.Drawing.Size(250, 25);

            // SEARCH BUTTON
            this.btnSearch.Text = "Keresés";
            this.btnSearch.Location = new System.Drawing.Point(630, 472);
            this.btnSearch.Size = new System.Drawing.Size(120, 32);
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // CLEAR BUTTON
            this.btnClear.Text = "Összes vendég";
            this.btnClear.Location = new System.Drawing.Point(770, 472);
            this.btnClear.Size = new System.Drawing.Size(150, 32);
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // ADD CONTROLS
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);

            this.Controls.Add(this.txtId);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtSearch);

            this.Controls.Add(this.button1);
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
