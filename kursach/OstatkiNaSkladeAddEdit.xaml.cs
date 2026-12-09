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
    /// Логика взаимодействия для OstatkiNaSklade.xaml
    /// </summary>
    public partial class OstatkiNaSkladeAddEdit : Window
    {
        public OstatkiNaSkladeAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        WarehouseStock sko = new WarehouseStock();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.warehouseStock == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                sko = new WarehouseStock();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                sko = db.WarehouseStocks.Find(Data.warehouseStock.IdDetail);
            }
            DataContext = sko;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_numDetail.Text.Length == 0) errors.AppendLine("Введите номер детали!");
            if (tb_numSklad.Text.Length == 0) errors.AppendLine("Введите код спецификации!");
            if (tb_Quant.Text.Length == 0) errors.AppendLine("Введите количество!");
            if (dp_lastUpdate.Text.Length == 0) errors.AppendLine("Введите последнее изменение");


            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.warehouseStock == null)
                {
                    db.WarehouseStocks.Add(sko);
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
                db.WarehouseStocks.Remove(sko);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
