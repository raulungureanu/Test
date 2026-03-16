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

namespace TestWpf1Raul
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Get_Cat_Pic(object sender, RoutedEventArgs e)
        {
            try
            {
                // Aceasta este calea oficială WPF (Pack URI)
                // Format: "pack://application:,,,/NumePoza.extensie"
                ImaginePisica.Source = new BitmapImage(new Uri("pack://application:,,,/pisica.jpg"));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Eroare la încărcare: " + ex.Message);
            }
        }
        /*
        private void AdaugaTabNou_Click(object sender, RoutedEventArgs e)
        {
            // 1. Creăm un nou tab
            TabItem tabNou = new TabItem();
            tabNou.Header = "Tab Nou " + (numeTabControl.Items.Count + 1);

            // 2. Creăm conținutul pentru el (de exemplu un text)
            TextBlock text = new TextBlock();
            text.Text = "Acesta este un tab generat prin cod!";
            text.HorizontalAlignment = HorizontalAlignment.Center;

            // 3. Punem textul în tab și tab-ul în TabControl
            tabNou.Content = text;
            numeTabControl.Items.Add(tabNou);

            // 4. (Opțional) Selectăm tab-ul nou creat
            tabNou.Focus();
        }
        */

        // 1. Crearea unui tab nou când apeși pe "+"
        private void MyTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MyTabControl.SelectedItem == PlusTab)
            {
                // Creăm tab-ul nou
                TabItem newTab = new TabItem();
                newTab.Header = "Tab " + (MyTabControl.Items.Count); // Nume dinamic

                // Punem un conținut simplu în el
                newTab.Content = new TextBlock
                {
                    Text = "Conținut pentru " + newTab.Header,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };

                // Îl inserăm înainte de tab-ul "+"
                MyTabControl.Items.Insert(MyTabControl.Items.Count - 1, newTab);

                // Selectăm tab-ul nou creat
                MyTabControl.SelectedItem = newTab;
            }
        }

        // 2. Ștergerea tab-ului la click pe rotiță (Middle Click)
        private void MyTabControl_MouseDown(object sender, MouseButtonEventArgs e)
        {
            // Verificăm dacă s-a apăsat butonul din mijloc (rotița)
            if (e.ChangedButton == MouseButton.Middle)
            {
                // Găsim elementul pe care s-a dat click
                var tabItem = GetParentTabItem(e.OriginalSource as DependencyObject);

                // Dacă am dat click pe un TabItem și nu este cel de "+"
                if (tabItem != null && tabItem != PlusTab)
                {
                    MyTabControl.Items.Remove(tabItem);
                }
            }
        }

        // Funcție ajutătoare pentru a identifica Tab-ul de sub mouse
        private TabItem GetParentTabItem(DependencyObject obj)
        {
            while (obj != null && !(obj is TabItem))
            {
                obj = VisualTreeHelper.GetParent(obj);
            }
            return obj as TabItem;
        }
    }
}