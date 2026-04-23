namespace Calculator
{
    public partial class Form1 : Form
    {
        // ── Calculator state ──────────────────────────────────────────
        private const string DefaultDisplay = "0";
        private const string DivisionByZeroResult = "Error";
        private const double PercentDivisor = 100.0;
        private const double SignFlip = -1.0;

        private double storedFirstNumber = 0;
        private string pendingOperator = "";
        private bool nextInputIsNewNumber = true;

        // Tracks whether the display is showing an error so further
        // input is blocked until the user clears it
        private bool calculatorIsInErrorState = false;

        public Form1()
        {
            InitializeComponent();
        }

        // ── Number input ──────────────────────────────────────────────
        private void ButtonNumber_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;

            string digitPressed = ((Button)sender).Text;
            AppendDigitToDisplay(digitPressed);
        }

        private void AppendDigitToDisplay(string digit)
        {
            if (nextInputIsNewNumber)
            {
                displayTextBox.Text = digit;
                nextInputIsNewNumber = false;
            }
            else
            {
                bool displayIsZero = displayTextBox.Text == DefaultDisplay;
                displayTextBox.Text = displayIsZero ? digit : displayTextBox.Text + digit;
            }
        }

        // ── Decimal input ─────────────────────────────────────────────
        private void ButtonDecimal_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;

            if (nextInputIsNewNumber)
            {
                displayTextBox.Text = "0.";
                nextInputIsNewNumber = false;
                return;
            }

            bool alreadyHasDecimal = displayTextBox.Text.Contains(".");
            if (!alreadyHasDecimal)
            {
                displayTextBox.Text += ".";
            }
        }

        // ── Operator input ────────────────────────────────────────────
        private void ButtonOperator_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;

            string operatorPressed = ((Button)sender).Text;
            ChainOrStartNewOperation(operatorPressed);
        }

        private void ChainOrStartNewOperation(string operatorSymbol)
        {
            // If the user hasn't typed a new number yet, just swap the operator
            // e.g. they pressed + then immediately pressed × — only × should apply
            if (nextInputIsNewNumber)
            {
                pendingOperator = operatorSymbol;
                UpdatePendingOperatorInHistory();
                return;
            }

            bool hasPendingOperation = !string.IsNullOrEmpty(pendingOperator);
            if (hasPendingOperation)
            {
                double secondNumber = ParseDisplayValue();
                double chainedResult = CalculateResult(storedFirstNumber, pendingOperator, secondNumber);

                if (double.IsNaN(chainedResult))
                {
                    EnterErrorState();
                    return;
                }

                storedFirstNumber = chainedResult;
                displayTextBox.Text = chainedResult.ToString("G10");
            }
            else
            {
                storedFirstNumber = ParseDisplayValue();
            }

            pendingOperator = operatorSymbol;
            nextInputIsNewNumber = true;

            AppendToExpressionHistory($"{storedFirstNumber} {pendingOperator}");
        }

        // Replaces the trailing pending operator hint without adding a new history entry,
        // since the user changed their mind before typing a second number
        private void UpdatePendingOperatorInHistory()
        {
            string historyWithoutLastOperator = expressionHistoryTextBox.Text
                .TrimEnd()
                .TrimEnd(pendingOperator.ToCharArray())
                .TrimEnd();

            expressionHistoryTextBox.Text = historyWithoutLastOperator + $" {pendingOperator}";

            ScrollHistoryToEnd();
        }

        // ── Equals ────────────────────────────────────────────────────
        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;
            if (NoPendingOperation()) return;

            double secondNumber = ParseDisplayValue();
            double calculationResult = CalculateResult(storedFirstNumber, pendingOperator, secondNumber);

            AppendToExpressionHistory($"{storedFirstNumber} {pendingOperator} {secondNumber} =");

            if (double.IsNaN(calculationResult))
            {
                EnterErrorState();
                return;
            }

            displayTextBox.Text = calculationResult.ToString("G10");

            // After equals, the result becomes the new first number so the user
            // can immediately chain another operation without pressing a digit first
            storedFirstNumber = calculationResult;
            pendingOperator = "";
            nextInputIsNewNumber = true;
        }

        private bool NoPendingOperation()
        {
            return string.IsNullOrEmpty(pendingOperator);
        }

        private double CalculateResult(double firstNumber, string operatorSymbol, double secondNumber)
        {
            return operatorSymbol switch
            {
                "+" => firstNumber + secondNumber,
                "−" => firstNumber - secondNumber,
                "×" => firstNumber * secondNumber,
                "÷" => CalculateDivision(firstNumber, secondNumber),
                _ => secondNumber
            };
        }

        private double CalculateDivision(double numerator, double denominator)
        {
            // Division by zero produces NaN, which the display treats as an error
            bool isDivisionByZero = denominator == 0;
            return isDivisionByZero ? double.NaN : numerator / denominator;
        }

        // ── Expression history ────────────────────────────────────────
        private void AppendToExpressionHistory(string newEntry)
        {
            bool historyIsEmpty = string.IsNullOrEmpty(expressionHistoryTextBox.Text);
            expressionHistoryTextBox.Text += historyIsEmpty ? newEntry : $"  {newEntry}";

            ScrollHistoryToEnd();
        }

        private void ScrollHistoryToEnd()
        {
            // Moving the caret to the end causes the TextBox to auto-scroll
            // so the most recent entry is always visible
            expressionHistoryTextBox.SelectionStart = expressionHistoryTextBox.Text.Length;
            expressionHistoryTextBox.SelectionLength = 0;
            expressionHistoryTextBox.ScrollToCaret();
        }

        private void ClearExpressionHistory()
        {
            expressionHistoryTextBox.Text = "";
        }

        // ── Error state ───────────────────────────────────────────────
        private void EnterErrorState()
        {
            displayTextBox.Text = DivisionByZeroResult;
            calculatorIsInErrorState = true;
            ClearExpressionHistory();
        }

        // ── Clear ─────────────────────────────────────────────────────
        private void ButtonClear_Click(object sender, EventArgs e)
        {
            ResetCalculatorToDefault();
        }

        private void ResetCalculatorToDefault()
        {
            displayTextBox.Text = DefaultDisplay;
            storedFirstNumber = 0;
            pendingOperator = "";
            nextInputIsNewNumber = true;
            calculatorIsInErrorState = false;
            ClearExpressionHistory();
        }

        // ── Sign toggle ───────────────────────────────────────────────
        private void ButtonToggleSign_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;
            FlipCurrentNumberSign();
        }

        private void FlipCurrentNumberSign()
        {
            double currentValue = ParseDisplayValue();
            displayTextBox.Text = (currentValue * SignFlip).ToString();
        }

        // ── Percent ───────────────────────────────────────────────────
        private void ButtonPercent_Click(object sender, EventArgs e)
        {
            if (calculatorIsInErrorState) return;
            ConvertCurrentNumberToPercent();
        }

        private void ConvertCurrentNumberToPercent()
        {
            double currentValue = ParseDisplayValue();
            displayTextBox.Text = (currentValue / PercentDivisor).ToString();
        }

        // ── Shared utility ────────────────────────────────────────────
        private double ParseDisplayValue()
        {
            return double.Parse(displayTextBox.Text);
        }
    }
}