using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Globalization;

namespace InnerSpace
{
    public partial class CalendarWindow : Window
    {
        public CalendarWindow()
        {
            InitializeComponent();
            MainCalendar.DisplayDate = DateTime.Today;
        }

        private void MainCalendar_SelectedDatesChanged(object sender, SelectionChangedEventArgs e)
        {
            if (MainCalendar.SelectedDate.HasValue)
            {
                DateTime date = MainCalendar.SelectedDate.Value;
                var record = GlobalData.History.FirstOrDefault(x => x.Date.Date == date.Date);

                if (record != null)
                {
                    DailyDetailWindow detailWin = new DailyDetailWindow(record);
                    detailWin.Owner = this;
                    detailWin.ShowDialog();
                }
                else
                {
                    MessageBox.Show("那天好像没有留下记录哦。", "InnerSpace");
                }
                MainCalendar.SelectedDate = null;
            }
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => this.Close();
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { try { DragMove(); } catch { } }
    }

    // === 新增：日期转换器 ===
    // 检查这个日期在 GlobalData.History 里是否存在，存在则返回 Visible，否则 Collapsed
    public class DateToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime date)
            {
                bool hasRecord = GlobalData.History.Any(x => x.Date.Date == date.Date);
                return hasRecord ? Visibility.Visible : Visibility.Collapsed;
            }
            return Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}