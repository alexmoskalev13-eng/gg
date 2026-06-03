using System;
using System.Windows.Forms;

namespace ToyStoreApp
{
    public partial class OrderForm : Form
    {
        public int StatusID { get; private set; }
        public DateTime OrderDate { get; private set; }
        public DateTime DeliveryDate { get; private set; }
        public int PointID { get; private set; }

        public OrderForm()
        {
            InitializeComponent();
            LoadComboBoxes();
            LoadPickupPoints();
            dtpOrderDate.Value = DateTime.Now;
            dtpDeliveryDate.Value = DateTime.Now.AddDays(7);
            Text = "➕ Добавление заказа";

            // Скрываем поле артикула (генерируется автоматически)
            lblOrderNumber.Visible = false;
            txtOrderNumber.Visible = false;
        }

        public OrderForm(int id) : this()
        {
            var order = DbHelper.QueryFirst(@"
                SELECT o.OrderID, o.OrderNumber, o.StatusID, o.OrderDate, o.DeliveryDate, o.PointID
                FROM Orders o
                WHERE o.OrderID = @ID", new { ID = id });

            if (order == null)
            {
                MessageBox.Show($"Заказ с ID={id} не найден!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            txtOrderNumber.Text = order.OrderNumber.ToString();
            dtpOrderDate.Value = order.OrderDate;
            dtpDeliveryDate.Value = order.DeliveryDate ?? DateTime.Now.AddDays(7);
            cmbStatus.SelectedValue = order.StatusID;
            cmbPickupPoint.SelectedValue = order.PointID;

            Text = "✏️ Редактирование заказа";
        }

        private void LoadComboBoxes()
        {
            var statuses = DbHelper.Query("SELECT StatusID, StatusName FROM OrderStatuses");
            cmbStatus.DataSource = statuses;
            cmbStatus.DisplayMember = "StatusName";
            cmbStatus.ValueMember = "StatusID";
        }

        private void LoadPickupPoints()
        {
            var points = DbHelper.Query("SELECT PointID, Address FROM PickupPoints ORDER BY Address");
            cmbPickupPoint.DataSource = points;
            cmbPickupPoint.DisplayMember = "Address";
            cmbPickupPoint.ValueMember = "PointID";
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            StatusID = (int)cmbStatus.SelectedValue;
            OrderDate = dtpOrderDate.Value;
            DeliveryDate = dtpDeliveryDate.Value;
            PointID = (int)cmbPickupPoint.SelectedValue;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}