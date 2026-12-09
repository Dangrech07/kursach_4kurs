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
    /// Логика взаимодействия для ProizvodZakazAddEdit.xaml
    /// </summary>
    public partial class ProizvodZakazAddEdit : Window
    {
        public ProizvodZakazAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        ProductionOrder po = new ProductionOrder();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.productionOrder == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                po = new ProductionOrder();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                po = db.ProductionOrders.Find(Data.productionOrder.IdOrder);
            }
            DataContext = po;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_numZakaz.Text.Length == 0) errors.AppendLine("Введите номер заказа!");
            if (tb_numDetail.Text.Length == 0) errors.AppendLine("Введите номер детали!");
            if (tb_quant.Text.Length == 0) errors.AppendLine("Введите количество!");
            if (tb_numSklad.Text.Length == 0) errors.AppendLine("Введите номер склада!");
            if (tb_numUser.Text.Length == 0) errors.AppendLine("Введите номер пользователя!");
            if (cb_status.SelectedItem == null) errors.AppendLine("Введите статус!"); 
            if (tb_quant.Text.Length == 0) errors.AppendLine("Введите номер компонента детали!");
            if (dp_Create.Text == null) errors.AppendLine("Введите дату создания заказа!");
            if (dp_End.Text == null && cb_status.SelectedItem == "Завершен") errors.AppendLine("Статус не может быть завершен если нет даты завершения!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.productionOrder == null)
                {
                    db.ProductionOrders.Add(po);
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
                db.ProductionOrders.Remove(po);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
