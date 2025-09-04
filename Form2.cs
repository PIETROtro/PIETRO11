using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PIETRO11
{
    public partial class Form2 : Form
    {
        public List<string> listTarefa = new List<string>();
        public Form2()
        {
            InitializeComponent();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!comboBox1.Items.Contains(checkedListBox1))
            {
                comboBox1.Items.Add(checkedListBox1);
            }
            else
            {
                MessageBox.Show("Essa palavra já foi adicionada.");
            }
            var button2 = new System.Windows.Forms.Button();
            button2.Text = "Clique aqui";
            button2.Location = new Point(50, 50);
            this.Controls.Add(button2);
            {

            }
        }

        private void checkedListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string palavra = comboBox1.Text;
            listTarefa.Add(palavra);

            if (!string.IsNullOrEmpty(palavra))
            {
                if (!comboBox1.Items.Contains(palavra))
                {
                    comboBox1.Items.Add(palavra);
                }

                if (!checkedListBox1.Items.Contains(palavra))
                {
                    checkedListBox1.Items.Add(palavra);
                }
                checkedListBox1.Focus();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> checkedItems = new List<string>();
            foreach (var item in checkedListBox1.CheckedItems)
            {
                checkedItems.Add(item.ToString());
            }
            foreach (var item in checkedItems)
            {
                listTarefa.Remove(item);
            }
            checkedListBox1.Items.Clear();
            foreach (var tarefas in listTarefa)
            {
                checkedListBox1.Items.Add(tarefas);
            }
        }   
    }
}
