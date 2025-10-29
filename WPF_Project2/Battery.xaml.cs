using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WPF_Project2
{
    /// <summary>
    /// Battery.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class Battery : UserControl
    {
        private DispatcherTimer chargeTimer;
        private DispatcherTimer blinkTimer;
        private bool isImageVisible = true;

        public Battery()
        {
            InitializeComponent();

            chargeTimer = new DispatcherTimer(); // 충전 타이머
            chargeTimer.Tick += ChargeTimer_Tick;
            chargeTimer.Interval = TimeSpan.FromSeconds(0.1); //0.1초마다 타이머

            blinkTimer = new DispatcherTimer(); // 이미지 타이머
            blinkTimer.Tick += BlinkTimer_Tick;
            blinkTimer.Interval = TimeSpan.FromSeconds(0.5);
        }

        private void BlinkTimer_Tick(object? sender, EventArgs e) // 이미지 타이머
        {
            if (isImageVisible)
            {
                energy_image.Opacity = 0.2; // => 투명도 조절
                //energy_image.Visibility = Visibility.Collapsed; //// => 사라지고 나타나게 
            }
            else
            {
                energy_image.Opacity = 0.7;
                //energy_image.Visibility = Visibility.Visible;
            }
            isImageVisible = !isImageVisible;
        }

        private void ChargeTimer_Tick(object? sender, EventArgs e) // 충전 타이머
        {
            if (!IsCharging)
                return; // 충전 중이 아닐 땐 아무것도 안함

            if (BatteryLevel < 100) // 99까지 1퍼씩 증가
            {
                BatteryLevel += 1;
                energy_image.Visibility = Visibility.Visible;
            }
            else 
            {
                chargeTimer.Stop(); // 100%가 되면 타이머 정지
                energy_image.Visibility= Visibility.Collapsed; // => 숨김
                blinkTimer.Stop();

            }
        }
        public int BatteryLevel // 배터리 레벨 의존 속성 추가
        {
            get { return (int)GetValue(BatteryLevelProperty); } // wpf 내부 스토리지에서 현재 값을 가져옴
            set { SetValue(BatteryLevelProperty, value); } // 신호 전달
        }

        public static readonly DependencyProperty BatteryLevelProperty = // DependencyProperty 등록
            DependencyProperty.Register("BatteryLevel", // 속성 이름
                typeof(int), // 속성 데이터 타입
                typeof(Battery), // 속성을 소유한 클래스 타입
                new PropertyMetadata(0, BatteryLevelChanged)); // 기본 메타데이터, 초기값, 값이 바뀔 때 호출되는 콜백

        private static void BatteryLevelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) // 콜백 함수
        { // BatteryLevel 값이 바뀔 때마다 WPF가 자동으로 호출해주는 메서드
            Battery battery = (Battery)d;
            battery.UpdateBatteryBlocks((int)e.NewValue);
        }


        public bool IsCharging    // IsCharging 의존 속성 추가
        {
            get { return (bool)GetValue(IsChargingProperty); }
            set { SetValue(IsChargingProperty, value); }
        }

        public static readonly DependencyProperty IsChargingProperty =
            DependencyProperty.Register("IsCharging", typeof(bool), typeof(Battery),
                new PropertyMetadata(false, OnIsChargingChanged));

        
        private static void OnIsChargingChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Battery battery = (Battery)d;
            bool isCharging = (bool)e.NewValue;

            if (isCharging)
                battery.StartChargingAnimation(); // => 타이머 시작
            else
                battery.StopChargingAnimation(); // => 타이머 정지
        }
        private void StartChargingAnimation()
        {
            chargeTimer.Start();
            blinkTimer.Start();
        }
        private void StopChargingAnimation()
        {
            chargeTimer.Stop();
            blinkTimer.Stop();
            energy_image.Visibility = Visibility.Collapsed;
        }

        private void UpdateBatteryBlocks(int level)
        {
            Rectangle[] Blocks = { Block1, Block2, Block3, Block4, Block5, Block6, Block7 };

            int blocksNum = Blocks.Length;
            double percentBlock = 100.0 / blocksNum; // ≈14.2857%

            for (int i = 0; i < blocksNum; i++)
            {
                double blockMax = (i + 1) * percentBlock; 

                if (level >= blockMax) 
                {
                    // 전체 BatteryLevel 기준 색상
                    if (level <= 33)
                        Blocks[i].Fill = new LinearGradientBrush(new GradientStopCollection
                     {
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FF360808"), 0),
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FFEE5555"), 0.5), // 0~33% RED
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FF360808"), 1)
                     },
                             new Point(0, 0),
                             new Point(0, 1));

                    else if (level <= 66)
                        Blocks[i].Fill = new LinearGradientBrush(new GradientStopCollection
                     {
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FF272105"), 0),
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FFF3E35A"), 0.5), // 34%~66% YELLOW
                         new GradientStop((Color)ColorConverter.ConvertFromString("#FF272105"), 1)
                     },
                               new Point(0, 0),
                               new Point(0, 1));

                    else
                        Blocks[i].Fill = new LinearGradientBrush(new GradientStopCollection
                        {
                            new GradientStop((Color)ColorConverter.ConvertFromString("#FF082608"), 0),
                            new GradientStop((Color)ColorConverter.ConvertFromString("#FF66CC66"), 0.5), // 67%~100% GREEN
                            new GradientStop((Color)ColorConverter.ConvertFromString("#FF082608"), 1)
                        },
                            new Point(0, 0),
                            new Point(0, 1)
                        );
                }
            }
            percent_label.Content = $"{level}%"; // 퍼센트 나타내는 라벨
        }

    }
}
