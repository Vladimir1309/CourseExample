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

namespace Course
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

        private void SayHello(object sender, EventArgs e)
        {
            if (NameField.Text != "")
            {
                Output.Text = $"Привет {NameField.Text}";
            }
            else
            {
                MessageBox.Show("Введите имя");
            }
            }
    }
}