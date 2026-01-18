using System.Windows;
using System.Windows.Input;
// 不需要 Oracle 引用了

namespace InnerSpace
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        // 确认注册按钮 (演示版 - 模拟注册)
        private void btnConfirmRegister_Click(object sender, RoutedEventArgs e)
        {
            // 1. 基础校验
            if (string.IsNullOrWhiteSpace(txtRegId.Text) || string.IsNullOrWhiteSpace(txtRegPwd.Password))
            {
                MessageBox.Show("请把信息填写完整哦。", "提示");
                return;
            }
            if (txtRegPwd.Password != txtRegConfirm.Password)
            {
                MessageBox.Show("两次输入的密码不一致。", "提示");
                return;
            }

            // 2. 模拟注册成功
            // 因为没有数据库，我们就不存了，直接提示成功
            MessageBox.Show($"欢迎加入 InnerSpace，{txtRegName.Text}！\n\n(演示模式：注册已模拟完成)\n请使用演示账号 23330149 登录。", "注册成功");

            this.Close();
        }

        // 返回登录
        private void btnBack_Click(object sender, MouseButtonEventArgs e)
        {
            this.Close();
        }

        // 允许拖动窗口
        private void Window_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            try { DragMove(); } catch { }
        }
    }
}