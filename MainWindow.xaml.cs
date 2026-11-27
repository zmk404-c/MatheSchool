using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace MatheSchool
{
    public partial class MainWindow : Window
    {
        static char fang1;
        static int fang2;
        static int fang3;
        static int ii = 1;
        static Random sui = new Random();
        private string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "日志.txt");
        public string suanshishengcheng()
        {
            string x = "";
            char[] fang = { '+', '-', '*', '/' };
            while (true)
            {
                int x1 = sui.Next(10);
                char x2 = fang[sui.Next(fang.Length)];
                int x3 = sui.Next(10);
                if (x2 == '/' && x3 == 0) continue;
                fang2 = x1;
                fang1 = x2;
                fang3 = x3;
                x = $"{x1}{x2}{x3}=?";
                WriteLog($"生成题目：{x}");
                return x;
            }
        }
        public int yanzhengjiegou(char a)
        {
            switch (a)
            {
                case '+': return fang2 + fang3;
                case '-': return fang2 - fang3;
                case '*': return fang2 * fang3;
                default: return fang2 / fang3;
            }
        }
        TextBlock suanshi = new TextBlock();
        public MainWindow()
        {
            InitializeComponent();
            WriteLog($"{DateTime.Now}");
            WriteLog("--------------------");
            suanshi.Text = suanshishengcheng();
            suanshi.FontSize = 24;
            suanshi.Foreground = Brushes.Black;
            suanshi.FontWeight = FontWeights.Bold;
            Grid.SetRow(suanshi, 2);
            suanshi.HorizontalAlignment = HorizontalAlignment.Center;
            suanshi.VerticalAlignment = VerticalAlignment.Top;
            suanshi.Margin = new Thickness(0, 20, 0, 0);
            mathe.Children.Add(suanshi);
        }
        private void wen_TextChanged(object sender, TextChangedEventArgs e)
        {
            yanzheng.IsEnabled = !string.IsNullOrWhiteSpace(wen.Text);
        }
        private void yanzhengdaan(object sender, RoutedEventArgs e)
        {
            string daan = wen.Text.Trim();
            if (int.TryParse(daan, out int jiegou))
            {
                if (jiegou == yanzhengjiegou(fang1))
                {
                    MessageBox.Show("答对了真厉害");
                    WriteLog($"第{ii}次回答对了 正确答案为{jiegou}");
                    suanshi.Text = suanshishengcheng();
                    wen.Clear();
                    ii = 1;  
                }
                else
                {
                    MessageBox.Show("打错了 再看看把");
                    WriteLog($"第{ii}次回答错误");
                    ii=ii+1;
                }
            }
            else
            {
                MessageBox.Show("输入格式有误 只能输入数字");
                WriteLog($"第{ii}次输入格式不对");
                ii++;
            }
        }
        private void WriteLog(string msg)
        {
            try
            {
                File.AppendAllText(logPath, $"{DateTime.Now:HH:mm:ss} | {msg}{Environment.NewLine}");
            }
            catch
            {
            }
        }
    }
}