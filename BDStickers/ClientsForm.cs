using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDStickers
{
    public partial class ClientsForm : Form
    {
        private int selectedId = -1;

        public ClientsForm()
        {
            InitializeComponent();
        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void LoadClients()
        {
            dgvClients.DataSource = DB.GetTable("SELECT * FROM Clients");
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            DB.Execute(
                "INSERT INTO Clients (FullName, Phone, Email, Address) VALUES (?, ?, ?, ?)",
                txtFullName.Text,
                txtPhone.Text,
                txtEmail.Text,
                txtAddress.Text
            );

            LoadClients();
            ClearFields();

            MessageBox.Show("Клиент добавлен!");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите клиента.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            DB.Execute(
                "UPDATE Clients SET FullName=?, Phone=?, Email=?, Address=? WHERE ID=?",
                txtFullName.Text,
                txtPhone.Text,
                txtEmail.Text,
                txtAddress.Text,
                selectedId
            );

            LoadClients();
            ClearFields();

            MessageBox.Show("Клиент изменён!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите клиента.");
                return;
            }

            DB.Execute("DELETE FROM Clients WHERE ID=?", selectedId);

            LoadClients();
            ClearFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadClients();
            ClearFields();
        }

        private void dgvClients_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvClients.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            txtFullName.Text = row.Cells["FullName"].Value.ToString();
            txtPhone.Text = row.Cells["Phone"].Value.ToString();
            txtEmail.Text = row.Cells["Email"].Value.ToString();
            txtAddress.Text = row.Cells["Address"].Value.ToString();
        }
    }
}
