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
    /// Логика взаимодействия для CompProizZakazov.xaml
    /// </summary>
    public partial class CompProizZakazovAddEdit : Window
    {
        public CompProizZakazovAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        ProductionOrderComponent poc = new ProductionOrderComponent();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.productionOrderComp == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                poc = new ProductionOrderComponent();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                poc = db.ProductionOrderComponents.Find(Data.productionOrderComp.IdComponentDetail);
            }
            DataContext = poc;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_numZakaz.Text.Length == 0) errors.AppendLine("Введите номер заказа!");
            //if (tb_numCompDetail.Text.Length == 0) errors.AppendLine("Введите номер компонента детали!");
            if (tb_planQuant.Text == null) errors.AppendLine("Введите планируемое количество!");
            if (tb_factQuant.Text == null) errors.AppendLine("Введите фактическое количество!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.productionOrderComp == null)
                {
                    db.ProductionOrderComponents.Add(poc);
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
                db.ProductionOrderComponents.Remove(poc);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
