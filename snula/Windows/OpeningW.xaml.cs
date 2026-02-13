using snula.Classes;
using snula.DB;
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

namespace snula.Windows
{
    /// <summary>
    /// Логика взаимодействия для OpeningW.xaml
    /// </summary>
    public partial class OpeningW : Window
    {
        public OpeningW()
        {
            InitializeComponent();
            logTb.Focus();
        }

        private void inButton_Click(object sender, RoutedEventArgs e)
        {
             var User = ConnectClass.db.Users.FirstOrDefault(x => x.login == logTb.Text && x.password == PsTb.Text);
            if (User != null)
            {
                UserClass.tekuser = $"{User.famil} {User.name[0]}.{User.otch[0]}.";

                AdminW admin = new AdminW();
                UserW user = new UserW();
                admin.profil.Text = $"🙍 {UserClass.tekuser}";
                if (User.IdRole == 1)
                {
                    admin.Show();
                    this.Close();
                }
                if (User.IdRole == 2)
                {
                    user.Show();
                    this.Close();
                }


            }
            else { MessageBox.Show("Повторите попытку", "Уведомление", MessageBoxButton.OK, MessageBoxImage.Information); }
        }

  

       

        private void PsTb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                inButton.Focus();
                inButton_Click((object)sender, e);
                e.Handled = true;
            }

        }

        private void logTb_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                PsTb.Focus();
                
            }

        }
    }
}
