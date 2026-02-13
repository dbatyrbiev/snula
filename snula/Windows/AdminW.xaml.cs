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
    /// Логика взаимодействия для AdminW.xaml
    /// </summary>
    public partial class AdminW : Window
    {
        public AdminW()
        {
            InitializeComponent();
        }

        private void outItm_Selected(object sender, RoutedEventArgs e)
        {
            OpeningW opening = new OpeningW();
            opening.Show();
            this.Close();

        }
    }
}
