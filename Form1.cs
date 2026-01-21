using System;
using System.Drawing;
using System.Windows.Forms;

namespace FishingShopFinal
{
    public class Form1 : Form
    {
        private DataGridView dgv;
        private PictureBox pic;
        private Label lblRole;

        public Form1()
        {
            BuildForm();
            LoadProducts();
        }

        private void BuildForm()
        {
            // Настройка формы
            this.Text = "ООО УЛОВ - Магазин товаров для рыбалки";
            this.Size = new Size(1000, 600);
            this.BackColor = Color.White;
            this.Font = new Font("Comic Sans MS", 9);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Заголовок
            Label lblTitle = new Label();
            lblTitle.Text = "ООО УЛОВ";
            lblTitle.Font = new Font("Comic Sans MS", 28, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(73, 140, 81);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(400, 20);
            this.Controls.Add(lblTitle);

            // Роль пользователя
            lblRole = new Label();
            lblRole.Text = "Каталог товаров (Гость)";
            lblRole.Font = new Font("Comic Sans MS", 14);
            lblRole.AutoSize = true;
            lblRole.Location = new Point(380, 70);
            this.Controls.Add(lblRole);

            // Таблица товаров
            CreateProductsTable();

            // Панель с фото
            CreateImagePanel();

            // Кнопки ролей
            CreateRoleButtons();

            // Статус
            Label lblStatus = new Label();
            lblStatus.Text = "✅ Программа готова к работе";
            lblStatus.Font = new Font("Comic Sans MS", 10);
            lblStatus.ForeColor = Color.Green;
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(20, 550);
            this.Controls.Add(lblStatus);
        }

        private void CreateProductsTable()
        {
            dgv = new DataGridView();
            dgv.Location = new Point(20, 120);
            dgv.Size = new Size(800, 400);
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.FixedSingle;
            dgv.Font = new Font("Comic Sans MS", 9);
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;

            // Колонки
            dgv.Columns.Add("Article", "Артикул");
            dgv.Columns.Add("Name", "Наименование");
            dgv.Columns.Add("Category", "Категория");
            dgv.Columns.Add("Price", "Цена, ₽");
            dgv.Columns.Add("Discount", "Скидка %");
            dgv.Columns.Add("Stock", "На складе");
            dgv.Columns.Add("Supplier", "Поставщик");

            // Ширина колонок
            dgv.Columns["Article"].Width = 90;
            dgv.Columns["Name"].Width = 250;
            dgv.Columns["Category"].Width = 120;
            dgv.Columns["Price"].Width = 120;
            dgv.Columns["Discount"].Width = 80;
            dgv.Columns["Stock"].Width = 90;
            dgv.Columns["Supplier"].Width = 120;

            this.Controls.Add(dgv);
        }

        private void CreateImagePanel()
        {
            // Панель для фото
            Panel imagePanel = new Panel();
            imagePanel.Location = new Point(840, 120);
            imagePanel.Size = new Size(120, 150);
            this.Controls.Add(imagePanel);

            // Изображение
            pic = new PictureBox();
            pic.Location = new Point(10, 10);
            pic.Size = new Size(100, 100);
            pic.BorderStyle = BorderStyle.FixedSingle;
            pic.BackColor = Color.LightGray;

            // Заглушка
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("Фото", new Font("Comic Sans MS", 12),
                            Brushes.Black, 30, 40);
            }
            pic.Image = bmp;

            imagePanel.Controls.Add(pic);

            // Текст
            Label lblPhotoInfo = new Label();
            lblPhotoInfo.Text = "Выберите товар";
            lblPhotoInfo.Font = new Font("Comic Sans MS", 9);
            lblPhotoInfo.Location = new Point(10, 115);
            lblPhotoInfo.Size = new Size(100, 30);
            lblPhotoInfo.TextAlign = ContentAlignment.MiddleCenter;
            imagePanel.Controls.Add(lblPhotoInfo);
        }

