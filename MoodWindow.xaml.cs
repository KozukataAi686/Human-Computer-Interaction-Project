using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Input;
using System.Threading.Tasks;
using Color = System.Windows.Media.Color;

namespace InnerSpace
{
    public partial class MoodWindow : Window
    {
        private string _currentMoodState = "Calm";

        public MoodWindow()
        {
            InitializeComponent();
            txtDate.Text = DateTime.Now.ToString("MMMM dd, yyyy").ToUpper();
            UpdateUI(50);
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void MoodSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateUI(e.NewValue);
        }

        private void UpdateUI(double value)
        {
            Color newColor;
            Color glowColor;
            string newState = "";

            if (value > 66)
            {
                newState = "Joy";
                newColor = InterpolateColor(Color.FromRgb(224, 242, 254), Color.FromRgb(254, 243, 199), (value - 66) / 34.0);
                glowColor = Color.FromRgb(253, 186, 116);
                SetText("光芒万丈", "此刻的你，如阳光般温暖而耀眼", "☀️");
            }
            else if (value > 33)
            {
                newState = "Calm";
                newColor = InterpolateColor(Color.FromRgb(232, 232, 255), Color.FromRgb(224, 242, 254), (value - 33) / 33.0);
                glowColor = Color.FromRgb(147, 197, 253);
                SetText("平静如水", "此刻，让内心随云朵静静漂浮", "☁️");
            }
            else
            {
                newState = "Deep";
                newColor = InterpolateColor(Color.FromRgb(203, 213, 225), Color.FromRgb(232, 232, 255), value / 33.0);
                glowColor = Color.FromRgb(167, 139, 250);
                SetText("深沉时刻", "拥抱内心的夜晚，这也是一种力量", "🌙");
            }

            _currentMoodState = newState;

            if (BgBrush != null) AnimateBrushColor(BgBrush, newColor);
            if (Glow2 != null) Glow2.Fill = new SolidColorBrush(glowColor);
        }

        private void SetText(string title, string desc, string icon)
        {
            if (lblTitle == null) return;
            lblTitle.Text = title;
            lblDesc.Text = desc;
            lblIcon.Text = icon;
        }

        private Color InterpolateColor(Color c1, Color c2, double factor)
        {
            byte r = (byte)(c1.R + (c2.R - c1.R) * factor);
            byte g = (byte)(c1.G + (c2.G - c1.G) * factor);
            byte b = (byte)(c1.B + (c2.B - c1.B) * factor);
            return Color.FromRgb(r, g, b);
        }

        private void AnimateBrushColor(SolidColorBrush brush, Color newColor)
        {
            ColorAnimation animation = new ColorAnimation
            {
                To = newColor,
                Duration = TimeSpan.FromMilliseconds(200)
            };
            brush.BeginAnimation(SolidColorBrush.ColorProperty, animation);
        }

        // 记录并保存数据
        private async void btnRecord_Click(object sender, RoutedEventArgs e)
        {
            if (SuccessOverlay != null) SuccessOverlay.Visibility = Visibility.Visible;

            // 保存到全局数据
            GlobalData.AddMood(MoodSlider.Value, _currentMoodState);
            TodoWindow.CurrentMood = _currentMoodState;

            await Task.Delay(1500);

            TodoWindow todoWin = new TodoWindow();
            todoWin.Show();
            this.Close();
        }

        // 跳过，不保存
        private void btnSkip_Click(object sender, RoutedEventArgs e)
        {
            TodoWindow todoWin = new TodoWindow();
            todoWin.Show();
            this.Close();
        }
    }
}