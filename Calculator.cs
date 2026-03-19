using System;
using System.Collections.Generic;

namespace CalculadoraApp
{
    /// <summary>
    /// Classe responsável por realizar operações matemáticas
    /// Utilizada como backend/lógica da calculadora
    /// </summary>
    public class Calculator
    {
        private double _currentValue = 0;
        private double _previousValue = 0;
        private string _operation = "";
        private bool _shouldResetDisplay = false;
        private const int MaxDecimalPlaces = 8;

        /// <summary>
        /// Obtém o valor atual da calculadora
        /// </summary>
        public double CurrentValue
        {
            get { return _currentValue; }
            set { _currentValue = value; }
        }

        /// <summary>
        /// Adiciona um número ao valor atual
        /// </summary>
        public void AddNumber(double number)
        {
            if (_shouldResetDisplay)
            {
                _currentValue = number;
                _shouldResetDisplay = false;
            }
            else
            {
                _currentValue = _currentValue * 10 + number;
            }
        }

        /// <summary>
        /// Adiciona um ponto decimal
        /// </summary>
        public void AddDecimal()
        {
            if (_shouldResetDisplay)
            {
                _currentValue = 0.0;
                _shouldResetDisplay = false;
            }
            
            // Verifica se já existe ponto decimal
            if (Math.Floor(_currentValue) == _currentValue)
            {
                _currentValue = _currentValue + 0.1; // Placeholder para decimal
            }
        }

        /// <summary>
        /// Define a operação a ser realizada
        /// </summary>
        public void SetOperation(string operation)
        {
            if (_operation != "" && !_shouldResetDisplay)
            {
                Calculate();
            }

            _previousValue = _currentValue;
            _operation = operation;
            _shouldResetDisplay = true;
        }

        /// <summary>
        /// Realiza o cálculo baseado na operação atual
        /// </summary>
        public void Calculate()
        {
            if (string.IsNullOrEmpty(_operation))
                return;

            double result = 0;

            try
            {
                switch (_operation)
                {
                    case "+":
                        result = Add(_previousValue, _currentValue);
                        break;
                    case "-":
                        result = Subtract(_previousValue, _currentValue);
                        break;
                    case "*":
                        result = Multiply(_previousValue, _currentValue);
                        break;
                    case "/":
                        result = Divide(_previousValue, _currentValue);
                        break;
                    default:
                        result = _currentValue;
                        break;
                }

                _currentValue = Math.Round(result, MaxDecimalPlaces);
                _operation = "";
                _shouldResetDisplay = true;
            }
            catch (DivideByZeroException ex)
            {
                throw new InvalidOperationException("Erro: Divisão por zero não permitida!", ex);
            }
        }

        /// <summary>
        /// Limpa a calculadora
        /// </summary>
        public void Clear()
        {
            _currentValue = 0;
            _previousValue = 0;
            _operation = "";
            _shouldResetDisplay = false;
        }

        /// <summary>
        /// Remove o último dígito
        /// </summary>
        public void DeleteLastDigit()
        {
            if (_shouldResetDisplay)
                return;

            string currentStr = _currentValue.ToString();
            if (currentStr.Length > 1)
            {
                currentStr = currentStr.Substring(0, currentStr.Length - 1);
                _currentValue = double.Parse(currentStr);
            }
            else
            {
                _currentValue = 0;
            }
        }

        /// <summary>
        /// Aplica porcentagem ao valor atual
        /// </summary>
        public void ApplyPercent()
        {
            _currentValue = _currentValue / 100;
            _shouldResetDisplay = true;
        }

        /// <summary>
        /// Inverte o sinal do valor (positivo/negativo)
        /// </summary>
        public void ToggleSign()
        {
            _currentValue = _currentValue * -1;
        }

        /// <summary>
        /// Calcula a raiz quadrada do valor atual
        /// </summary>
        public void SquareRoot()
        {
            if (_currentValue < 0)
                throw new InvalidOperationException("Erro: Não é possível calcular raiz quadrada de número negativo!");
            
            _currentValue = Math.Sqrt(_currentValue);
            _shouldResetDisplay = true;
        }

        // Operações matemáticas básicas
        private double Add(double a, double b) => a + b;
        private double Subtract(double a, double b) => a - b;
        private double Multiply(double a, double b) => a * b;
        private double Divide(double a, double b)
        {
            if (b == 0)
                throw new DivideByZeroException("Divisor não pode ser zero!");
            return a / b;
        }

        /// <summary>
        /// Retorna uma representação em string do valor atual
        /// </summary>
        public override string ToString()
        {
            if (_currentValue.ToString().Length > 15)
            {
                return _currentValue.ToString("E8");
            }
            return _currentValue.ToString();
        }
    }

    /// <summary>
    /// Classe para gerenciar histórico de operações
    /// </summary>
    public class CalculationHistory
    {
        private List<string> _history = new List<string>();
        private const int MaxHistorySize = 50;

        /// <summary>
        /// Adiciona uma operação ao histórico
        /// </summary>
        public void AddToHistory(string operation)
        {
            _history.Add($"[{DateTime.Now:HH:mm:ss}] {operation}");
            
            if (_history.Count > MaxHistorySize)
            {
                _history.RemoveAt(0);
            }
        }

        /// <summary>
        /// Retorna todo o histórico
        /// </summary>
        public List<string> GetHistory()
        {
            return new List<string>(_history);
        }

        /// <summary>
        /// Limpa o histórico
        /// </summary>
        public void ClearHistory()
        {
            _history.Clear();
        }

        /// <summary>
        /// Retorna o último item do histórico
        /// </summary>
        public string GetLastOperation()
        {
            if (_history.Count > 0)
                return _history[_history.Count - 1];
            return string.Empty;
        }
    }
}
