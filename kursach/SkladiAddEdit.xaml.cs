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
    /// Логика взаимодействия для SkladiAddEdit.xaml
    /// </summary>
    public partial class SkladiAddEdit : Window
    {
        public SkladiAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        Warehouse sk = new Warehouse();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.warehouse == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                sk = new Warehouse();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                sk = db.Warehouses.Find(Data.warehouse.IdWarehouse);
            }
            DataContext = sk;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_numSklad.Text.Length == 0) errors.AppendLine("Введите номер склада!");
            if (tb_nameSklad.Text.Length == 0) errors.AppendLine("Введите название склада!");
            if (tb_adresSklad.Text.Length == 0) errors.AppendLine("Введите адрес склада!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.warehouse == null)
                {
                    db.Warehouses.Add(sk);
                    db.SaveChanges();
                }
                else
                {
                    db.SaveChanges();
                }
                this.Close();
            }
            catch (Exception ex)
            {
                db.Warehouses.Remove(sk);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
