using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        double firstnum, secondnum, res;
        string operation;

        private void num7_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "7";
        } 

        private void num8_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "8";
        }

        private void num9_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "9";
        }

        private void num4_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "4";
        }

        private void num5_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "5";
        }

        private void num1_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "1";
        }

        private void num2_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "2";
        }

        private void div_Click(object sender, RoutedEventArgs e)
        {
            firstnum=Convert.ToDouble(textbox.Text);
            operation = "/";
            textbox.Clear();
        }

        private void sum_Click(object sender, RoutedEventArgs e)
        {
            firstnum= Convert.ToDouble(textbox.Text);
            operation = "+";
            textbox.Clear();
        }

        private void sub_Click(object sender, RoutedEventArgs e)
        {
            firstnum = Convert.ToDouble(textbox.Text);
            operation = "-";
            textbox.Clear();
        }

        private void in_Click(object sender, RoutedEventArgs e)
        {
            firstnum = Convert.ToDouble(textbox.Text);
            operation = "*";
            textbox.Clear();
        }

        private void equal_Click(object sender, RoutedEventArgs e)
        {
            secondnum=Convert.ToDouble(textbox.Text);

            switch(operation)
            {
                case "+":
                    res = firstnum + secondnum;
                    break;
                case "-":
                    res = firstnum - secondnum;
                    break;
                case "/":
                   if(secondnum != 0)
                    {
                        res = firstnum / secondnum;
                    }
                    else
                    {
                        MessageBox.Show("Cannot be divided by zero\r\n");
                        return;
                    }
                    break;
                case "*":
                    res = firstnum * secondnum;
                    break;


            }
            textbox.Text =res.ToString();

        }

        private void off_Click(object sender, RoutedEventArgs e)
        {
            textbox.Clear();
            firstnum = 0;
            secondnum = 0;
            res = 0;
        }

        private void del_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text = textbox.Text.Remove(textbox.Text.Length - 1);

        }

        private void num3_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "3";
        }

        private void zero_Click(object sender, RoutedEventArgs e)
        {
            textbox.Text += "0";
        }
    }
}