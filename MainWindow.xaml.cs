using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;

namespace CalculatorApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public ICommand ButtonCommand;
        public ICommand CECommand;
        public ICommand ClearCommand;
        public ICommand EqualsCommand;

        private string expression;

        public MainWindow()
        {
            InitializeComponent();
            ButtonCommand = new CalculatorCommand(OnButtonPress);
            ClearCommand = new CalculatorCommand(OnClear);
        }

        private void OnButtonPress(object obj)
        {
            expression += obj.ToString();
            Result.Text = expression;
        }

        private void OnClear(object obj)
        {
            expression = "";
            Result.Text = "";
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            string key = e.Key.ToString()[1].ToString();
            Result.Text += key;
        }

        private void Backspace_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}