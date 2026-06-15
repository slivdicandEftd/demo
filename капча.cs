капча
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace CaptchaExample
{
    public partial class Form1 : Form
    {
        private List<int> userSequence = new List<int>();
        private readonly int[] correctSequence = { 1, 2, 3, 4 };

        public Form1()
        {
            InitializeComponent();

            pictureBox1.Tag = 1;
            pictureBox2.Tag = 2;
            pictureBox3.Tag = 3;
            pictureBox4.Tag = 4;

            pictureBox1.Click += PictureBox_Click;
            pictureBox2.Click += PictureBox_Click;
            pictureBox3.Click += PictureBox_Click;
            pictureBox4.Click += PictureBox_Click;
        }

        private void PictureBox_Click(object sender, EventArgs e)
        {
            PictureBox pb = (PictureBox)sender;

            int number = (int)pb.Tag;
            userSequence.Add(number);

            if (userSequence.Count == correctSequence.Length)
            {
                bool success = true;

                for (int i = 0; i < correctSequence.Length; i++)
                {
                    if (userSequence[i] != correctSequence[i])
                    {
                        success = false;
                        break;
                    }
                }

                if (success)
                {
                    MessageBox.Show(
                        "Капча успешно пройдена!",
                        "Успех",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    // Здесь можно разрешить вход
                    btnLogin.Enabled = true;
                }
                else
                {
                    MessageBox.Show(
                        "Неверная последовательность. Попробуйте снова.",
                        "Ошибка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    userSequence.Clear();
                }
            }
        }
    }
}