using System;
using System.Windows.Forms;

namespace ToyStoreApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Проверка подключения к БД
            if (!DbHelper.TestConnection())
            {
                MessageBox.Show("Не удалось подключиться к базе данных!\n\nПроверьте строку подключения в DbHelper.cs",
                    "Ошибка подключения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            // Показываем форму авторизации
            using (var loginForm = new LoginForm())
            {
                if (loginForm.ShowDialog() == DialogResult.OK)
                {
                    // Запускаем главную форму с данными пользователя
                    Application.Run(new MainForm(loginForm.CurrentUser, loginForm.IsGuest));
                }
                else
                {
                    // Пользователь закрыл окно авторизации (не нажал Войти или Гость)
                    return;
                }
            }
        }
    }
}