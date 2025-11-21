using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace MozaikaApp
{
    public partial class Form2 : Form
    {
        public DBConnection database { get; set; }

        public Form2()
        {
            InitializeComponent();
        }

        private void OpenTable(string nameTable)
        {
            Form3 form3 = new Form3();
            form3.database = database;
            form3.selectedTable = nameTable;
            form3.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (sender == button1)
            {
                OpenTable("Партнеры");
            }
            else if (sender == button2)
            {
                OpenTable("Сотрудники");
            }
            else if (sender == button3)
            {
                OpenTable("Продукция");
            }
            else if(sender == button4)
            {
                OpenTable("Материалы");
            }
            else if(sender == button5)
            {
                OpenTable("Заявки");
                
            }
            else if(sender == button6)
            {
                OpenTable("Позиция заявки");
               
            }
            else if(sender == button7)
            {
                OpenTable("Поставщики");
       
            }
            else if(sender == button8)
            {
                OpenTable("Движения склада");
            }
            else
            {
                OpenTable("Поставки");
            }

        }
    }
}
