3. Элементы формы

Добавьте на форму:

TextBox
txtLogin
txtPassword

Для txtPassword:

UseSystemPasswordChar = True
Label
label1 = Логин
label2 = Пароль
Button
btnLogin

Текст:

Войти
PictureBox

Добавьте 4 PictureBox:

pictureBox1
pictureBox2
pictureBox3
pictureBox4

Загрузите изображения:

captcha1.png
captcha2.png
captcha3.png
captcha4.png
4. Структура БД

Создайте класс подключения.

DB.cs
using System.Data.SqlClient;

namespace AuthorizationCaptcha
{
    class DB
    {
        SqlConnection connection =
            new SqlConnection(
            @"Data Source=.\SQLEXPRESS;
              Initial Catalog=AuthorizationDB;
              Integrated Security=True");

        public SqlConnection GetConnection()
        {
            return connection;
        }

        public void OpenConnection()
        {
            if(connection.State ==
               System.Data.ConnectionState.Closed)
            {
                connection.Open();
            }
        }

        public void CloseConnection()
        {
            if(connection.State ==
               System.Data.ConnectionState.Open)
            {
                connection.Close();
            }
        }
    }
}