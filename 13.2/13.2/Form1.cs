using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _13._2
{
    public partial class Form1 : Form
    {
        private IList<Student> studentsList = new List<Student>();

        
        public Form1()
        {
            InitializeComponent();
            

            this.buttonAdd.Click += new EventHandler(buttonAdd_Click);
            this.удалитьToolStripMenuItem.Click += new EventHandler(удалитьToolStripMenuItem_Click);
        }

        private void AddStudent(string name, string surname, string recordBookNumber)
        {
            Student student = new Student(name, surname, recordBookNumber);
            studentsList.Add(student);
            ShowListInGrid();
        }

        private void DeleteStudent(int elementIndex)
        {
            if (elementIndex >= 0 && elementIndex < studentsList.Count)
            {
                studentsList.RemoveAt(elementIndex);
                ShowListInGrid();
            }
        }

        private void ShowListInGrid()
        {
            dataGridView1.Rows.Clear();
            foreach (Student s in studentsList)
            {
                DataGridViewRow row = new DataGridViewRow();

                DataGridViewTextBoxCell cell1 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell2 = new DataGridViewTextBoxCell();
                DataGridViewTextBoxCell cell3 = new DataGridViewTextBoxCell();

                cell1.ValueType = typeof(string);
                cell1.Value = s.GetName();

                cell2.ValueType = typeof(string);
                cell2.Value = s.GetSurnsme();

                cell3.ValueType = typeof(string);
                cell3.Value = s.GetRecordBookNumber();

                row.Cells.Add(cell1);
                row.Cells.Add(cell2);
                row.Cells.Add(cell3);

                dataGridView1.Rows.Add(row);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxName.Text) &&
                !string.IsNullOrWhiteSpace(textBoxSurname.Text) &&
                !string.IsNullOrWhiteSpace(textBoxRexordBook.Text))

            {
                AddStudent(textBoxName.Text, textBoxSurname.Text, textBoxRexordBook.Text);

                textBoxName.Clear();
                textBoxSurname.Clear();
                textBoxRexordBook.Clear();
            }
            else
            {
                MessageBox.Show("Заполнить все поля!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void удалитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedCells.Count > 0)
            {
                int selectedRow = dataGridView1.SelectedCells[0].RowIndex;

                if (selectedRow >= 0 && selectedRow < studentsList.Count)
                {
                    DialogResult dr = MessageBox.Show("Удалить студента?", "Подтверждение",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (dr == DialogResult.Yes)
                    {
                        try
                        {
                            DeleteStudent(selectedRow);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Ошибка при удалении: " + ex.Message);
                        }
                    }
                }
            }
        }
    }
}
