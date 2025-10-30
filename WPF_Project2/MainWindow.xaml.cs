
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

namespace WPF_Project2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            myBattery.IsCharging = true;
           // myBattery.IsCharging = false;

            myBattery.BatteryLevel = 0;
        }

        private void btn_Battery_Click(object sender, RoutedEventArgs e) 
        {
            if (myBattery.IsCharging) // 배터리 충전 중이면 중단버튼, 중단 중이면 충전버튼
            {
                myBattery.IsCharging = false;
                btn_Battery.Content = "충전하기";
            }
            else
            {
                myBattery.IsCharging= true;
                btn_Battery.Content = "중단하기";
            }
        }

        
    }
}