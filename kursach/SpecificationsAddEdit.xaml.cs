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
    /// Логика взаимодействия для Specifications.xaml
    /// </summary>
    public partial class SpecificationsAddEdit : Window
    {
        public SpecificationsAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        Specification sp = new Specification();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.specification == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                sp = new Specification();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                sp = db.Specifications.Find(Data.specification.IdSpecification);
            }
            DataContext = sp;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_numSP.Text.Length == 0) errors.AppendLine("Введите код спецификации!");
            if (tb_numDetail.Text.Length == 0) errors.AppendLine("Введите номер детали!");
            if (tb_numCompDetail.Text.Length == 0) errors.AppendLine("Введите номер компонента детали!");
            if (tb_quant.Text == null) errors.AppendLine("Введите количество!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.specification == null)
                {
                    db.Specifications.Add(sp);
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
                db.Specifications.Remove(sp);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
