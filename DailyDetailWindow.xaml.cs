using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace InnerSpace
{
    public partial class DailyDetailWindow : Window
    {
        public DailyDetailWindow(DailyRecord record)
        {
            InitializeComponent();

            if (record != null)
            {
                txtDateTitle.Text = record.Date.ToString("MMM dd, yyyy").ToUpper();
                txtTotalScore.Text = record.TotalScore.ToString();

                // 强制刷新列表
                TasksList.ItemsSource = null;
                TasksList.ItemsSource = record.Tasks;

                DrawChart(record);
            }
        }

        private void DrawChart(DailyRecord record)
        {
            // 清空画布
            ChartCanvas.Children.Clear();
            MoodPolyline.Points.Clear();

            // 如果没有数据，直接退出
            if (record == null || record.MoodHistory == null || record.MoodHistory.Count == 0)
                return;

            // 画布总尺寸 (根据 XAML 里的定义)
            double totalW = 340;
            double totalH = 150;

            // === 核心修复：定义安全绘图区域 ===
            // 左右留出 20px，上下留出 15px，防止圆点被边缘切掉
            double padX = 20;
            double padY = 25;

            // 计算实际可用的绘图宽高度
            double safeW = totalW - (2 * padX);
            double safeH = totalH - (2 * padY);

            var points = record.MoodHistory.OrderBy(x => x.Time).ToList();
            PointCollection pc = new PointCollection();

            // === 场景1：只有一个点 ===
            if (points.Count == 1)
            {
                var p = points[0];
                // Y轴计算：paddingTop + (1 - value)*safeHeight
                double y = padY + (1.0 - p.Value / 100.0) * safeH;

                // 画一条横穿整个安全区域的直线
                pc.Add(new Point(padX, y));
                pc.Add(new Point(totalW - padX, y));

                // 画中间的大圆点
                DrawDot(totalW / 2, y);

                // 添加辅助虚线 (Visual Guide)
                ChartCanvas.Children.Add(MoodPolyline);
            }
            // === 场景2：多个点 (自动缩放适配) ===
            else
            {
                double startTime = points.First().Time.Ticks;
                double endTime = points.Last().Time.Ticks;
                double duration = endTime - startTime;
                if (duration == 0) duration = 1;

                foreach (var p in points)
                {
                    // X轴映射：padX + (时间进度 * 安全宽度)
                    // 这样最左边的点会在 padX 处，最右边的点会在 TotalW - padX 处
                    double x = padX - 10 + ((p.Time.Ticks - startTime) / duration) * safeW;

                    // Y轴映射：padY + (数值倒数 * 安全高度)
                    double y = padY + (1.0 - p.Value / 100.0) * safeH;

                    pc.Add(new Point(x, y));
                    DrawDot(x, y);
                }

                // 将计算好的路径赋值给折线
                MoodPolyline.Points = pc;
                // 别忘了把折线加回画布（如果被Clear掉的话，虽然XAML里有，但为了保险）
                if (!ChartCanvas.Children.Contains(MoodPolyline))
                {
                    ChartCanvas.Children.Add(MoodPolyline);
                }
            }
        }

        private void DrawDot(double x, double y)
        {
            // 绘制小圆点
            Ellipse dot = new Ellipse
            {
                Width = 8,
                Height = 8,
                Fill = new SolidColorBrush(Color.FromRgb(99, 102, 241)), // Indigo
                Stroke = Brushes.White, // 加个白边让点更清晰
                StrokeThickness = 1
            };

            // 居中校正：坐标减去半径
            Canvas.SetLeft(dot, x - 4);
            Canvas.SetTop(dot, y - 4);

            // 设置 ZIndex 确保点在线上面
            Panel.SetZIndex(dot, 10);

            ChartCanvas.Children.Add(dot);
        }

        private void btnClose_Click(object sender, RoutedEventArgs e) => this.Close();
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) { try { DragMove(); } catch { } }
    }

    // 转换器
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool b && b)
                return new SolidColorBrush(Color.FromRgb(16, 185, 129)); // Green
            return new SolidColorBrush(Color.FromRgb(203, 213, 225));   // Gray
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }

    public class BoolToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => (bool)value ? "DONE" : "TODO";
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
    }
}