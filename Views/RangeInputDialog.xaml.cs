using System.Windows;

namespace RegEx.Views
{
    public partial class RangeInputDialog : Window
    {
        public int Min { get; private set; }
        public int Max { get; private set; }

        public RangeInputDialog(int defaultMin = 0, int defaultMax = 5)
        {
            InitializeComponent();
            txtMin.Text = defaultMin.ToString();
            txtMax.Text = defaultMax.ToString();
            txtMin.Focus();
        }

        private void BtnOk_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMin.Text, out int min) && int.TryParse(txtMax.Text, out int max) && min >= 0 && max >= min)
            {
                Min = min;
                Max = max;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid input. Ensure that Min >= 0 and Max >= Min.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
