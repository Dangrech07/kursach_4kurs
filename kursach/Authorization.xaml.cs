using kursach.ModelsDB;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace kursach
{
    /// <summary>
    /// Логика взаимодействия для Authorization.xaml
    /// </summary>
    public partial class Authorization : Window
    {
        public Authorization()
        {
            InitializeComponent();
        }
        DispatcherTimer _timer;
        int _countLogin = 1;
        private void Window_Activated(object sender, EventArgs e)
        {
            tb_login.Focus();
            MainWindow.Auth.Login = false;
            _timer=new DispatcherTimer();
            _timer.Interval = new TimeSpan(0,0,10);
            _timer.Tick += new EventHandler(timer_Tick);
        }
        private void timer_Tick(object sender, EventArgs e)
        {
            stackPanel.IsEnabled = true;
        }
        void GetCaptcha()
        {
            string masChar = "QWERTYUIOPASDFGHJKLZXCVBNMqwertyuiopasdfghjklzxcvbnm1234567890";
            string captcha = "";
            Random rand = new Random();
            for(int i = 1; i <= 6; i++)
            {
                captcha = captcha + masChar[rand.Next(0, masChar.Length)];
            }
            grid.Visibility=Visibility.Visible;
            txt_captcha.Text = captcha;
            tb_captcha.Text = null;
            txt_captcha.LayoutTransform = new RotateTransform(rand.Next(-15, 15));
            line.X1 = 10;
            line.Y1 = rand.Next(10, 40);
            line.X2 = 280;
            line.Y2 = rand.Next(10, 40);
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            using(AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
            {
                var user = _db.Users.Where(user => user.Login == tb_login.Text && user.Password == tb_Pass.Password);
                if (user.Count() == 1 && txt_captcha.Text == tb_captcha.Text)
                {
                    MainWindow.Auth.Login = true;
                    MainWindow.Auth.LastName = user.First().LastName;
                    MainWindow.Auth.Name = user.First().Name;
                    _db.UserRoles.Load();

                    MainWindow.Auth.Right = user.First().RoleNavigation.NameRole;
                    Close();
                }
                else
                {
                    if (user.Count() == 1)
                    {
                        MessageBox.Show("Капча неверна!");
                    }
                    else
                    {
                        MessageBox.Show("Пароль неверный");
                    }
                    GetCaptcha();
                    if (_countLogin >= 2)
                    {
                        stackPanel.IsEnabled = false;
                        _timer.Start();
                    }
                    _countLogin++;
                    tb_login.Focus();
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Guest_Click(object sender, RoutedEventArgs e)
        {
            MainWindow.Auth.Login = true;
            MainWindow.Auth.LastName = "Гость";
            MainWindow.Auth.Name = "";
            MainWindow.Auth.Right = "Клиент";
            Close();
        }
    }
}
