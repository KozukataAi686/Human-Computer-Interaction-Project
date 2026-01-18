using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace InnerSpace
{
    public partial class FocusWindow : Window
    {
        private DispatcherTimer _timer;
        private TimeSpan _currentTime;
        private int[] _presets = { 25, 45, 60, 10 }; // 预设时间选项 (分钟)
        private int _presetIndex = 0; // 当前选的是第几个预设
        private bool _isRunning = false;

        // 动画故事板
        private Storyboard _animRing1 = null!;
        private Storyboard _animRing2 = null!;
        private Storyboard _animRing3 = null!;

        public FocusWindow()
        {
            InitializeComponent();

            // 1. 初始化时间 (默认25分钟)
            UpdatePresetTime();

            // 2. 初始化计时器
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;

            // 3. 初始化并启动动画 (默认慢速空转)
            InitializeAnimations();
            StartIdleAnimation();
        }

        // 初始化三个圈的旋转动画
        private void InitializeAnimations()
        {
            _animRing1 = CreateRotateAnimation(Ring1, 60, false); // 外圈：60秒一圈，顺时针
            _animRing2 = CreateRotateAnimation(Ring2, 40, true);  // 中圈：40秒一圈，逆时针
            _animRing3 = CreateRotateAnimation(Ring3, 20, false); // 内圈：20秒一圈，顺时针
        }

        // 创建旋转动画辅助方法
        private Storyboard CreateRotateAnimation(UIElement target, double durationSeconds, bool isReverse)
        {
            DoubleAnimation da = new DoubleAnimation
            {
                From = 0,
                To = isReverse ? -360 : 360,
                Duration = new Duration(TimeSpan.FromSeconds(durationSeconds)),
                RepeatBehavior = RepeatBehavior.Forever
            };

            Storyboard sb = new Storyboard();
            sb.Children.Add(da);

            // 绑定到 RotateTransform.Angle
            Storyboard.SetTarget(da, target);
            Storyboard.SetTargetProperty(da, new PropertyPath("(UIElement.RenderTransform).(RotateTransform.Angle)"));

            return sb;
        }

        // 待机状态：动画很慢，仅仅是为了好看
        private void StartIdleAnimation()
        {
            _animRing1.SetSpeedRatio(0.2); // 很慢
            _animRing2.SetSpeedRatio(0.2);
            _animRing3.SetSpeedRatio(0.2);

            _animRing1.Begin();
            _animRing2.Begin();
            _animRing3.Begin();
        }

        // 专注状态：动画加速，有紧迫感
        private void StartFocusAnimation()
        {
            _animRing1.SetSpeedRatio(1.0); // 正常速度
            _animRing2.SetSpeedRatio(1.0);
            _animRing3.SetSpeedRatio(1.0);
        }

        // 暂停状态：动画停止
        private void PauseAnimation()
        {
            _animRing1.Pause();
            _animRing2.Pause();
            _animRing3.Pause();
        }

        // 恢复动画
        private void ResumeAnimation()
        {
            _animRing1.Resume();
            _animRing2.Resume();
            _animRing3.Resume();
        }

        // 计时器逻辑
        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (_currentTime.TotalSeconds > 0)
            {
                _currentTime = _currentTime.Add(TimeSpan.FromSeconds(-1));
                lblTime.Text = _currentTime.ToString(@"mm\:ss");
            }
            else
            {
                // 时间到
                StopTimer();
                lblTime.Text = "完成";
                lblStatus.Text = "专注达成！";
                MessageBox.Show("恭喜你完成了这次专注！休息一下吧。", "InnerSpace");
            }
        }

        // 切换时间按钮
        private void btnChangeTime_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                MessageBox.Show("请先暂停专注，再修改时间哦。");
                return;
            }

            // 循环切换下一个预设
            _presetIndex++;
            if (_presetIndex >= _presets.Length) _presetIndex = 0;

            UpdatePresetTime();
        }

        private void UpdatePresetTime()
        {
            int minutes = _presets[_presetIndex];
            _currentTime = TimeSpan.FromMinutes(minutes);
            lblTime.Text = $"{minutes:00}:00";
            lblStatus.Text = $"{minutes} 分钟专注";
        }

        // 开始/暂停按钮
        private void btnToggle_Click(object sender, RoutedEventArgs e)
        {
            if (_isRunning)
            {
                StopTimer();
            }
            else
            {
                StartTimer();
            }
        }

        private void StartTimer()
        {
            _isRunning = true;
            _timer.Start();
            StartFocusAnimation(); // 动画加速

            // 改变按钮图标
            if (btnToggle.Template.FindName("icon", btnToggle) is System.Windows.Controls.TextBlock icon)
            {
                icon.Text = "❚❚"; // 暂停图标
                icon.Margin = new Thickness(0);
            }
            lblStatus.Text = "Focusing...";
            lblTime.Foreground = new SolidColorBrush(Colors.White); // 亮白色
        }

        private void StopTimer()
        {
            _isRunning = false;
            _timer.Stop();
            PauseAnimation(); // 动画暂停 (或者你可以调用 StartIdleAnimation 让它慢下来)

            if (btnToggle.Template.FindName("icon", btnToggle) is System.Windows.Controls.TextBlock icon)
            {
                icon.Text = "▶"; // 播放图标
                icon.Margin = new Thickness(5, 0, 0, 0);
            }
            lblStatus.Text = "已暂停";
            lblTime.Foreground = new SolidColorBrush(Color.FromRgb(148, 163, 184)); // 变暗淡一点
        }

        // 退出/返回按钮
        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            // 1. 如果计时器正在运行，先确认是否要放弃
            if (_isRunning)
            {
                var result = MessageBox.Show("正在专注中，确定要放弃吗？", "确认退出", MessageBoxButton.YesNo);
                if (result == MessageBoxResult.No) return;
            }

            // 2. 实例化并打开主界面 (TodoWindow)
            TodoWindow todoWin = new TodoWindow();
            todoWin.Show();

            // 3. 关闭当前的专注窗口
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { }
        }
    }
}