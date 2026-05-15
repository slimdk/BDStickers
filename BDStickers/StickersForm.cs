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
    public partial class StickersForm : Form
    {
        private int selectedId = -1;

        public StickersForm()
        {
            InitializeComponent();
        }

        private void StickersForm_Load(object sender, EventArgs e)
        {
            LoadStickers();
        }

        private void LoadStickers()
        {
            dgvStickers.DataSource = DB.GetTable("SELECT * FROM Stickers");
        }

        private void ClearFields()
        {
            selectedId = -1;
            txtName.Clear();
            txtCategory.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            txtDescription.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) ||
            string.IsNullOrWhiteSpace(txtCategory.Text) ||
            string.IsNullOrWhiteSpace(txtPrice.Text) ||
            string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Количество должно быть целым числом!");
                return;
            }

            DB.Execute(
                "INSERT INTO Stickers (StickerName, Category, Price, Quantity, Description) VALUES (?, ?, ?, ?, ?)",
                txtName.Text,
                txtCategory.Text,
                price,
                quantity,
                txtDescription.Text
            );

            LoadStickers();
            ClearFields();

            MessageBox.Show("Товар добавлен!");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) ||
                string.IsNullOrWhiteSpace(txtCategory.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Цена должна быть числом!");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int quantity))
            {
                MessageBox.Show("Количество должно быть целым числом!");
                return;
            }

            DB.Execute(
                "UPDATE Stickers SET StickerName=?, Category=?, Price=?, Quantity=?, Description=? WHERE ID=?",
                txtName.Text,
                txtCategory.Text,
                price,
                quantity,
                txtDescription.Text,
                selectedId
            );

            LoadStickers();
            ClearFields();

            MessageBox.Show("Товар изменён!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите товар.");
                return;
            }

            DB.Execute("DELETE FROM Stickers WHERE ID=?", selectedId);

            LoadStickers();
            ClearFields();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadStickers();
            ClearFields();
        }

        private void dgvStickers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStickers.Rows[e.RowIndex];

            selectedId = Convert.ToInt32(row.Cells["ID"].Value);
            txtName.Text = row.Cells["StickerName"].Value.ToString();
            txtCategory.Text = row.Cells["Category"].Value.ToString();
            txtPrice.Text = row.Cells["Price"].Value.ToString();
            txtQuantity.Text = row.Cells["Quantity"].Value.ToString();
            txtDescription.Text = row.Cells["Description"].Value.ToString();
        }
    }
}

