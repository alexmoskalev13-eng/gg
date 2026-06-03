namespace ToyStoreApp
{
    partial class OrderForm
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
            // Метки
            this.lblOrderNumber = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblPickupPoint = new System.Windows.Forms.Label();
            this.lblOrderDate = new System.Windows.Forms.Label();
            this.lblDeliveryDate = new System.Windows.Forms.Label();

            // Поля ввода
            this.txtOrderNumber = new System.Windows.Forms.TextBox();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.cmbPickupPoint = new System.Windows.Forms.ComboBox();
            this.dtpOrderDate = new System.Windows.Forms.DateTimePicker();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();

            // Кнопки
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ========== Артикул заказа ==========
            this.lblOrderNumber.Text = "Артикул заказа:";
            this.lblOrderNumber.Location = new System.Drawing.Point(20, 20);
            this.lblOrderNumber.Size = new System.Drawing.Size(130, 25);
            this.lblOrderNumber.Font = new System.Drawing.Font("Arial", 9);

            this.txtOrderNumber.Location = new System.Drawing.Point(160, 18);
            this.txtOrderNumber.Size = new System.Drawing.Size(200, 23);
            this.txtOrderNumber.Font = new System.Drawing.Font("Arial", 9);
            this.txtOrderNumber.ReadOnly = true;

            // ========== Статус заказа ==========
            this.lblStatus.Text = "Статус заказа:";
            this.lblStatus.Location = new System.Drawing.Point(20, 55);
            this.lblStatus.Size = new System.Drawing.Size(130, 25);
            this.lblStatus.Font = new System.Drawing.Font("Arial", 9);

            this.cmbStatus.Location = new System.Drawing.Point(160, 53);
            this.cmbStatus.Size = new System.Drawing.Size(200, 23);
            this.cmbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStatus.Font = new System.Drawing.Font("Arial", 9);

            // ========== Адрес пункта выдачи ==========
            this.lblPickupPoint.Text = "Адрес пункта выдачи:";
            this.lblPickupPoint.Location = new System.Drawing.Point(20, 90);
            this.lblPickupPoint.Size = new System.Drawing.Size(140, 25);
            this.lblPickupPoint.Font = new System.Drawing.Font("Arial", 9);

            this.cmbPickupPoint.Location = new System.Drawing.Point(170, 88);
            this.cmbPickupPoint.Size = new System.Drawing.Size(350, 23);
            this.cmbPickupPoint.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPickupPoint.Font = new System.Drawing.Font("Arial", 9);

            // ========== Дата заказа ==========
            this.lblOrderDate.Text = "Дата заказа:";
            this.lblOrderDate.Location = new System.Drawing.Point(20, 125);
            this.lblOrderDate.Size = new System.Drawing.Size(130, 25);
            this.lblOrderDate.Font = new System.Drawing.Font("Arial", 9);

            this.dtpOrderDate.Location = new System.Drawing.Point(160, 123);
            this.dtpOrderDate.Size = new System.Drawing.Size(150, 23);
            this.dtpOrderDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOrderDate.Font = new System.Drawing.Font("Arial", 9);

            // ========== Дата доставки ==========
            this.lblDeliveryDate.Text = "Дата доставки:";
            this.lblDeliveryDate.Location = new System.Drawing.Point(20, 160);
            this.lblDeliveryDate.Size = new System.Drawing.Size(130, 25);
            this.lblDeliveryDate.Font = new System.Drawing.Font("Arial", 9);

            this.dtpDeliveryDate.Location = new System.Drawing.Point(160, 158);
            this.dtpDeliveryDate.Size = new System.Drawing.Size(150, 23);
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeliveryDate.Font = new System.Drawing.Font("Arial", 9);

            // ========== Кнопка Сохранить ==========
            this.btnSave.Text = "💾 Сохранить";
            this.btnSave.Location = new System.Drawing.Point(140, 210);
            this.btnSave.Size = new System.Drawing.Size(110, 40);
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(222, 184, 135);
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Arial", 10);
            this.btnSave.Click += new System.EventHandler(this.BtnSave_Click);

            // ========== Кнопка Отмена ==========
            this.btnCancel.Text = "❌ Отмена";
            this.btnCancel.Location = new System.Drawing.Point(270, 210);
            this.btnCancel.Size = new System.Drawing.Size(110, 40);
            this.btnCancel.BackColor = System.Drawing.Color.LightGray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Arial", 10);
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // ========== OrderForm ==========
            this.ClientSize = new System.Drawing.Size(560, 290);
            this.Text = "Заказ";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            this.Controls.Add(this.lblOrderNumber);
            this.Controls.Add(this.txtOrderNumber);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblPickupPoint);
            this.Controls.Add(this.cmbPickupPoint);
            this.Controls.Add(this.lblOrderDate);
            this.Controls.Add(this.dtpOrderDate);
            this.Controls.Add(this.lblDeliveryDate);
            this.Controls.Add(this.dtpDeliveryDate);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblOrderNumber;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblPickupPoint;
        private System.Windows.Forms.Label lblOrderDate;
        private System.Windows.Forms.Label lblDeliveryDate;

        private System.Windows.Forms.TextBox txtOrderNumber;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbPickupPoint;
        private System.Windows.Forms.DateTimePicker dtpOrderDate;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;

        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
        #endregion
    }
}