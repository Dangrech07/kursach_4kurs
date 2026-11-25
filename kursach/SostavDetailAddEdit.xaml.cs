using kursach.ModelsDB;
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

namespace kursach
{
    /// <summary>
    /// Логика взаимодействия для SostavDetail.xaml
    /// </summary>
    public partial class SostavDetailAddEdit : Window
    {
        public SostavDetailAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        CompositionOfDetail sostav = new CompositionOfDetail();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.CompOfDetail == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                sostav = new CompositionOfDetail();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                sostav = db.CompositionOfDetails.Find(Data.CompOfDetail.IdDetailNavigation);
            }
            DataContext = sostav;
        }
        private void AddEdit_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
