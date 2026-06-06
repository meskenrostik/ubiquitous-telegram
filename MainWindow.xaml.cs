using System.Windows;

namespace Practica6
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Пример: показать сообщение об успешной регистрации
            MessageBox.Show($"Пользователь \"{login}\" успешно зарегистрирован.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            // Очистка полей
            LoginTextBox.Clear();
            PasswordBox.Clear();
        }
    }
}