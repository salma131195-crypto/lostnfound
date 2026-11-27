using System;
using System.Windows;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace lostnfound
{
    public partial class AddItemWindow : Window
    {
        string photoPath = "";

        public AddItemWindow()
        {
            InitializeComponent();
        }

        void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.jpeg;*.png";

            if (dlg.ShowDialog() == true)
            {
                photoPath = dlg.FileName;
                imgPhoto.Source = new BitmapImage(new Uri(photoPath));
                txtNoPhoto.Visibility = Visibility.Collapsed;
            }
        }

        void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}