using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace InnerSpace
{
    public partial class TodoWindow : Window
    {
        public static string CurrentMood = "Calm";

        private Dictionary<string, List<string>> _quotes = new Dictionary<string, List<string>>
        {
            { "Joy", new List<string> { "保持这份热爱，奔赴山海！✨", "你的笑容是今天最好的礼物。", "趁着好心情，去攻克那个难关吧！" }},
            { "Calm", new List<string> { "心静如水，是最好的专注状态。", "平淡的日子里，也有闪光的瞬间。", "享受当下的宁静，积蓄力量。" }},
            { "Deep", new List<string> { "允许自己暂停，休息是为了更好地出发。", "抱抱自己，每一种情绪都有它的价值。", "暗夜里也有星星，你就是自己的光。" }}
        };

        private int _totalScore = 0;
        private DispatcherTimer _longPressTimer;
        private CheckBox? _currentPressingCheckBox;
        private CheckBox? _pendingDeleteCheckBox;
        private Random _random = new Random();

        public TodoWindow()
        {
            InitializeComponent();

            _longPressTimer = new DispatcherTimer();
            _longPressTimer.Interval = TimeSpan.FromMilliseconds(800);
            _longPressTimer.Tick += LongPress_Tick;

            // 初始化或恢复任务列表
            InitializeTaskList();

            // 计算分数
            CalculateTotalScore();

            // 显示语录
            ShowDailyQuote();
        }

        private void InitializeTaskList()
        {
            // 如果是第一次运行，添加默认任务
            if (GlobalData.TodayTasks.Count == 0)
            {
                AddNewGoalToData("背诵英语单词", 5, "Study");
                AddNewGoalToData("给植物浇水", 2, "Life");
            }
            // 刷新界面 UI
            RefreshUIList();
        }

        private void RefreshUIList()
        {
            panelStudy.Children.Clear();
            panelLife.Children.Clear();

            foreach (var item in GlobalData.TodayTasks)
            {
                CheckBox cb = new CheckBox();
                cb.Content = $"{item.Text} (权重:{item.Weight})";
                cb.Margin = new Thickness(0, 0, 0, 10);
                cb.Tag = item;
                cb.IsChecked = item.IsCompleted;

                cb.Checked += CheckBox_Checked;
                cb.Unchecked += CheckBox_Checked;
                cb.PreviewMouseLeftButtonDown += CheckBox_MouseDown;
                cb.PreviewMouseLeftButtonUp += CheckBox_MouseUp;
                cb.MouseLeave += CheckBox_MouseUp;

                item.CheckBoxRef = cb; // 重新绑定引用

                if (item.Type == "Study") panelStudy.Children.Add(cb);
                else panelLife.Children.Add(cb);
            }
        }

        private void AddNewGoalToData(string text, int weight, string type)
        {
            GoalItem newItem = new GoalItem
            {
                Text = text,
                Weight = weight,
                Type = type,
                IsCompleted = false
            };
            GlobalData.TodayTasks.Add(newItem);
        }

        private void ShowDailyQuote()
        {
            string state = CurrentMood;
            if (string.IsNullOrEmpty(state) || !_quotes.ContainsKey(state)) state = "Calm";
            var list = _quotes[state];
            txtMoodMessage.Text = list[_random.Next(list.Count)];
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            string text = txtGoalInput.Text.Trim();
            if (string.IsNullOrEmpty(text) || text == "在此输入你的小目标...")
            {
                MessageBox.Show("写点什么吧~");
                return;
            }
            int weight = (int)sliderWeight.Value;
            string type = comboType.SelectedIndex == 0 ? "Study" : "Life";

            AddNewGoalToData(text, weight, type);
            RefreshUIList(); // 简单粗暴全刷新，确保同步
            CalculateTotalScore();

            txtGoalInput.Text = "";
        }

        private void CheckBox_MouseDown(object sender, MouseButtonEventArgs e)
        {
            _currentPressingCheckBox = sender as CheckBox;
            _longPressTimer.Start();
        }

        private void CheckBox_MouseUp(object sender, MouseEventArgs e)
        {
            _longPressTimer.Stop();
            _currentPressingCheckBox = null;
        }

        private void LongPress_Tick(object? sender, EventArgs e)
        {
            _longPressTimer.Stop();
            if (_currentPressingCheckBox != null)
            {
                _pendingDeleteCheckBox = _currentPressingCheckBox;
                DeleteOverlay.Visibility = Visibility.Visible;
            }
        }

        private void btnConfirmDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_pendingDeleteCheckBox != null)
            {
                DeleteGoal(_pendingDeleteCheckBox);
                _pendingDeleteCheckBox = null;
            }
            DeleteOverlay.Visibility = Visibility.Collapsed;
        }

        private void btnCancelDelete_Click(object sender, RoutedEventArgs e)
        {
            _pendingDeleteCheckBox = null;
            DeleteOverlay.Visibility = Visibility.Collapsed;
        }

        private void DeleteGoal(CheckBox cb)
        {
            if (cb.Tag is GoalItem item)
            {
                GlobalData.TodayTasks.Remove(item);

                if (item.Type == "Study") panelStudy.Children.Remove(cb);
                else panelLife.Children.Remove(cb);

                CalculateTotalScore();
            }
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {
            CalculateTotalScore();
        }

        private void CalculateTotalScore()
        {
            double totalPossibleWeight = 0;
            double currentAchievedWeight = 0;

            foreach (var goal in GlobalData.TodayTasks)
            {
                totalPossibleWeight += goal.Weight;

                // 关键：同步 CheckBox 状态回数据模型
                if (goal.CheckBoxRef != null)
                {
                    bool isChecked = goal.CheckBoxRef.IsChecked == true;
                    goal.IsCompleted = isChecked;

                    if (isChecked)
                        currentAchievedWeight += goal.Weight;
                }
            }

            if (totalPossibleWeight == 0) _totalScore = 0;
            else
            {
                double percentage = (currentAchievedWeight / totalPossibleWeight) * 100;
                _totalScore = (int)Math.Round(percentage, MidpointRounding.AwayFromZero);
            }
            UpdateScoreUI();
        }

        private void UpdateScoreUI()
        {
            txtScore.Text = _totalScore.ToString();
            double maxWidth = 400;
            double currentWidth = (_totalScore / 100.0) * maxWidth;
            if (currentWidth < 0) currentWidth = 0;
            ScoreBar.Width = currentWidth;

            if (_totalScore >= 100) ScoreBar.Background = new SolidColorBrush(Color.FromRgb(16, 185, 129));
            else if (_totalScore >= 60) ScoreBar.Background = new SolidColorBrush(Color.FromRgb(99, 102, 241));
            else ScoreBar.Background = new SolidColorBrush(Color.FromRgb(239, 68, 68));

            // 更新全局总分
            GlobalData.UpdateTodayScore(_totalScore, GlobalData.TodayTasks);
        }

        private void sliderWeight_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (txtWeightDisplay != null) txtWeightDisplay.Text = $"权重: {(int)e.NewValue}分";
        }

        private void btnGoFocus_Click(object sender, RoutedEventArgs e)
        {
            FocusWindow focus = new FocusWindow();
            focus.Show();
            this.Close();
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            CalendarWindow calWin = new CalendarWindow();
            calWin.Owner = this;
            calWin.ShowDialog();
        }

        // ★★★ 新增：返回记录心情界面 ★★★
        private void btnReRecord_Click(object sender, RoutedEventArgs e)
        {
            // 打开心情窗口
            MoodWindow moodWin = new MoodWindow();
            moodWin.Show();
            // 关闭当前窗口 (放心，任务都在 GlobalData 里存着)
            this.Close();
        }

        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { }
        }
    }
}