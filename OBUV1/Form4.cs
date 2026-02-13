using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace obuv
{
    public partial class Form4 : Form
    {
        // Строка подключения к базе данных
        private readonly string _connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ObUv1;Integrated Security=True;";

        public Form4()
        {
            InitializeComponent();
            Load += new EventHandler(Form4_Load);
        }

        // Инициализация формы
        private void Form4_Load(object sender, EventArgs e)
        {
            LoadProducts();
        }

        // Загрузка товаров в форму
        private void LoadProducts()
        {
            flowLayoutPanel1.Controls.Clear(); // Очищаем панель перед добавлением новых товаров

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // SQL-запрос для получения всех товаров
                string query = "SELECT * FROM Товар";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    SqlDataReader reader = cmd.ExecuteReader();

                    int counter = 0; // счётчик для отслеживания первых десяти товаров

                    while (reader.Read()) // Читаем каждый продукт по очереди
                    {
                        // Индексация по порядку:
                        // 0 - id_Товара, 1 - Артикул, 2 - Наименование_товара, 3 - Единица_измерения, 4 - Цена, 5 - Поставщик, 6 - Производитель, 7 - Категория_товара, 8 - Действующая_скидка, 9 - Количество_на_складе, 10 - Описание_товара, 11 - Фото
                        string fotoPath = reader.GetString(11); // Путь к изображению
                        bool showImage = counter < 10; // Показывать изображение только для первых 10 товаров

                        CreateProductCard(fotoPath, reader.GetString(2), reader.GetDecimal(4), reader.GetString(10), showImage);

                        counter++; // увеличиваем счётчик
                    }
                }
            }
        }

        // Создание карточки товара
        private void CreateProductCard(string fotoPath, string title, decimal price, string description, bool showImage)
        {
            Panel panel = new Panel
            {
                Width = 155,
                Height = 250, // увеличили высоту панели, чтобы описать описание
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10),
                BackColor = Color.White
            };

            // 1. Фото товара (верхний левый угол)
            if (showImage)
            {
                PictureBox pictureBox = new PictureBox
                {
                    ImageLocation = fotoPath, // путь к изображению
                    SizeMode = PictureBoxSizeMode.Zoom, // подгоняем изображение под размер
                    Width = 130, // ширина картинки
                    Height = 130, // высота картинки
                    Location = new Point(10, 10) // положение картинки сверху слева
                };
                panel.Controls.Add(pictureBox); // добавляем картинку на панель
            }

            // 2. Название товара (под фото)
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font(FontFamily.GenericSansSerif, 10F, FontStyle.Bold), // уменьшаем шрифт
                AutoSize = true,
                Location = new Point(10, 150) // размещение ниже изображения
            };
            panel.Controls.Add(lblTitle);

            // 3. Цена товара (под названием)
            Label lblPrice = new Label
            {
                Text = $"Цена: {price:C}",
                ForeColor = Color.DarkGreen,
                Font = new Font(FontFamily.GenericSansSerif, 8F, FontStyle.Regular), // уменьшаем шрифт
                AutoSize = true,
                Location = new Point(10, 170) // размещение ниже названия
            };
            panel.Controls.Add(lblPrice);

            // 4. Описание товара (нижняя часть карточки)
            Label lblDescription = new Label
            {
                Text = description,
                Font = new Font(FontFamily.GenericSansSerif, 7F, FontStyle.Italic), // уменьшаем шрифт
                AutoSize = false, // отключаем автоматическое изменение размера
                Size = new Size(panel.Width - 20, 60), // явно задаем размер лейбла
                Location = new Point(10, 190) // размещение ниже цены
            };
            panel.Controls.Add(lblDescription);

            // Добавляем панель с товаром на общую панель
            flowLayoutPanel1.Controls.Add(panel);
        }
    }
}