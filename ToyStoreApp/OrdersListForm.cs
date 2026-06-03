using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ToyStoreApp
{
    public partial class OrdersListForm : Form
    {
        private dynamic currentUser;
        private bool isGuest;
        private int selectedOrderId = -1;

        public OrdersListForm(dynamic user, bool guest)
        {
            currentUser = user;
            isGuest = guest;
            InitializeComponent();
            LoadOrders();
            ApplyPermissions();
        }

        private void LoadOrders()
        {
            flowOrders.Controls.Clear();

            var orders = DbHelper.Query(@"
                SELECT o.OrderID, o.OrderNumber, o.OrderArticle, os.StatusName, o.OrderDate, o.DeliveryDate, p.Address as PickupAddress
                FROM Orders o
                JOIN OrderStatuses os ON o.StatusID = os.StatusID
                JOIN PickupPoints p ON o.PointID = p.PointID
                ORDER BY o.OrderDate DESC");

            foreach (var o in orders)
                flowOrders.Controls.Add(CreateOrderCard(o));
        }

        private Panel CreateOrderCard(dynamic o)
        {
            Panel card = new Panel
            {
                Width = 550,
                Height = 130,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.White,
                Tag = o.OrderID
            };

            card.Click += (s, e) => {
                selectedOrderId = o.OrderID;
                foreach (Control c in flowOrders.Controls)
                    if (c is Panel p)
                        p.BackColor = (int)p.Tag == selectedOrderId ? Color.LightGoldenrodYellow : Color.White;
            };

            int leftX = 15;
            int y = 10;

            // Артикул заказа (OrderNumber - цифры из Excel)
            card.Controls.Add(new Label
            {
                Text = $"📄 Артикул: {o.OrderNumber}",
                Location = new Point(leftX, y),
                Size = new Size(250, 25),
                Font = new Font("Arial", 10, FontStyle.Bold)
            });
            y += 30;

            // Статус
            card.Controls.Add(new Label
            {
                Text = $"Статус: {o.StatusName}",
                Location = new Point(leftX, y),
                Size = new Size(200, 25),
                Font = new Font("Arial", 9),
                ForeColor = o.StatusName == "New" ? Color.Orange : Color.Green
            });
            y += 30;

            // Дата заказа
            card.Controls.Add(new Label
            {
                Text = $"📅 Дата заказа: {((DateTime)o.OrderDate):dd.MM.yyyy}",
                Location = new Point(leftX, y),
                Size = new Size(200, 25),
                Font = new Font("Arial", 9)
            });
            y += 30;

            // Адрес пункта выдачи
            string address = !string.IsNullOrEmpty(o.PickupAddress) ? o.PickupAddress : "Адрес не указан";
            card.Controls.Add(new Label
            {
                Text = $"📍 Адрес: {address}",
                Location = new Point(leftX, y),
                Size = new Size(380, 25),
                Font = new Font("Arial", 8),
                ForeColor = Color.Gray
            });

            // Панель даты доставки (справа)
            Panel deliveryPanel = new Panel
            {
                Location = new Point(400, 15),
                Size = new Size(130, 95),
                BackColor = Color.FromArgb(255, 222, 173),
                BorderStyle = BorderStyle.FixedSingle
            };

            deliveryPanel.Controls.Add(new Label
            {
                Text = "Дата доставки",
                Location = new Point(15, 8),
                Size = new Size(100, 20),
                Font = new Font("Arial", 8, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            deliveryPanel.Controls.Add(new Label
            {
                Text = o.DeliveryDate != null ? ((DateTime)o.DeliveryDate).ToString("dd.MM.yyyy") : "—",
                Location = new Point(15, 35),
                Size = new Size(100, 45),
                Font = new Font("Arial", 12, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });

            card.Controls.Add(deliveryPanel);

            if (!isGuest && currentUser?.RoleName == "Admin")
            {
                card.DoubleClick += (s, e) => EditOrder(o.OrderID);
                card.Cursor = Cursors.Hand;
            }

            return card;
        }

        private void ApplyPermissions()
        {
            bool isAdmin = !isGuest && currentUser?.RoleName == "Admin";
            btnAddOrder.Visible = isAdmin;
            btnEditOrder.Visible = isAdmin;
            btnDeleteOrder.Visible = isAdmin;
        }

        private void BtnBack_Click(object sender, EventArgs e) => Close();

        private void BtnAddOrder_Click(object sender, EventArgs e)
        {
            using (var form = new OrderForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Получаем следующий номер заказа
                    var maxNum = DbHelper.QueryFirst("SELECT ISNULL(MAX(OrderNumber), 0) + 1 AS NextNum FROM Orders");
                    int nextOrderNumber = maxNum.NextNum;

                    DbHelper.Execute(@"
                        INSERT INTO Orders (OrderNumber, OrderArticle, StatusID, OrderDate, DeliveryDate, PointID, UserID, PickupCode)
                        VALUES (@OrderNumber, @OrderArticle, @StatusID, @OrderDate, @DeliveryDate, @PointID, @UserID, @PickupCode)",
                        new
                        {
                            OrderNumber = nextOrderNumber,
                            OrderArticle = "",
                            StatusID = form.StatusID,
                            OrderDate = form.OrderDate,
                            DeliveryDate = form.DeliveryDate,
                            PointID = 1,
                            UserID = 1,
                            PickupCode = ""
                        });
                    LoadOrders();
                    MessageBox.Show("Заказ успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEditOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Выберите заказ (кликните на карточку)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EditOrder(selectedOrderId);
        }

        private void EditOrder(int orderId)
        {
            using (var form = new OrderForm(orderId))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    DbHelper.Execute(@"
                UPDATE Orders SET 
                    StatusID = @StatusID,
                    OrderDate = @OrderDate,
                    DeliveryDate = @DeliveryDate,
                    PointID = @PointID
                WHERE OrderID = @ID",
                        new
                        {
                            ID = orderId,
                            form.StatusID,
                            form.OrderDate,
                            form.DeliveryDate,
                            form.PointID
                        });
                    LoadOrders();
                    MessageBox.Show("Заказ успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnDeleteOrder_Click(object sender, EventArgs e)
        {
            if (selectedOrderId == -1)
            {
                MessageBox.Show("Выберите заказ (кликните на карточку)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Удалить выбранный заказ?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                DbHelper.Execute("DELETE FROM Orders WHERE OrderID = @ID", new { ID = selectedOrderId });
                selectedOrderId = -1;
                LoadOrders();
                MessageBox.Show("Заказ удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}