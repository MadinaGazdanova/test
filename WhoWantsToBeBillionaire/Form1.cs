using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static WhoWantsToBeBillionaire.Class1;

namespace WhoWantsToBeBillionaire
{
    public partial class Form1 : Form

    {
        private Question[] question;
        public Form1()
        {
            InitializeComponent();
            

        

        
        
            // Инициализация вопросов
            Question question1 = new Question
            {
                Text = "jsjks",
                Answers = new List<string> { "11", "7", "4", "1" },
                CorrectAnswer = "7"
            };
            Question question2 = new Question
            {
                Text = "kzkzkzzkkzk",
                Answers = new List<string> { "11", "7", "4", "1" },
                CorrectAnswer = "7"
            };
            Question question3 = new Question
            {
                Text = "dhdhhdhdhdhdhd",
                Answers = new List<string> { "11", "7", "4", "1" },
                CorrectAnswer = "7"
            };

            question = new Question[] { question1, question2, question3 };

            // Начинаем игру
       
                
            Game();
        }

        public void Game()
        {
            for(int i = 0; i < question.Length; i++)
            {
                label1.Text = question[i].Text;
                button1.Text = question[i].Answers[0];
                button2.Text = question[i].Answers[1];
                button3.Text = question[i].Answers[2];
                button4.Text = question[i].Answers[3];
            }
            
        }
       

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
         
    }
}
