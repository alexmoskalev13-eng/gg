using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ToyStoreApp
{
    public partial class MainForm : Form
    {
        private dynamic currentUser;
        private bool isGuest;
        private int selectedProductId = -1;

        public MainForm(dynamic user, bool guest)
        {
            currentUser = user;
            isGuest = guest;
            InitializeComponent();
            LoadProducts();
            ApplyRolePermissions();
            lblUser.Text = (!isGuest && currentUser != null) ? "👤 " + currentUser.FullName : "👤 Гость";
        }

        private void LoadProducts()
        {
            flowProducts.Controls.Clear();

            string sql = @"
                SELECT p.*, c.CategoryName, s.SupplierName 
                FROM Products p
                JOIN Categories c ON p.CategoryID = c.CategoryID
                JOIN Suppliers s ON p.SupplierID = s.SupplierID
                WHERE 1=1";

            string search = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(search))
                sql += $" AND (p.ProductName LIKE '%{search}%' OR p.Article LIKE '%{search}%')";

            if (cbSupplier.SelectedIndex > 0 && cbSupplier.SelectedItem.ToString() != "Все поставщики")
                sql += $" AND s.SupplierName = '{cbSupplier.SelectedItem}'";

            switch (cbSort.SelectedIndex)
            {
                case 1: sql += " ORDER BY p.Price ASC"; break;
                case 2: sql += " ORDER BY p.Price DESC"; break;
                case 3: sql += " ORDER BY p.Quantity ASC"; break;
                case 4: sql += " ORDER BY p.Quantity DESC"; break;
                default: sql += " ORDER BY p.ProductName"; break;
            }

            foreach (var p in DbHelper.Query(sql))
                flowProducts.Controls.Add(CreateProductCard(p));
        }

        private string GetPhotoPath(dynamic product)
        {
            string appPath = Application.StartupPath;
            string imagesPath = Path.Combine(appPath, "Images");

            if (!string.IsNullOrEmpty(product.PhotoPath))
            {
                string fullPath = Path.Combine(appPath, product.PhotoPath);
                if (File.Exists(fullPath)) return fullPath;
            }

            string article = product.Article;
            foreach (string ext in new[] { ".jpg", ".JPG", ".jpeg", ".JPEG", ".png", ".PNG" })
            {
                string testPath = Path.Combine(imagesPath, article + ext);
                if (File.Exists(testPath)) return testPath;
            }

            string defaultPath = Path.Combine(imagesPath, "picture.png");
            return File.Exists(defaultPath) ? defaultPath : "";
        }

        private Panel CreateProductCard(dynamic p)
        {
            Panel card = new Panel
            {
                Width = 600,
                Height = 200,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.White,
                Tag = p.ProductID
            };

            PictureBox pbPhoto = new PictureBox
            {
                Location = new Point(10, 10),
                Size = new Size(120, 120),
                SizeMode = PictureBoxSizeMode.Zoom
            };
            string photoPath = GetPhotoPath(p);
            if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
                pbPhoto.ImageLocation = photoPath;
            else
                pbPhoto.BackColor = Color.LightGray;

            int leftX = 145, y = 10;
            card.Controls.Add(pbPhoto);
            card.Controls.Add(new Label
            {
                Text = $"{p.CategoryName} | {p.ProductName}",
                Location = new Point(leftX, y),
                Size = new Size(300, 25),
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            });
            y += 28;

            string desc = p.Description?.Length > 60 ? p.Description.Substring(0, 57) + "..." : p.Description;
            card.Controls.Add(new Label
            {
                Text = $"Описание товара: {desc}",
                Location = new Point(leftX, y),
                Size = new Size(340, 35),
                Font = new Font("Arial", 8),
                ForeColor = Color.Gray
            });
            y += 38;

            card.Controls.Add(new Label
            {
                Text = $"Производитель: {p.SupplierName}",
                Location = new Point(leftX, y),
                Size = new Size(200, 20),
                Font = new Font("Arial", 8)
            });
            y += 20;

            card.Controls.Add(new Label
            {
                Text = $"Поставщик: {p.SupplierName}",
                Location = new Point(leftX, y),
                Size = new Size(200, 20),
                Font = new Font("Arial", 8)
            });
            y += 20;

            decimal finalPrice = p.Price - (p.Price * p.Discount / 100);
            if (p.Discount > 0)
            {
                card.Controls.Add(new Label
                {
                    Text = $"{p.Price:C}",
                    Location = new Point(leftX, y),
                    Size = new Size(80, 20),
                    Font = new Font("Arial", 9, FontStyle.Strikeout),
                    ForeColor = Color.Red
                });
                card.Controls.Add(new Label
                {
                    Text = $"{finalPrice:C}",
                    Location = new Point(leftX + 85, y),
                    Size = new Size(80, 20),
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    ForeColor = Color.Black
                });
            }
            else
            {
                card.Controls.Add(new Label
                {
                    Text = $"Цена: {p.Price:C}",
                    Location = new Point(leftX, y),
                    Size = new Size(150, 20),
                    Font = new Font("Arial", 10, FontStyle.Bold),
                    ForeColor = Color.DarkGreen
                });
            }
            y += 20;

            card.Controls.Add(new Label
            {
                Text = $"Единица измерения: {p.Unit ?? "шт."}",
                Location = new Point(leftX, y),
                Size = new Size(180, 20),
                Font = new Font("Arial", 8)
            });
            y += 20;

            card.Controls.Add(new Label
            {
                Text = $"Количество на складе: {p.Quantity}",
                Location = new Point(leftX, y),
                Size = new Size(180, 20),
                Font = new Font("Arial", 8),
                ForeColor = p.Quantity == 0 ? Color.Red : Color.Green
            });

            Panel discountPanel = new Panel
            {
                Location = new Point(500, 10),
                Size = new Size(85, 85),
                BackColor = p.Discount > 17 ? Color.FromArgb(255, 222, 173) : Color.WhiteSmoke,
                BorderStyle = BorderStyle.FixedSingle
            };
            discountPanel.Controls.Add(new Label
            {
                Text = "Скидка",
                Location = new Point(15, 10),
                Size = new Size(55, 20),
                Font = new Font("Arial", 8, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            });
            discountPanel.Controls.Add(new Label
            {
                Text = $"{p.Discount}%",
                Location = new Point(15, 35),
                Size = new Size(55, 35),
                Font = new Font("Arial", 16, FontStyle.Bold),
                ForeColor = p.Discount > 0 ? Color.OrangeRed : Color.Gray,
                TextAlign = ContentAlignment.MiddleCenter
            });
            card.Controls.Add(discountPanel);

            card.Click += (s, e) =>
            {
                selectedProductId = p.ProductID;
                foreach (Control c in flowProducts.Controls)
                    if (c is Panel panel)
                        panel.BackColor = (int)panel.Tag == selectedProductId ? Color.LightGoldenrodYellow : Color.White;
            };

            if (!isGuest && currentUser?.RoleName == "Admin")
            {
                card.DoubleClick += (s, e) => EditProduct(p.ProductID);
                card.Cursor = Cursors.Hand;
            }

            return card;
        }

        private void LoadSuppliers()
        {
            cbSupplier.Items.Clear();
            cbSupplier.Items.Add("Все поставщики");
            foreach (var s in DbHelper.Query("SELECT SupplierName FROM Suppliers ORDER BY SupplierName"))
                cbSupplier.Items.Add(s.SupplierName);
            cbSupplier.SelectedIndex = 0;
        }

        private void ApplyRolePermissions()
        {
            bool isAdmin = !isGuest && currentUser?.RoleName == "Admin";
            bool isManager = !isGuest && currentUser?.RoleName == "Manager";

            btnAddProduct.Visible = isAdmin;
            btnEditProduct.Visible = isAdmin;
            btnDeleteProduct.Visible = isAdmin;
            btnShowOrders.Visible = isAdmin || isManager;
            filterPanel.Visible = isAdmin || isManager;

            if (isAdmin || isManager) LoadSuppliers();
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e) => LoadProducts();
        private void CbSupplier_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();
        private void CbSort_SelectedIndexChanged(object sender, EventArgs e) => LoadProducts();
        private void BtnLogout_Click(object sender, EventArgs e) => Application.Restart();
        private void BtnShowOrders_Click(object sender, EventArgs e) => new OrdersListForm(currentUser, isGuest).ShowDialog();

        private void BtnAddProduct_Click(object sender, EventArgs e)
        {
            using (var form = new ProductForm())
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    DbHelper.Execute(@"
                        INSERT INTO Products (Article, ProductName, CategoryID, Description, SupplierID, Price, Unit, Quantity, Discount, PhotoPath)
                        VALUES (@Article, @Name, @CategoryID, @Desc, @SupplierID, @Price, @Unit, @Qty, @Discount, @Photo)",
                        new { form.Article, Name = form.ProductName, form.CategoryID, Desc = form.Description, form.SupplierID, form.Price, form.Unit, Qty = form.Quantity, form.Discount, Photo = form.PhotoPath });
                    LoadProducts();
                    MessageBox.Show("Товар успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnEditProduct_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Сначала выберите товар (кликните на карточку)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            EditProduct(selectedProductId);
        }

        private void EditProduct(int productId)
        {
            var product = DbHelper.QueryFirst("SELECT * FROM Products WHERE ProductID = @ID", new { ID = productId });
            using (var form = new ProductForm(product))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    if (!string.IsNullOrEmpty(product.PhotoPath) && product.PhotoPath != form.PhotoPath && File.Exists(product.PhotoPath))
                        File.Delete(product.PhotoPath);

                    DbHelper.Execute(@"
                        UPDATE Products SET 
                            Article = @Article, ProductName = @Name, CategoryID = @CategoryID, Description = @Desc,
                            SupplierID = @SupplierID, Price = @Price, Unit = @Unit, Quantity = @Qty, Discount = @Discount, PhotoPath = @Photo
                        WHERE ProductID = @ID",
                        new
                        {
                            ID = productId,
                            form.Article,
                            Name = form.ProductName,
                            form.CategoryID,
                            Desc = form.Description,
                            form.SupplierID,
                            form.Price,
                            form.Unit,
                            Qty = form.Quantity,
                            form.Discount,
                            Photo = form.PhotoPath
                        });
                    LoadProducts();
                    MessageBox.Show("Товар успешно обновлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (selectedProductId == -1)
            {
                MessageBox.Show("Сначала выберите товар (кликните на карточку)", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var product = DbHelper.QueryFirst("SELECT * FROM Products WHERE ProductID = @ID", new { ID = selectedProductId });
            var check = DbHelper.QueryFirst("SELECT COUNT(*) as Cnt FROM OrderItems WHERE ProductID = @ID", new { ID = selectedProductId });

            if (check.Cnt > 0)
            {
                MessageBox.Show("Нельзя удалить товар, который присутствует в заказах!", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить товар \"{product.ProductName}\"?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (!string.IsNullOrEmpty(product.PhotoPath) && File.Exists(product.PhotoPath))
                    File.Delete(product.PhotoPath);
                DbHelper.Execute("DELETE FROM Products WHERE ProductID = @ID", new { ID = selectedProductId });
                selectedProductId = -1;
                LoadProducts();
                MessageBox.Show("Товар удален!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}