using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace GradeStudent
{
    public partial class Form1 : Form
    {

        List<string> subject = new List<string>();
        List<List<int>> allGrades = new List<List<int>>(); // оценки для каждого предмета
        public Form1()
        {
            InitializeComponent();
            subject.Add("Математика");
            subject.Add("Русский язык");

            allGrades.Add(new List<int>()); // математика

            allGrades.Add(new List<int>()); // русский язык

            listBox1.Items.Clear();
            foreach (string s in subject)
            {
                listBox1.Items.Add(s);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string newSubject = textBox1.Text.Trim(); // trim удаляет лишние проблемы.

            if (newSubject == "")
            {
                label3.Text = "Введите название предмета";
                return;
            }

            foreach (string s in subject)
            {
                if (s == newSubject)
                {
                    label3.Text = "Такой предмет уже есть!";
                    return;
                } 
            }

            subject.Add(newSubject);
            allGrades.Add(new List<int>());

            listBox1.Items.Clear();
            foreach (string s in subject)
            {
                listBox1.Items.Add(s);
            }

            textBox1.Clear();
            label3.Text = "";
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1) return;

            int index = listBox1.SelectedIndex;

            listBox2.Items.Clear();

            foreach (int grade in allGrades[index])
            {
                listBox2.Items.Add(grade);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                label3.Text = "Сначала выберите предмет";
                return;
            }

            if (textBox2.Text == "")
            {
                label3.Text = "Введите оценку";
                return;
            }

            int grade;
            try
            {
                grade = Convert.ToInt32(textBox2.Text);

            }
            catch
            {
                label3.Text = "Ошибка введите число от 2 до 5";
                return;
            }
            if (grade < 2 || grade > 5)
            {
                label3.Text = "Оценка должна быть от 2 до 5";
                return;
            }

            // Добавить оценку
            int index = listBox1.SelectedIndex;
            allGrades[index].Add(grade);

            // Обновляем показ оценок
            foreach (int g in allGrades[index])
            {
                listBox2.Items.Add(g);
            }

            int sum = 0;
            foreach (int g in allGrades[index])
            {
                sum = sum + g;
            }
            double avg = (double)sum / allGrades[index].Count;

            label2.Text= "Средний балл:" + avg.ToString("F2");
            
            
        }

    }
}
