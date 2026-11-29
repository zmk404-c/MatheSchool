using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace MatheSchool
{
    public partial class MainWindow : Window
    {
        //定义一些验证变量
        static char fang1;
        static decimal fang2;
        static decimal fang3;
        static decimal ii = 1;
        static Random sui = new Random();
        //初始化日志文件
        private string logPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "日志.txt");
        //验证随机生成算式的可计算性
        public int yanzhengsuanshi(char a,decimal b,decimal c)
        {
            int X ;
            try    //遇事不决加错误处理 我也不知道为啥报错只好这样
            {
                //几个if屎
                string x = $"{b / c}";
                if (a == '/')
                {
                    if (int.TryParse(x, out int num)) return 0;
                    else return 1;
                }
                else return 0;
            }
            catch
            {
                return 1;
            }
        }
        //随机生成算式
        public string suanshishengcheng()
        {
            string x = "";
            char[] fang = { '+', '-', '*', '/' };
            while (true)
            {
                decimal x1 = sui.Next(10);
                char x2 = fang[sui.Next(fang.Length)];
                decimal x3 = sui.Next(10);
                if ( yanzhengsuanshi(x2,x1,x3)==1 ) continue;
                fang2 = x1;
                fang1 = x2;
                fang3 = x3;
                x = $"{x1}{x2}{x3}=?";
                WriteLog($"生成题目：{x}");
                return x;
            }
        }
        //用于验证算式的方法
        public decimal yanzhengjiegou(char a)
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
        //主进程主要用于日志的写入和第一个算式的生成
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
        //这段是ai帮我重构的 我也不知道啥意思 大概是输入框为空的时候按钮的状态设置为不能点
        private void wen_TextChanged(object sender, TextChangedEventArgs e)
        {
            yanzheng.IsEnabled = !string.IsNullOrWhiteSpace(wen.Text);
        }
        //按钮点击的时候触发这个函数 用于验证输入框的内容正确
        private void yanzhengdaan(object sender, RoutedEventArgs e)
        {
            string daan = wen.Text.Trim();
            if (decimal.TryParse(daan, out decimal jiegou))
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
        //ai写的 我也不太清楚啥意思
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