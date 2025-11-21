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

namespace MozaikaApp
{
    public partial class Form3 : Form
    {

        public DBConnection database { get; set; }
        public string selectedTable { get; set; }


        public Form3()
        {
            InitializeComponent();

            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.Appearance = TabAppearance.Normal;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;
            tabControl1.Multiline = true;
        }
        

        private void ShowTable(string table, DataGridView dgw)
        {
            dgw.Rows.Clear();

            string queryString;

            database.openConnection();

            queryString = $"select * from {table}";
          
            SqlCommand command = new SqlCommand(queryString, database.getConnection());

            SqlDataAdapter adapter = new SqlDataAdapter(command);
            DataTable dt = new DataTable();

            adapter.Fill(dt);
            
            dgw.DataSource = dt;
            database.closeConnection();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            if (selectedTable == "Партнеры")
            {
                tabControl1.SelectedTab = tabPage1;
                ShowTable("Партнеры", dataGridView1);
            }
            else if (selectedTable == "Сотрудники")
            {
                tabControl1.SelectedTab = tabPage2;
                ShowTable("Сотрудники", dataGridView2);
            }
            else if (selectedTable == "Продукция")
            {
                tabControl1.SelectedTab = tabPage3;
                ShowTable("Продукция", dataGridView3);
            }
            else if (selectedTable == "Материалы")
            {
                tabControl1.SelectedTab = tabPage4;
                ShowTable("Материалы", dataGridView4);
            }
            else if (selectedTable == "Заявки")
            {
                tabControl1.SelectedTab = tabPage5;
                ShowTable("Заявки", dataGridView5);
            }
            else if (selectedTable == "Позиция заявки")
            {
                tabControl1.SelectedTab = tabPage6;
                ShowTable("Позиции_заявки", dataGridView6);
            }
            else if (selectedTable == "Поставщики")
            {
                tabControl1.SelectedTab = tabPage7;
                ShowTable("Поставщики", dataGridView7);
            }
            else if (selectedTable == "Движения склада")
            {
                tabControl1.SelectedTab = tabPage8;
                ShowTable("Движение_склада", dataGridView8);
            }
            else
            {
                tabControl1.SelectedTab = tabPage9;
                ShowTable("Поставки", dataGridView9);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form4 form4 = new Form4();
            form4.ShowDialog();
                
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int id;
            DataGridView dwg;

            if (selectedTable == "Партнеры")
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
                dwg = dataGridView1;
            }
            else if (selectedTable == "Сотрудники")
            {
                id = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Продукция")
            {
                id = Convert.ToInt32(dataGridView3.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Материалы")
            {
                id = Convert.ToInt32(dataGridView4.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Заявки")
            {
                id = Convert.ToInt32(dataGridView5.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Позиция заявки")
            {
                id = Convert.ToInt32(dataGridView6.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Поставщики")
            {
                id = Convert.ToInt32(dataGridView7.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Движения склада")
            {
                id = Convert.ToInt32(dataGridView8.CurrentRow.Cells[0].Value);
            }
            else
            {
                id = Convert.ToInt32(dataGridView9.CurrentRow.Cells[0].Value);
            }

            string queryString;

            database.openConnection();

            queryString = $"delete from {selectedTable} where id = {id}";

            SqlCommand command = new SqlCommand(queryString, database.getConnection());

            database.closeConnection();


            if (selectedTable == "Партнеры")
            {
                ShowTable("Партнеры", dataGridView1);
            }
            else if (selectedTable == "Сотрудники")
            {
                ShowTable("Сотрудники", dataGridView2);
            }
            else if (selectedTable == "Продукция")
            {
                ShowTable("Продукция", dataGridView3);
            }
            else if (selectedTable == "Материалы")
            {
                ShowTable("Материалы", dataGridView4);
            }
            else if (selectedTable == "Заявки")
            {
                ShowTable("Заявки", dataGridView5);
            }
            else if (selectedTable == "Позиция заявки")
            {
                ShowTable("Позиции_заявки", dataGridView6);
            }
            else if (selectedTable == "Поставщики")
            {
                ShowTable("Поставщики", dataGridView7);
            }
            else if (selectedTable == "Движения склада")
            {
                ShowTable("Движения_склада", dataGridView8);
            }
            else
            {
                ShowTable("Поставки", dataGridView9);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int id;

            if (selectedTable == "Партнеры")
            {
                id = Convert.ToInt32(dataGridView1.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Сотрудники")
            {
                id = Convert.ToInt32(dataGridView2.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Продукция")
            {
                id = Convert.ToInt32(dataGridView3.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Материалы")
            {
                id = Convert.ToInt32(dataGridView4.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Заявки")
            {
                id = Convert.ToInt32(dataGridView5.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Позиция заявки")
            {
                id = Convert.ToInt32(dataGridView6.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Поставщики")
            {
                id = Convert.ToInt32(dataGridView7.CurrentRow.Cells[0].Value);
            }
            else if (selectedTable == "Движения склада")
            {
                id = Convert.ToInt32(dataGridView8.CurrentRow.Cells[0].Value);
            }
            else
            {
                id = Convert.ToInt32(dataGridView9.CurrentRow.Cells[0].Value);
            }


            Form5 form5 = new Form5();
            form5.ShowDialog();
        }
    }
}
