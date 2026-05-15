using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDStickers
{
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
        }

        private void OrdersForm_Load(object sender, EventArgs e)
        {
            LoadClients();
            LoadStickers();
            LoadOrders();
        }

        private void LoadClients()
        {
            DataTable clients = DB.GetTable("SELECT ID, FullName FROM Clients");

            cmbClient.DataSource = clients;
            cmbClient.DisplayMember = "FullName";
            cmbClient.ValueMember = "ID";
        }

        private void LoadStickers()
        {
            DataTable stickers = DB.GetTable("SELECT ID, StickerName, Price, Quantity FROM Stickers");

            cmbSticker.DataSource = stickers;
            cmbSticker.DisplayMember = "StickerName";
            cmbSticker.ValueMember = "ID";
        }

        private void LoadOrders()
        {
            dgvOrders.DataSource = DB.GetTable(
                "SELECT Orders.ID, Clients.FullName, Orders.OrderDate, Orders.TotalAmount, Orders.Status " +
                "FROM Orders INNER JOIN Clients ON Orders.ClientID = Clients.ID"
            );
        }

        private void btnCreateOrder_Click(object sender, EventArgs e)
        {
            if (cmbClient.SelectedValue == null || cmbSticker.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента и товар.");
                return;
            }

            // Проверка количества
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
            {
                MessageBox.Show("Введите корректное количество.");
                return;
            }

            // Получаем данные о стикере
            DataRowView stickerRow = cmbSticker.SelectedItem as DataRowView;
            if (stickerRow == null)
            {
                MessageBox.Show("Ошибка выбора товара.");
                return;
            }

            int clientId = Convert.ToInt32(cmbClient.SelectedValue);
            int stickerId = Convert.ToInt32(cmbSticker.SelectedValue);
            double price = Convert.ToDouble(stickerRow["Price"]);
            int stockQuantity = Convert.ToInt32(stickerRow["Quantity"]);

            if (quantity > stockQuantity)
            {
                MessageBox.Show("Недостаточно товара на складе.");
                return;
            }

            double total = price * quantity;

            // --- Создание заказа в Orders ---
            using (OleDbConnection conn = new OleDbConnection(DB.ConnectionString))
            {
                conn.Open();

                using (OleDbCommand cmd = new OleDbCommand(
                    "INSERT INTO [Orders] ([ClientID], [OrderDate], [TotalAmount], [Status]) VALUES (?, ?, ?, ?)", conn))
                {
                    cmd.Parameters.Add("ClientID", OleDbType.Integer).Value = clientId;
                    cmd.Parameters.Add("OrderDate", OleDbType.Date).Value = DateTime.Now;
                    cmd.Parameters.Add("TotalAmount", OleDbType.Double).Value = total;
                    cmd.Parameters.Add("Status", OleDbType.VarChar).Value = "Новый";

                    cmd.ExecuteNonQuery();
                }

                // Получаем ID созданного заказа
                int orderId;
                using (OleDbCommand cmdId = new OleDbCommand("SELECT MAX(ID) FROM [Orders]", conn))
                {
                    orderId = (int)cmdId.ExecuteScalar();
                }

                // --- Добавляем товар в OrderItems ---
                using (OleDbCommand cmdItem = new OleDbCommand(
                    "INSERT INTO [OrderItems] ([OrderID], [StickerID], [Quantity], [Price]) VALUES (?, ?, ?, ?)", conn))
                {
                    cmdItem.Parameters.Add("OrderID", OleDbType.Integer).Value = orderId;
                    cmdItem.Parameters.Add("StickerID", OleDbType.Integer).Value = stickerId;
                    cmdItem.Parameters.Add("Quantity", OleDbType.Integer).Value = quantity;
                    cmdItem.Parameters.Add("Price", OleDbType.Double).Value = price;

                    cmdItem.ExecuteNonQuery();
                }

                // --- Обновляем количество стикеров на складе ---
                using (OleDbCommand cmdStock = new OleDbCommand(
                    "UPDATE [Stickers] SET [Quantity] = [Quantity] - ? WHERE [ID] = ?", conn))
                {
                    cmdStock.Parameters.Add("Quantity", OleDbType.Integer).Value = quantity;
                    cmdStock.Parameters.Add("ID", OleDbType.Integer).Value = stickerId;

                    cmdStock.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Заказ создан.");

            txtQuantity.Clear();
            LoadStickers();
            LoadOrders();
        }
    }
}
