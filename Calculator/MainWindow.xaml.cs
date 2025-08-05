using System.Windows;

namespace Calculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string currentNum = string.Empty;
        int calculatednumInput = 0;

        int? calculationNum1 = null;
        int? calculationNum2 = null;


        public MainWindow()
        {
            InitializeComponent();
            calculatorVisual.Text = string.Empty;
        }

        private void One_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '1';
            calculatorVisual.Text += '1';
        }

        private void Two_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '2';
            calculatorVisual.Text += '2';
        }

        private void Three_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '3';
            calculatorVisual.Text += '3';
        }

        private void Four_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '4';
            calculatorVisual.Text += '4';
        }

        private void Five_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '5';
            calculatorVisual.Text += '5';
        }

        private void Six_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '6';
            calculatorVisual.Text += '6';
        }

        private void Seven_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '7';
            calculatorVisual.Text += '7';
        }

        private void Eight_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '8';
            calculatorVisual.Text += '8';
        }

        private void Nine_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '9';
            calculatorVisual.Text += '9';
        }

        private void Zero_Click(object sender, RoutedEventArgs e)
        {
            currentNum += '0';
            calculatorVisual.Text += '0';
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            calculatednumInput = Int32.Parse(currentNum.ToString());

            if (calculationNum1 == null)
            {
                calculationNum1 = calculatednumInput;
            }
            else
            {
                calculationNum2 = calculatednumInput;
            }

            currentNum = string.Empty;

            calculatorVisual.Text += " + ";
        }
    }
}