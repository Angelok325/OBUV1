using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace obuv
{
    public partial class Form3 : Form
    {
        // Соединение с базой данных
        private readonly string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ObUv1;Integrated Security=True;";
        private SqlConnection dbConnection;
        private SqlDataAdapter adapter;
        private BindingSource bindingSource;
        private DataTable currentTable;

        public Form3()
        {
            InitializeComponent();
            dbConnection = new SqlConnection(connectionString);
            bindingSource = new BindingSource();
            LoadTablesComboBox();
        }

        // Загрузка таблиц в ComboBox
        private void LoadTablesComboBox()
        {
            comboBox.Items.Clear();
            comboBox.Items.AddRange(new[] { "Товар", "Заказ" });
            comboBox.SelectedIndexChanged += OnSelectedTableChange;
        }

        // Обработчик смены выбранного элемента в ComboBox
        private void OnSelectedTableChange(object sender, EventArgs e)
        {
            string selectedTableName = comboBox.SelectedItem?.ToString();
            if (selectedTableName != null)
            {
                FillDataGrid(selectedTableName);
            }
        }

        // Заполняем DataGridView данными из выбранной таблицы
        private void FillDataGrid(string tableName)
        {
            string selectQuery = $"SELECT * FROM {tableName}";
            adapter = new SqlDataAdapter(selectQuery, dbConnection);
            DataSet ds = new DataSet();
            adapter.Fill(ds, tableName);
            currentTable = ds.Tables[tableName];
            bindingSource.DataSource = currentTable;
            dataGridView1.DataSource = bindingSource;
        }

        // Обработчик изменения текста в поиске
        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            string filterExpression = textBox.Text;
            if (currentTable != null)
            {
                bindingSource.Filter = string.Format("({0} LIKE '%{1}%')",
                                                    currentTable.Columns[0].ColumnName, filterExpression);
            }
        }

        // Сортируем данные по возрастанию или убыванию
        private void sortAscending_Click(object sender, EventArgs e)
        {
            ApplySort(true);
        }

        private void sortDescending_Click(object sender, EventArgs e)
        {
            ApplySort(false);
        }

        // Применение сортировки
        private void ApplySort(bool ascending)
        {
            if (currentTable != null)
            {
                string columnName = dataGridView1.Columns[dataGridView1.SortedColumn.Index]?.Name ?? currentTable.Columns[0].ColumnName;
                string direction = ascending ? "ASC" : "DESC";
                bindingSource.Sort = $"{columnName} {direction}";
            }
        }
    }
}