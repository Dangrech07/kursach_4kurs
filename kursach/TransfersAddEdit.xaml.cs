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
    /// Логика взаимодействия для Transfers.xaml
    /// </summary>
    public partial class TransfersAddEdit : Window
    {
        public TransfersAddEdit()
        {
            InitializeComponent();
        }
        AccountingForPartSpecificationsContext db = new AccountingForPartSpecificationsContext();
        Transfer tr = new Transfer();
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            if (Data.transfer == null)
            {
                Title = "Добавление записи";
                btn_AddEdit.Content = "Добавить";
                tr = new Transfer();
            }
            else
            {
                Title = "Изменение";
                btn_AddEdit.Content = "Изменить";
                tr = db.Transfers.Find(Data.transfer.IdСonversion);
            }
            DataContext = tr;
        }

        private void btn_AddEdit_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();
            if (tb_id.Text.Length == 0) errors.AppendLine("Введите ID перемещения!");
            if (tb_quantSteel.Text.Length == 0) errors.AppendLine("Введите количество стали!");
            if (tb_quantChugun.Text.Length == 0) errors.AppendLine("Введите количество чугуна!");
            if (tb_quantAluminium.Text == null) errors.AppendLine("Введите количество алюминия!");
            if (tb_quantCooper.Text == null) errors.AppendLine("Введите количество меди!");
            if (tb_quantBrass.Text == null) errors.AppendLine("Введите количество латуни!");
            if (tb_quantBronze.Text == null) errors.AppendLine("Введите количество бронзы!");
            if (tb_idUser.Text == null) errors.AppendLine("Введите код пользователя!");
            if (dp_dateTransfer.Text == null) errors.AppendLine("Введите дату перемещения!");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            try
            {
                if (Data.transfer == null)
                {
                    db.Transfers.Add(tr);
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
                db.Transfers.Remove(tr);
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
