using System.Windows;

namespace lostnfound
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow w = new AddItemWindow();
            w.Owner = this;
            w.ShowDialog();
        }
    }
}