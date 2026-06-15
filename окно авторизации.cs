окно авторизации
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AuthorizationCaptcha
{
    public partial class Form1 : Form
    {
        DB database = new DB();

        private int attempts = 3;

        private bool captchaPassed = false;

        private List<int> userSequence =
            new List<int>();

        private readonly int[] correctSequence =
        {
            1,2,3,4
        };

        public Form1()
        {
            InitializeComponent();

            btnLogin.Enabled = false;

            pictureBox1.Tag = 1;
            pictureBox2.Tag = 2;
            pictureBox3.Tag = 3;
            pictureBox4.Tag = 4;

            pictureBox1.Click += Picture_Click;
            pictureBox2.Click += Picture_Click;
            pictureBox3.Click += Picture_Click;
            pictureBox4.Click += Picture_Click;
        }

        private void Picture_Click(
            object sender,
            EventArgs e)
        {
            PictureBox pb =
                sender as PictureBox;

            int number =
                Convert.ToInt32(pb.Tag);

            userSequence.Add(number);

            if(userSequence.Count == 4)
            {
                bool correct = true;

                for(int i = 0;
                    i < correctSequence.Length;
                    i++)
                {
                    if(userSequence[i]
                       != correctSequence[i])
                    {
                        correct = false;
                        break;
                    }
                }

                if(correct)
                {
                    captchaPassed = true;

                    btnLogin.Enabled = true;

                    MessageBox.Show(
                        "Капча пройдена!");
                }
                else
                {
                    MessageBox.Show(
                        "Капча введена неверно!");

                    userSequence.Clear();
                }
            }
        }

        private void btnLogin_Click(
            object sender,
            EventArgs e)
        {
            if (!captchaPassed)
            {
                MessageBox.Show(
                    "Сначала пройдите капчу!");

                return;
            }

            string login =
                txtLogin.Text.Trim();

            string password =
                txtPassword.Text.Trim();

            SqlDataAdapter adapter =
                new SqlDataAdapter();

            System.Data.DataTable table =
                new System.Data.DataTable();

            string query =
                @"SELECT *
                  FROM Users
                  WHERE LoginUser=@login
                  AND PasswordUser=@password";

            SqlCommand command =
                new SqlCommand(
                    query,
                    database.GetConnection());

            command.Parameters.AddWithValue(
                "@login",
                login);

            command.Parameters.AddWithValue(
                "@password",
                password);

            adapter.SelectCommand =
                command;

            adapter.Fill(table);

            if(table.Rows.Count == 1)
            {
                string role =
                    table.Rows[0]["RoleUser"]
                    .ToString();

                if(role == "Administrator")
                {
                    MessageBox.Show(
                        "Вход выполнен.");

                    this.Hide();

                    AdminForm admin =
                        new AdminForm();

                    admin.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Вход разрешён только администратору.");
                }
            }
            else
            {
                attempts--;

                MessageBox.Show(
                    $"Неверный логин или пароль.\n" +
                    $"Осталось попыток: {attempts}");

                if(attempts == 0)
                {
                    MessageBox.Show(
                        "Превышено количество попыток.");

                    Application.Exit();
                }
            }
        }
    }
}