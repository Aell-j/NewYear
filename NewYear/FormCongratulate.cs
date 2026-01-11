using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NewYear
{
    public partial class FormCongratulate : Form
    {
        string userName;

        // Массив поздравлений
        string[] greetings =
        {
            "Пусть Новый год принесёт радость,\nтепло и много счастливых моментов!",
            "Желаю здоровья,\nудачи и исполнения всех желаний в Новом году!",
            "Пусть в Новом году каждый день\nбудет наполнен счастьем и улыбками!",
            "Желаю ярких эмоций,\nуспехов и настоящих чудес в Новом году!",
            "Пусть Новый год станет\nначалом чего-то прекрасного!"
        };

        Random random = new Random();


        public FormCongratulate(string name)
        {
            InitializeComponent();
            userName = name;

            labelName.Text = $"{userName}!";
            labelText.Text = greetings[random.Next(greetings.Length)];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}