        private void CreateRoleButtons()
        {
            Panel panel = new Panel();
            panel.Location = new Point(300, 530);
            panel.Size = new Size(400, 40);

            string[] roles = { "Гость", "Клиент", "Менеджер", "Администратор" };
            Color roleColor = Color.FromArgb(118, 227, 131);

            for (int i = 0; i < roles.Length; i++)
            {
                Button btn = new Button();
                btn.Text = $"[{roles[i]}]";
                btn.Size = new Size(90, 30);
                btn.Location = new Point(i * 100, 5);
                btn.BackColor = roleColor;
                btn.ForeColor = Color.Black;
                btn.Font = new Font("Comic Sans MS", 9, FontStyle.Bold);
                btn.Click += (sender, e) =>
                {
                    lblRole.Text = $"Каталог товаров ({btn.Text.Trim('[', ']')})";
                    MessageBox.Show($"Режим изменён на: {btn.Text.Trim('[', ']')}", "Смена роли");
                };
                panel.Controls.Add(btn);
            }

            this.Controls.Add(panel);
        }

        private void LoadProducts()
        {
            // Очищаем таблицу
            dgv.Rows.Clear();

            // Данные товаров (прямо в таблицу, без класса Product)
            object[][] products = new object[][]
            {
                new object[] { "M37WHA", "Катушка Stinger Arctic Char Trigger", "Катушки", "1 750 → 1 698", 3, 20, "Stinger" },
                new object[] { "PILLFW", "Блесна Stinger 305-080", "Приманки", "300 → 255", 15, 8, "Stinger" },
                new object[] { "JE6VN0", "Рукавицы SevereLand Snow Visor", "Снаряжение", "600 → 576", 4, 0, "SevereLand" },
                new object[] { "Q50897", "Ящик зимний Aquatech", "Снаряжение", "1 350 → 1 229", 9, 19, "Aquatech" },
                new object[] { "MVIR2L", "Леска Ultron Elite Platinum", "Леска", "100 → 80", 20, 13, "Ultron" },
                new object[] { "PCIS4E", "Блесна Kuusamo Professor 4", "Приманки", "440 → 374", 15, 30, "Kuusamo" },
                new object[] { "M3UEHS", "Катушка Stinger Arctic Char Pro", "Катушки", "810 → 794", 2, 27, "Stinger" },
                new object[] { "6Z2TGT", "Балансир Kuusamo Tasapaino X-PRO", "Приманки", "500 → 490", 2, 7, "Kuusamo" },
                new object[] { "BJJ2XD", "Черпак Kuusamo 90мм", "Снаряжение", "410 → 406", 1, 28, "Kuusamo" },
                new object[] { "8JICK8", "Леска Gamma Ice Fluorocarbon", "Леска", "280 → 252", 10, 4, "Gamma" }
            };

            // Заполняем таблицу
            foreach (object[] product in products)
            {
                int rowIndex = dgv.Rows.Add(product);
                DataGridViewRow row = dgv.Rows[rowIndex];

                int discount = Convert.ToInt32(product[4]);
                int stock = Convert.ToInt32(product[5]);

                // ПОДСВЕТКА 1: скидка > 15% - ЗЕЛЁНЫЙ фон
                if (discount > 15)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(46, 139, 87); // #2E8B57
                    row.DefaultCellStyle.ForeColor = Color.White;
                }
                // ПОДСВЕТКА 2: нет на складе - ГОЛУБОЙ фон
                else if (stock == 0)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(173, 216, 230); // #ADD8E6
                }

                // Цена красная и перечёркнутая для товаров со скидкой
                if (discount > 0)
                {
                    row.Cells["Price"].Style.ForeColor = Color.Red;
                    row.Cells["Price"].Style.Font = new Font("Comic Sans MS", 9, FontStyle.Strikeout);
                }
            }
        }

        public void SetUserRole(string role)
        {
            lblRole.Text = $"Каталог товаров ({role})";
        }
    }
}