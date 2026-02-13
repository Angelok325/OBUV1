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

namespace obuv
{
    public partial class Form2 : Form
    {
        // Переменные для хранения соединения с базой данных и текущего набора данных
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=ObUv1;Integrated Security=True;";
        private SqlConnection dbConnection;
        private SqlDataAdapter adapter;
        private BindingSource bindingSource;
        private DataTable currentTable;

        public Form2()
        {
            InitializeComponent();
            dbConnection = new SqlConnection(connectionString);
            bindingSource = new BindingSource();
            LoadTablesComboBox();
        }

        // Загрузка списка таблиц в ComboBox
        private void LoadTablesComboBox()
        {
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new[] { "Заказ", "Товар", "Пункт_выдачи" });
            comboBox1.SelectedIndexChanged += OnSelectedTableChange;
        }

        // Выбор активной таблицы
        private void OnSelectedTableChange(object sender, EventArgs e)
        {
            string selectedTableName = comboBox1.SelectedItem?.ToString();
            if (selectedTableName != null)
            {
                FillDataGrid(selectedTableName);
            }
        }

        // Заполнение GridView выбранными данными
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

        // Поиск по фильтру
        private void textBox_TextChanged(object sender, EventArgs e)
        {
            string filterExpression = textBox.Text;
            if (currentTable != null)
            {
                bindingSource.Filter = string.Format("({0} LIKE '%{1}%')",
                                                    currentTable.Columns[0].ColumnName, filterExpression);
            }
        }

        // Редактирование ячейки
        private void dataGridView1_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            SaveChanges(currentTable.TableName);
        }

        // Сохранение изменений в базе данных
        private void SaveChanges(string tableName)
        {
            SqlCommandBuilder commandBuilder = new SqlCommandBuilder(adapter);
            adapter.Update(currentTable);
        }

        // Удаление выбранной строки
        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                DialogResult dialogResult = MessageBox.Show("Вы уверены, что хотите удалить запись?",
                                                           "Удаление записи", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (dialogResult == DialogResult.Yes)
                {
                    int rowIndex = dataGridView1.CurrentRow.Index;
                    bindingSource.RemoveAt(rowIndex);
                    SaveChanges(currentTable.TableName);
                }
            }
        }

        // Кнопка добавления новой строки
       private void button2_Click_1(object sender, EventArgs e)
        {
            currentTable.Rows.Add(currentTable.NewRow());
            dataGridView1.Focus();
        } 

        // Кнопка сортировки
       private void button3_Click_1(object sender, EventArgs e)
        {
            ApplySort(true);
        } 

        // Метод для сортировки
        private void ApplySort(bool ascending)
        {
            if (currentTable != null)
            {
                string columnName = dataGridView1.Columns[dataGridView1.SortedColumn.Index].Name;
                string direction = ascending ? "ASC" : "DESC";
                bindingSource.Sort = $"{columnName} {direction}";
            }
        }

        
    }
}