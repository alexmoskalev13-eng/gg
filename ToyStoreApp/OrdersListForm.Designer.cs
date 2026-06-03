namespace ToyStoreApp
{
    partial class OrdersListForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.flowOrders = new System.Windows.Forms.FlowLayoutPanel();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.btnAddOrder = new System.Windows.Forms.Button();
            this.btnEditOrder = new System.Windows.Forms.Button();
            this.btnDeleteOrder = new System.Windows.Forms.Button();

            this.bottomPanel.SuspendLayout();
            this.SuspendLayout();

            // flowOrders
            this.flowOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowOrders.AutoScroll = true;
            this.flowOrders.Padding = new System.Windows.Forms.Padding(10);
            this.flowOrders.BackColor = System.Drawing.Color.White;

            // bottomPanel
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Height = 60;
            this.bottomPanel.BackColor = System.Drawing.Color.FromArgb(245, 222, 179);

            // btnBack
            this.btnBack.Text = "◀ Назад к товарам";
            this.btnBack.Location = new System.Drawing.Point(15, 12);
            this.btnBack.Size = new System.Drawing.Size(130, 35);
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(222, 184, 135);
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            // btnAddOrder
            this.btnAddOrder.Text = "➕ Добавить заказ";
            this.btnAddOrder.Location = new System.Drawing.Point(160, 12);
            this.btnAddOrder.Size = new System.Drawing.Size(130, 35);
            this.btnAddOrder.BackColor = System.Drawing.Color.FromArgb(222, 184, 135);
            this.btnAddOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddOrder.Visible = false;
            this.btnAddOrder.Click += new System.EventHandler(this.BtnAddOrder_Click);

            // btnEditOrder
            this.btnEditOrder.Text = "✏️ Редактировать";
            this.btnEditOrder.Location = new System.Drawing.Point(300, 12);
            this.btnEditOrder.Size = new System.Drawing.Size(120, 35);
            this.btnEditOrder.BackColor = System.Drawing.Color.FromArgb(222, 184, 135);
            this.btnEditOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEditOrder.Visible = false;
            this.btnEditOrder.Click += new System.EventHandler(this.BtnEditOrder_Click);

            // btnDeleteOrder
            this.btnDeleteOrder.Text = "🗑️ Удалить";
            this.btnDeleteOrder.Location = new System.Drawing.Point(430, 12);
            this.btnDeleteOrder.Size = new System.Drawing.Size(100, 35);
            this.btnDeleteOrder.BackColor = System.Drawing.Color.LightCoral;
            this.btnDeleteOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteOrder.Visible = false;
            this.btnDeleteOrder.Click += new System.EventHandler(this.BtnDeleteOrder_Click);

            this.bottomPanel.Controls.Add(this.btnBack);
            this.bottomPanel.Controls.Add(this.btnAddOrder);
            this.bottomPanel.Controls.Add(this.btnEditOrder);
            this.bottomPanel.Controls.Add(this.btnDeleteOrder);

            // OrdersListForm
            this.ClientSize = new System.Drawing.Size(1300, 700);
            this.Text = "Заказы - Мир Игрушек";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.White;

            this.Controls.Add(this.flowOrders);
            this.Controls.Add(this.bottomPanel);

            this.bottomPanel.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.FlowLayoutPanel flowOrders;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnAddOrder;
        private System.Windows.Forms.Button btnEditOrder;
        private System.Windows.Forms.Button btnDeleteOrder;
        #endregion
    }
}