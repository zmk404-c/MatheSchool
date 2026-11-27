using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MatheSchool
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        static char fang1;    //后续判断正确用到的变量
        static int fang2;
        static int fang3;
        static Random sui = new Random();    //创建一个随机数对象
        //一个生成随机算式的函数

        //第一次重构：让代码更加精炼 删除了不必要的变量命名
        public string suanshishengcheng()
        {
             
            //注意！ 以下全部随机皆为伪随机
            string x="";    //这个是算式的返回值
            char [] fang = { '+','-','*','/'};    //创建一个符号库
            //写一个while循环 防止出现无法计算的式子
            while (true)
            {
                int x1 = sui.Next(10);    //创建算式的第一个数
                fang2 = x1;    //上传到公共区域
                char x2 = fang[sui.Next(fang.Length)];    //随机抽取一个符号
                fang1 = x2;    //上传到公共变量区域
                int x3 = sui.Next(10);    //创建算式的第二个数
                fang3 = x3;    //上传到公共区域
                x = $"{x1}{x2}{x3}=?";    //组合算式
                if (x3 != 0 && x2 != '/')
                {
                     
                    return x;   //返回结果
                }
            }
            
        }

        //写一个判断正误的函数
        public int yanzhengjiegou(char a)
        {
            switch (a)
            {
                case '+':
                    return fang2 + fang3;
                case '-':
                    return fang2 - fang3;
                case '*':
                    return fang2 * fang3;
                default:
                    return fang2 / fang3;
            }
        }

        //定义一个算式标签
        TextBlock suanshi = new TextBlock();

        public MainWindow()
        {
            InitializeComponent();

            //将算式添加到指定的位置
            //TextBlock suanshi = new TextBlock();

            //设置属性
            suanshi.Text = suanshishengcheng();
            suanshi.FontSize = 24;
            suanshi.Foreground = Brushes.Black;
            suanshi.FontWeight = FontWeights.Bold;
             

            //指定坐标
            Grid.SetRow(suanshi, 2);

            suanshi.HorizontalAlignment=HorizontalAlignment.Center;
            suanshi.VerticalAlignment = VerticalAlignment.Top;

            suanshi.Margin = new Thickness(0, 20, 0, 0);

            //添加到应该的位置
            mathe.Children.Add(suanshi);
        }

        private void wen_TextChanged(object sender, TextChangedEventArgs e)
        {
            //监听用户是否输入 
            if (string.IsNullOrWhiteSpace(wen.Text))
            {
                yanzheng.IsEnabled = false  ;    //禁止点击
            }
            else
            {
                yanzheng.IsEnabled = true ; //允许点击
            }
        }
        private void yanzhengdaan(object sender, RoutedEventArgs e)
        {
            //获取结果
            string daan = wen.Text.Trim();

            //转换为整数
            if(int.TryParse(daan,out int jiegou))
            {
                if (jiegou == yanzhengjiegou(fang1))
                {
                    MessageBox.Show("答对了真厉害");
                    //重新生成一个算式并添加
                    suanshi.Text = suanshishengcheng();
                  
                    //清空对话框
                    wen.Clear();
                }
                else
                {
                    MessageBox.Show("打错了 再看看把");
                }
            }
            // 转化失败 打回 
            else
            {
                MessageBox.Show("输入格式有误 只能输入数字");
            }
        }
    }
}
