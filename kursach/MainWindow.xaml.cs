using kursach.ModelsDB;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace kursach
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public static class Data
    {
        public static Detail? detali;
        public static CompositionOfDetail? CompOfDetail;
        public static ProductionOrder? productionOrder;
        public static ProductionOrderComponent? productionOrderComp;
        public static Specification? specification;
        public static Transfer? transfer;
        public static Warehouse? warehouse;
        public static WarehouseStock? warehouseStock;
    }
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        public static class Auth
        {
            public static User? user;
            public static bool Login = false;
            public static string LastName;
            public static string Name;

            public static string Right;
        }
        

        private void Window_Initialized(object sender, EventArgs e)
        {
            Authorization f = new Authorization();
            f.ShowDialog();
            if (Auth.Login == false) Close();
            if (Auth.Right == "admin") ;
            if (Auth.Right == "Клиент")
            {
                grid_sklad.IsEnabled = false;
            }
            Title=Title+" "+ Auth.LastName + " "+ Auth.Name+" "+" ("+ Auth.Right+")";
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadDBinDG();
        }
        void LoadDBinDG()
        {
           using(AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
           {
                if (ti_detali.IsSelected)
                {
                    int selectedIndex = dg_ditail.SelectedIndex;
                    dg_ditail.ItemsSource=_db.Details.ToList();
                    if(selectedIndex != -1)
                    {
                        if(selectedIndex >= dg_ditail.Items.Count) selectedIndex = dg_ditail.Items.Count-1;
                        dg_ditail.SelectedIndex = selectedIndex;
                        dg_ditail.ScrollIntoView(dg_ditail.SelectedItem);
                    }
                    dg_ditail.Focus();
                }
                if (ti_sostav_detali.IsSelected)
                {
                    int selectedIndex = dg_sostavditail.SelectedIndex;
                    dg_sostavditail.ItemsSource = _db.CompositionOfDetails.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_sostavditail.Items.Count) selectedIndex = dg_sostavditail.Items.Count - 1;
                        dg_sostavditail.SelectedIndex = selectedIndex;
                        dg_sostavditail.ScrollIntoView(dg_sostavditail.SelectedItem);
                    }
                    dg_sostavditail.Focus();
                }
                if (ti_sklad.IsSelected)
                {
                    int selectedIndex = dg_sklad.SelectedIndex;
                    dg_sklad.ItemsSource = _db.Warehouses.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_sklad.Items.Count) selectedIndex = dg_sklad.Items.Count - 1;
                        dg_sklad.SelectedIndex = selectedIndex;
                        dg_sklad.ScrollIntoView(dg_sklad.SelectedItem);
                    }
                    dg_sklad.Focus();
                }

                if (ti_peremeshenie.IsSelected)
                {
                    int selectedIndex = dg_transfer.SelectedIndex;
                    dg_transfer.ItemsSource = _db.Transfers.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_transfer.Items.Count) selectedIndex = dg_transfer.Items.Count - 1;
                        dg_transfer.SelectedIndex = selectedIndex;
                        dg_transfer.ScrollIntoView(dg_transfer.SelectedItem);
                    }
                    dg_transfer.Focus();
                }
                if (ti_componentiProizZakazov.IsSelected)
                {
                    int selectedIndex = dg_componentorder.SelectedIndex;
                    dg_componentorder.ItemsSource = _db.ProductionOrderComponents.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_componentorder.Items.Count) selectedIndex = dg_componentorder.Items.Count - 1;
                        dg_componentorder.SelectedIndex = selectedIndex;
                        dg_componentorder.ScrollIntoView(dg_componentorder.SelectedItem);
                    }
                    dg_componentorder.Focus();
                }
                if (ti_proizZakazi.IsSelected)
                {
                    int selectedIndex = dg_order.SelectedIndex;
                    dg_order.ItemsSource = _db.ProductionOrders.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_order.Items.Count) selectedIndex = dg_order.Items.Count - 1;
                        dg_order.SelectedIndex = selectedIndex;
                        dg_order.ScrollIntoView(dg_order.SelectedItem);
                    }
                    dg_order.Focus();
                }
                if (ti_ostatki_na_sklade.IsSelected)
                {
                    int selectedIndex = dg_ostatki.SelectedIndex;
                    dg_ostatki.ItemsSource = _db.WarehouseStocks.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_ostatki.Items.Count) selectedIndex = dg_ostatki.Items.Count - 1;
                        dg_ostatki.SelectedIndex = selectedIndex;
                        dg_ostatki.ScrollIntoView(dg_ostatki.SelectedItem);
                    }
                    dg_ostatki.Focus();
                }
                if (ti_specificatsii.IsSelected)
                {
                    int selectedIndex = dg_specific.SelectedIndex;
                    dg_specific.ItemsSource = _db.Specifications.ToList();
                    if (selectedIndex != -1)
                    {
                        if (selectedIndex >= dg_specific.Items.Count) selectedIndex = dg_specific.Items.Count - 1;
                        dg_specific.SelectedIndex = selectedIndex;
                        dg_specific.ScrollIntoView(dg_specific.SelectedItem);
                    }
                    dg_specific.Focus();
                }
            }
        }

        private void Del_Click(object sender, RoutedEventArgs e)
        {
            if (ti_detali.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Detail row = (Detail)dg_ditail.SelectedItem;
                        if(row != null)
                        {
                            using(AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.Details.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_ditail.Focus();
            }
            if (ti_sostav_detali.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        CompositionOfDetail row = (CompositionOfDetail)dg_sostavditail.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.CompositionOfDetails.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_sostavditail.Focus();
            }
            if (ti_sklad.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Warehouse row = (Warehouse)dg_sklad.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.Warehouses.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_sklad.Focus();
            }
            if (ti_peremeshenie.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Transfer row = (Transfer)dg_transfer.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.Transfers.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_transfer.Focus();
            }
            if (ti_componentiProizZakazov.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        ProductionOrderComponent row = (ProductionOrderComponent)dg_componentorder.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.ProductionOrderComponents.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_componentorder.Focus();
            }
            if (ti_proizZakazi.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        ProductionOrder row = (ProductionOrder)dg_order.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.ProductionOrders.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_order.Focus();
            }
            if (ti_ostatki_na_sklade.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        WarehouseStock row = (WarehouseStock)dg_ostatki.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.WarehouseStocks.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_ostatki.Focus();
            }
            if (ti_specificatsii.IsSelected)
            {
                MessageBoxResult result;
                result = MessageBox.Show("Удалить запись?", "Удаление записи",
                    MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Specification row = (Specification)dg_specific.SelectedItem;
                        if (row != null)
                        {
                            using (AccountingForPartSpecificationsContext _db = new AccountingForPartSpecificationsContext())
                            {
                                _db.Specifications.Remove(row);
                                _db.SaveChanges();
                            }
                            LoadDBinDG();
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка удаления");
                    }
                }
                else dg_specific.Focus();
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            if (ti_detali.IsSelected)
            {
                Data.detali = null;
                Detali_AddEdit f = new Detali_AddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_sostav_detali.IsSelected)
            {
                Data.CompOfDetail = null;
                SostavDetailAddEdit f = new SostavDetailAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_sklad.IsSelected)
            {
                Data.warehouse = null;
                SkladiAddEdit f = new SkladiAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_peremeshenie.IsSelected)
            {
                Data.transfer = null;
                TransfersAddEdit f = new TransfersAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_componentiProizZakazov.IsSelected)
            {
                Data.productionOrderComp = null;
                CompProizZakazovAddEdit f = new CompProizZakazovAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_proizZakazi.IsSelected)
            {
                Data.productionOrder = null;
                ProizvodZakazAddEdit f = new ProizvodZakazAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_ostatki_na_sklade.IsSelected)
            {
                Data.warehouseStock = null;
                OstatkiNaSkladeAddEdit f = new OstatkiNaSkladeAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
            if (ti_specificatsii.IsSelected)
            {
                Data.specification = null;
                SpecificationsAddEdit f = new SpecificationsAddEdit();
                f.Owner = this;
                f.ShowDialog();
                LoadDBinDG();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (ti_detali.IsSelected)
            {
                if(dg_ditail.SelectedItem != null)
                {
                    Data.detali = (Detail)dg_ditail.SelectedItem;
                    Detali_AddEdit f = new Detali_AddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_sostav_detali.IsSelected)
            {
                if (dg_sostavditail.SelectedItem != null)
                {
                    Data.CompOfDetail = (CompositionOfDetail)dg_sostavditail.SelectedItem;
                    SostavDetailAddEdit f = new SostavDetailAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_sklad.IsSelected)
            {
                if (dg_sklad.SelectedItem != null)
                {
                    Data.warehouse = (Warehouse)dg_sklad.SelectedItem;
                    SkladiAddEdit f = new SkladiAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }

            if (ti_peremeshenie.IsSelected)
            {
                if (dg_transfer.SelectedItem != null)
                {
                    Data.transfer = (Transfer)dg_transfer.SelectedItem;
                    TransfersAddEdit f = new TransfersAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_componentiProizZakazov.IsSelected)
            {
                if (dg_componentorder.SelectedItem != null)
                {
                    Data.productionOrderComp = (ProductionOrderComponent)dg_componentorder.SelectedItem;
                    CompProizZakazovAddEdit f = new CompProizZakazovAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_proizZakazi.IsSelected)
            {
                if (dg_order.SelectedItem != null)
                {
                    Data.productionOrder = (ProductionOrder)dg_order.SelectedItem;
                    ProizvodZakazAddEdit f = new ProizvodZakazAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_ostatki_na_sklade.IsSelected)
            {
                if (dg_ostatki.SelectedItem != null)
                {
                    Data.warehouseStock = (WarehouseStock)dg_ostatki.SelectedItem;
                    OstatkiNaSkladeAddEdit f = new OstatkiNaSkladeAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
            if (ti_specificatsii.IsSelected)
            {
                if (dg_specific.SelectedItem != null)
                {
                    Data.specification = (Specification)dg_specific.SelectedItem;
                    SpecificationsAddEdit f = new SpecificationsAddEdit();
                    f.Owner = this;
                    f.ShowDialog();
                    LoadDBinDG();
                }
            }
        }

        private void TabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(e.Source is TabControl)
            {
                LoadDBinDG();
            }
        }
        //if (ti_detali.IsSelected)
        //    {

        //    }
        //    if (ti_sostav_detali.IsSelected)
        //    {

        //    }
        //if (ti_sklad.IsSelected)
        //{

        //}

        //if (ti_peremeshenie.IsSelected)
        //{

        //}
        //if (ti_componentiProizZakazov.IsSelected)
        //{

        //}
        //if (ti_proizZakazi.IsSelected)
        //{

        //}
        //if (ti_ostatki_na_sklade.IsSelected)
        //{

        //}
        //if (ti_specificatsii.IsSelected)
        //{

        //}
    }
}