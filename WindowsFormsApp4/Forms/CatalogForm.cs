using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ShoeStore.Data;
using ShoeStore.Models;

namespace ShoeStore.Forms
{
    public partial class CatalogForm : Form
    {
        public CatalogForm()
        {
            InitializeComponent();
            SetupUserInterface();
            LoadProducts();
        }

        private void SetupUserInterface()
        {
            if (CurrentUser.IsGuest)
            {
                lblUserInfo.Text = "Режим: Гость  |  Просмотр без авторизации";
                panelControls.Visible = false;
            }
            else
            {
                lblUserInfo.Text = $"{CurrentUser.FIO}  |  Роль: {CurrentUser.Role}";
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchProducts(txtSearch.Text);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void btnSortAsc_Click(object sender, EventArgs e)
        {
            LoadProducts(sortByPrice: true, ascending: true);
        }

        private void btnSortDesc_Click(object sender, EventArgs e)
        {
            LoadProducts(sortByPrice: true, ascending: false);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadProducts();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            CurrentUser.Logout();
            var loginForm = new LoginForm();
            this.Hide();
            loginForm.ShowDialog();
            this.Close();
        }

        private void SearchProducts(string searchText)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                LoadProducts();
                return;
            }

            searchText = searchText.ToLower();
            flowCards.Controls.Clear();

            for (int i = 0; i < ItemCatalog.ItemNames.Length; i++)
            {
                bool match =
                    ItemCatalog.ItemNames[i].ToLower().Contains(searchText) ||
                    ItemCatalog.Descriptions[i].ToLower().Contains(searchText) ||
                    ItemCatalog.Categories[i].ToLower().Contains(searchText) ||
                    ItemCatalog.Manufacturers[i].ToLower().Contains(searchText);

                if (match)
                    CreateProductCard(i);
            }

            if (flowCards.Controls.Count == 0)
            {
                var noResults = new Label
                {
                    Text = "Товары не найдены",
                    Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(180, 180, 180),
                    AutoSize = true,
                    Margin = new Padding(30)
                };
                flowCards.Controls.Add(noResults);
            }
        }

        private void LoadProducts(bool sortByPrice = false, bool ascending = true)
        {
            flowCards.Controls.Clear();

            int[] indices = Enumerable.Range(0, ItemCatalog.ItemNames.Length).ToArray();

            if (sortByPrice)
            {
                indices = ascending
                    ? indices.OrderBy(i => ItemCatalog.Prices[i]).ToArray()
                    : indices.OrderByDescending(i => ItemCatalog.Prices[i]).ToArray();
            }

            foreach (int i in indices)
                CreateProductCard(i);
        }

        private void CreateProductCard(int i)
        {
            int cardWidth = Math.Max(700, flowCards.Width - 30);

            // ── Цвет фона карточки ────────────────────────────────────────
            Color cardBg    = Color.White;
            Color accentClr = Color.FromArgb(22, 33, 62);

            if (ItemCatalog.Discounts[i] > 15)
            {
                cardBg    = Color.FromArgb(232, 250, 238);
                accentClr = Color.FromArgb(46, 139, 87);
            }
            else if (ItemCatalog.Quantities[i] == 0)
            {
                cardBg    = Color.FromArgb(240, 244, 255);
                accentClr = Color.FromArgb(100, 130, 210);
            }

            Panel card = new Panel
            {
                Size = new Size(cardWidth, 195),
                Margin = new Padding(5, 6, 5, 0),
                BackColor = cardBg,
                Tag = i
            };

            // Левая цветная полоса
            Panel accent = new Panel
            {
                Location = new Point(0, 0),
                Size = new Size(6, 195),
                BackColor = accentClr
            };

            // Картинка
            PictureBox pic = new PictureBox
            {
                Location = new Point(18, 17),
                Size = new Size(150, 150),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 248, 250)
            };
            try { pic.Image = Image.FromFile(ItemCatalog.Photos[i]); }
            catch { /* изображение не найдено — оставляем пустым */ }

            // Название
            Label lblName = new Label
            {
                Text = ItemCatalog.ItemNames[i],
                Location = new Point(188, 14),
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(22, 33, 62),
                AutoSize = true
            };

            // Категория
            Label lblCat = new Label
            {
                Text = ItemCatalog.Categories[i],
                Location = new Point(188, 40),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.Gray,
                AutoSize = true
            };

            // Артикул
            Label lblArt = new Label
            {
                Text = "Арт. " + ItemCatalog.Articles[i],
                Location = new Point(188, 60),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.LightSlateGray,
                AutoSize = true
            };

            // Описание
            Label lblDesc = new Label
            {
                Text = ItemCatalog.Descriptions[i],
                Location = new Point(188, 82),
                Size = new Size(cardWidth - 310, 38),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Color.DimGray
            };

            // Производитель / поставщик
            Label lblMfr = new Label
            {
                Text = $"Производитель: {ItemCatalog.Manufacturers[i]}   |   Поставщик: {ItemCatalog.Suppliers[i]}",
                Location = new Point(188, 128),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(90, 90, 100),
                AutoSize = true
            };

            // Цена
            Label lblPrice = new Label
            {
                Text = $"{ItemCatalog.Prices[i]:N0} руб.",
                Location = new Point(188, 152),
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 130, 76),
                AutoSize = true
            };

            // Остаток на складе
            bool inStock = ItemCatalog.Quantities[i] > 0;
            Label lblStock = new Label
            {
                Text = inStock
                    ? $"В наличии: {ItemCatalog.Quantities[i]} шт."
                    : "Нет в наличии",
                Location = new Point(340, 160),
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = inStock ? Color.DarkGreen : Color.Crimson,
                AutoSize = true
            };

            // Бейдж скидки
            if (ItemCatalog.Discounts[i] > 0)
            {
                Label badge = new Label
                {
                    Text = $"-{ItemCatalog.Discounts[i]}%",
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.White,
                    BackColor = ItemCatalog.Discounts[i] > 15
                        ? Color.FromArgb(46, 139, 87)
                        : Color.OrangeRed,
                    Location = new Point(cardWidth - 78, 12),
                    Size = new Size(65, 28),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                card.Controls.Add(badge);
            }

            // Разделитель снизу
            Panel sep = new Panel
            {
                Location = new Point(0, 194),
                Size = new Size(cardWidth, 1),
                BackColor = Color.FromArgb(218, 220, 230)
            };

            card.Controls.Add(accent);
            card.Controls.Add(pic);
            card.Controls.Add(lblName);
            card.Controls.Add(lblCat);
            card.Controls.Add(lblArt);
            card.Controls.Add(lblDesc);
            card.Controls.Add(lblMfr);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblStock);
            card.Controls.Add(sep);

            flowCards.Controls.Add(card);
        }
    }
}
