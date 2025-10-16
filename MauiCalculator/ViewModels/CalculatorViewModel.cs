using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace MauiCalculator.ViewModels
{
    public class CalculatorViewModel : INotifyPropertyChanged
    {
        private string _displayText = "0";
        private string _currentExpression = "";
        private bool _isResultDisplayed = false;

        public event PropertyChangedEventHandler PropertyChanged;

        public string DisplayText
        {
            get => _displayText;
            set
            {
                if (_displayText != value)
                {
                    _displayText = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand AppendCommand { get; }
        public ICommand CalculateCommand { get; }
        public ICommand ClearCommand { get; }
        public ICommand BackspaceCommand { get; }
        public ICommand UnaryOperationCommand { get; }

        public CalculatorViewModel()
        {
            AppendCommand = new Command<string>(Append);
            CalculateCommand = new Command(Calculate);
            ClearCommand = new Command(ClearAll);
            BackspaceCommand = new Command(Backspace);
            UnaryOperationCommand = new Command<string>(PerformUnaryOperation);
        }

        private void Append(string value)
        {
            if (_isResultDisplayed)
            {
                if (!IsOperator(value))
                {
                    ClearAll();
                }
                _isResultDisplayed = false;
            }

            if (DisplayText == "0" && !IsOperator(value))
            {
                DisplayText = "";
            }

            if (value == "." && DisplayText.Contains(".")) return;

            DisplayText += value;
            _currentExpression += value;
        }

        private bool IsOperator(string value)
        {
            return value == "+" || value == "-" || value == "*" || value == "/";
        }


        private void Calculate()
        {
            try
            {
                var result = new DataTable().Compute(_currentExpression, null).ToString();

                if (double.IsInfinity(Convert.ToDouble(result)))
                {
                    DisplayText = "Sıfıra Bölme Hatası";
                }
                else
                {
                    DisplayText = result;
                }
            }
            catch
            {
                DisplayText = "Hatalı Giriş";
            }
            _currentExpression = DisplayText;
            _isResultDisplayed = true;
        }

        private void ClearAll()
        {
            DisplayText = "0";
            _currentExpression = "";
            _isResultDisplayed = false;
        }

        private void Backspace()
        {
            if (DisplayText.Length > 1)
            {
                DisplayText = DisplayText.Substring(0, DisplayText.Length - 1);
                _currentExpression = _currentExpression.Substring(0, _currentExpression.Length - 1);
            }
            else
            {
                DisplayText = "0";
                _currentExpression = "";
            }
        }

        private void PerformUnaryOperation(string operation)
        {
            try
            {
                double number = Convert.ToDouble(DisplayText);
                double result = 0;

                switch (operation)
                {
                    case "sqrt": // Karekök
                        result = Math.Sqrt(number);
                        break;
                    case "sqr": // Karesi
                        result = Math.Pow(number, 2);
                        break;
                    case "inverse": // Tersini alma (1/x)
                        if (number == 0)
                        {
                            DisplayText = "Sıfıra Bölme Hatası";
                            _isResultDisplayed = true;
                            return;
                        }
                        result = 1 / number;
                        break;
                    case "log": // Logaritma (10 tabanında)
                        if (number <= 0)
                        {
                            DisplayText = "Geçersiz Giriş";
                            _isResultDisplayed = true;
                            return;
                        }
                        result = Math.Log10(number);
                        break;
                    case "sin": // Sinüs
                        result = Math.Sin(Math.PI / 180 * number);
                        break;
                    case "tan": // Tanjant
                        if (number % 180 == 90)
                        {
                            DisplayText = "Geçersiz Giriş";
                            _isResultDisplayed = true;
                            return;
                        }
                        result = Math.Tan(Math.PI / 180 * number);
                        break;
                }

                DisplayText = result.ToString();
                _currentExpression = DisplayText;
                _isResultDisplayed = true;
            }
            catch
            {
                DisplayText = "Hata";
                _isResultDisplayed = true;
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
