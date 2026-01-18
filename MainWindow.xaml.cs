using System;
using System.Windows;
using System.Windows.Input;
// 不需要 Oracle 引用了

namespace InnerSpace
{
    public partial class MainWindow : Window
    {
        // 全局静态变量：用于显示名字
        public static string CurrentUserId = "";
        public static string CurrentUserName = "";

        public MainWindow()
        {
            InitializeComponent();

            // 程序启动时，自动设置日期
            string currentDate = DateTime.Now.ToString("yyyy年M月d日 dddd");
            txtDate.Text = currentDate + " · 探索云端之美";
        }

        // 登录按钮逻辑 (演示版 - 无数据库)
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string id = txtEmail.Text.Trim();
            string password = txtPwd.Password;

            // 1. 检查是否为空
            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("请先输入您的账号和密码哦~", "温馨提示");
                return;
            }

            // 2. 硬编码验证 (直接写死账号密码)
            if (id == "23330149" && password == "123456")
            {
                // 登录成功，设置演示用的用户名
                CurrentUserId = id;
                CurrentUserName = "猪咪"; // 这里可以直接设置你想显示的名字

                // 跳转到心情主窗口
                MoodWindow moodWin = new MoodWindow();
                moodWin.Show();

                // 关闭当前登录窗口
                this.Close();
            }
            else
            {
                // 登录失败
                MessageBox.Show("账号或密码不正确。\n\n演示账号：23330149\n演示密码：123456", "登录失败");
                txtPwd.Password = "";
            }
        }

        // 关闭按钮逻辑
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("确定要退出 InnerSpace 吗？", "退出", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Application.Current.Shutdown();
            }
        }

        // 注册点击逻辑
        private void btnRegister_Click(object sender, MouseButtonEventArgs e)
        {
            RegisterWindow regWin = new RegisterWindow();
            regWin.Owner = this;
            regWin.ShowDialog();
        }

        // 窗口拖动逻辑
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { }
        }
    }
}