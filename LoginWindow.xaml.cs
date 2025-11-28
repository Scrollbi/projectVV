using project2.Models;
using System.Linq;
using System.Windows;

namespace project2
{
    public partial class LoginWindow : Window
    {
        private DatabaseContext _context;

        public LoginWindow()
        {
            InitializeComponent();
            _context = new DatabaseContext();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtStatus.Text = "Введите логин и пароль";
                return;
            }

            var user = _context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                MainWindow main = new MainWindow(user);
                main.Show();
                this.Close();
            }
            else
            {
                txtStatus.Text = "Неверный логин или пароль";
            }
        }
    }
}