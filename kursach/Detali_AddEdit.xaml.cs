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
    /// Логика взаимодействия для Detali.xaml
    /// </summary>
    public partial class Detali_AddEdit : Window
    {
        public Detali_AddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        Detail detail;
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            cb_pokup_proiz.ItemsSource= db.Details.ToList();
            cb_pokup_proiz.DisplayMemberPath = "IsPurchased";
            if(Data.detali == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                detail = new Detail();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                detail = db.Details.Find(Data.detali.IdDetail);
            }
            DataContext = db;
        }
        private void AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_kod.Text.Length == 0) errors.AppendLine("Введите код детали!");
            if (tb_Name.Text.Length == 0) errors.AppendLine("Введите название детали!");
            if (tb_Ed_izm.Text.Length == 0) errors.AppendLine("Введите единицу измерения!");
            if (cb_pokup_proiz.SelectedItem == null) errors.AppendLine("Введите 'покупаем или производим'!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if(Data.detali == null)
                {
                    db.Details.Add(detail);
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
                db.Details.Remove(detail);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
