using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ToyStoreApp
{
    public partial class ProductForm : Form
    {
        public string Article { get; private set; }
        public string ProductName { get; private set; }
        public int CategoryID { get; private set; }
        public string Description { get; private set; }
        public int SupplierID { get; private set; }
        public decimal Price { get; private set; }
        public string Unit { get; private set; }
        public int Quantity { get; private set; }
        public int Discount { get; private set; }
        public string PhotoPath { get; private set; }

        public ProductForm()
        {
            InitializeComponent();
            LoadComboBoxes();
            Text = "➕ Добавление товара";
        }

        public ProductForm(dynamic product) : this()
        {
            txtArticle.Text = product.Article;
            txtName.Text = product.ProductName;
            txtDescription.Text = product.Description;
            txtUnit.Text = product.Unit;
            numPrice.Value = product.Price;
            numQuantity.Value = product.Quantity;
            numDiscount.Value = product.Discount;
            cmbCategory.SelectedValue = product.CategoryID;
            cmbSupplier.SelectedValue = product.SupplierID;
            if (!string.IsNullOrEmpty(product.PhotoPath) && File.Exists(product.PhotoPath))
                pbPhoto.ImageLocation = product.PhotoPath;
            Text = "✏️ Редактирование товара";
        }

        private void LoadComboBoxes()
        {
            cmbCategory.DataSource = DbHelper.Query("SELECT CategoryID, CategoryName FROM Categories ORDER BY CategoryName");
            cmbCategory.DisplayMember = "CategoryName";
            cmbCategory.ValueMember = "CategoryID";

            cmbSupplier.DataSource = DbHelper.Query("SELECT SupplierID, SupplierName FROM Suppliers ORDER BY SupplierName");
            cmbSupplier.DisplayMember = "SupplierName";
            cmbSupplier.ValueMember = "SupplierID";
        }

        private void BtnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp";
                ofd.Title = "Выберите фото товара";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string imagesDir = Path.Combine(Application.StartupPath, "Images");
                        if (!Directory.Exists(imagesDir))
                            Directory.CreateDirectory(imagesDir);

                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ofd.FileName);
                        string destPath = Path.Combine(imagesDir, fileName);

                        // Просто копируем без изменения размера
                        File.Copy(ofd.FileName, destPath, true);

                        PhotoPath = destPath;
                        pbPhoto.ImageLocation = destPath;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtArticle.Text))
            {
                MessageBox.Show("Введите артикул!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(txtName.Text))
            {
                MessageBox.Show("Введите наименование товара!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numPrice.Value < 0)
            {
                MessageBox.Show("Цена не может быть отрицательной!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (numQuantity.Value < 0)
            {
                MessageBox.Show("Количество не может быть отрицательным!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Article = txtArticle.Text;
            ProductName = txtName.Text;
            CategoryID = (int)cmbCategory.SelectedValue;
            Description = txtDescription.Text;
            SupplierID = (int)cmbSupplier.SelectedValue;
            Price = numPrice.Value;
            Unit = txtUnit.Text;
            Quantity = (int)numQuantity.Value;
            Discount = (int)numDiscount.Value;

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