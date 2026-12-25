using StudentManagement.Models;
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

namespace StudentManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public StudentManagementDbContext context;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void Windows_Loaded(object sender, RoutedEventArgs e)
        {
         
        }
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            context = new StudentManagementDbContext();
            //context.Database.EnsureCreated();
            lvStudents.ItemsSource = context.Students.ToList();
        }
    }
}