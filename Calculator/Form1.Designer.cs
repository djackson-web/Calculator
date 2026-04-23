namespace Calculator
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            displayTextBox = new TextBox();
            expressionHistoryTextBox = new TextBox();

            buttonClear = new Button();
            buttonToggleSign = new Button();
            buttonPercent = new Button();
            buttonDivide = new Button();

            buttonSeven = new Button();
            buttonEight = new Button();
            buttonNine = new Button();
            buttonMultiply = new Button();

            buttonFour = new Button();
            buttonFive = new Button();
            buttonSix = new Button();
            buttonSubtract = new Button();

            buttonOne = new Button();
            buttonTwo = new Button();
            buttonThree = new Button();
            buttonAdd = new Button();

            buttonZero = new Button();
            buttonDecimal = new Button();
            buttonEquals = new Button();

            SuspendLayout();

            ConfigureDisplayTextBox();
            ConfigureExpressionHistoryTextBox();
            ConfigureAllButtons();
            WireUpAllButtonEvents();
            ConfigureForm();

            ResumeLayout(false);
            PerformLayout();
        }

        private void ConfigureDisplayTextBox()
        {
            displayTextBox.Location = new Point(LayoutLeft, LayoutTop);
            displayTextBox.Size = new Size(FormClientWidth - LayoutLeft * 2, DisplayHeight);
            displayTextBox.Font = new Font("Segoe UI", DisplayFontSize, FontStyle.Bold);
            displayTextBox.TextAlign = HorizontalAlignment.Right;
            displayTextBox.ReadOnly = true;
            displayTextBox.BackColor = Color.FromArgb(20, 20, 20);
            displayTextBox.ForeColor = Color.White;
            displayTextBox.BorderStyle = BorderStyle.FixedSingle;
            displayTextBox.Text = "0";
            displayTextBox.TabIndex = 0;
        }

        private void ConfigureExpressionHistoryTextBox()
        {
            expressionHistoryTextBox.Location = new Point(LayoutLeft, DisplayHeight + LayoutTop + LayoutGap);
            expressionHistoryTextBox.Size = new Size(FormClientWidth - LayoutLeft * 2, ExpressionLabelHeight);
            expressionHistoryTextBox.Font = new Font("Segoe UI", ExpressionFontSize);
            expressionHistoryTextBox.ForeColor = Color.Gray;
            expressionHistoryTextBox.TextAlign = HorizontalAlignment.Right;
            expressionHistoryTextBox.Text = "";
            expressionHistoryTextBox.TabIndex = 1;

            // Styled to look like a label but behaves like a scrollable text box
            expressionHistoryTextBox.ReadOnly = true;
            expressionHistoryTextBox.BorderStyle = BorderStyle.None;
            expressionHistoryTextBox.BackColor = Color.FromArgb(30, 30, 30);

            // Horizontal scrolling lets history grow beyond the visible width,
            // and ScrollToCaret() will always snap the view to the newest entry
            expressionHistoryTextBox.ScrollBars = ScrollBars.None;
            expressionHistoryTextBox.Multiline = false;
            expressionHistoryTextBox.TabStop = false;
        }

        private void ConfigureAllButtons()
        {
            // Row 0 — function buttons
            ConfigureButton(buttonClear, "C", column: 0, row: 0, ButtonColorFunction);
            ConfigureButton(buttonToggleSign, "±", column: 1, row: 0, ButtonColorFunction);
            ConfigureButton(buttonPercent, "%", column: 2, row: 0, ButtonColorFunction);
            ConfigureButton(buttonDivide, "÷", column: 3, row: 0, ButtonColorOperator);

            // Row 1
            ConfigureButton(buttonSeven, "7", column: 0, row: 1, ButtonColorNumber);
            ConfigureButton(buttonEight, "8", column: 1, row: 1, ButtonColorNumber);
            ConfigureButton(buttonNine, "9", column: 2, row: 1, ButtonColorNumber);
            ConfigureButton(buttonMultiply, "×", column: 3, row: 1, ButtonColorOperator);

            // Row 2
            ConfigureButton(buttonFour, "4", column: 0, row: 2, ButtonColorNumber);
            ConfigureButton(buttonFive, "5", column: 1, row: 2, ButtonColorNumber);
            ConfigureButton(buttonSix, "6", column: 2, row: 2, ButtonColorNumber);
            ConfigureButton(buttonSubtract, "−", column: 3, row: 2, ButtonColorOperator);

            // Row 3
            ConfigureButton(buttonOne, "1", column: 0, row: 3, ButtonColorNumber);
            ConfigureButton(buttonTwo, "2", column: 1, row: 3, ButtonColorNumber);
            ConfigureButton(buttonThree, "3", column: 2, row: 3, ButtonColorNumber);
            ConfigureButton(buttonAdd, "+", column: 3, row: 3, ButtonColorOperator);

            // Row 4 — zero spans two columns
            ConfigureWideButton(buttonZero, "0", row: 4, ButtonColorNumber);
            ConfigureButton(buttonDecimal, ".", column: 2, row: 4, ButtonColorNumber);
            ConfigureButton(buttonEquals, "=", column: 3, row: 4, ButtonColorOperator);
        }

        private void ConfigureButton(Button button, string label, int column, int row, Color backgroundColor)
        {
            int xPosition = LayoutLeft + column * (ButtonWidth + ButtonGap);
            int yPosition = ButtonGridTop + row * (ButtonHeight + ButtonGap);

            button.Location = new Point(xPosition, yPosition);
            button.Size = new Size(ButtonWidth, ButtonHeight);
            button.Text = label;
            button.Name = "button" + label;
            button.TabIndex = row * 4 + column + 2;

            ApplyButtonVisualStyle(button, backgroundColor);
        }

        // Zero spans two columns wide so it needs its own layout calculation
        private void ConfigureWideButton(Button button, string label, int row, Color backgroundColor)
        {
            int xPosition = LayoutLeft;
            int yPosition = ButtonGridTop + row * (ButtonHeight + ButtonGap);
            int wideButtonWidth = ButtonWidth * 2 + ButtonGap;

            button.Location = new Point(xPosition, yPosition);
            button.Size = new Size(wideButtonWidth, ButtonHeight);
            button.Text = label;
            button.Name = "button" + label;
            button.TabIndex = row * 4 + 2;

            ApplyButtonVisualStyle(button, backgroundColor);
        }

        private void ApplyButtonVisualStyle(Button button, Color backgroundColor)
        {
            button.Font = new Font("Segoe UI", ButtonFontSize, FontStyle.Bold);
            button.ForeColor = Color.White;
            button.BackColor = backgroundColor;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Cursor = Cursors.Hand;
        }

        private void WireUpAllButtonEvents()
        {
            buttonClear.Click += ButtonClear_Click;
            buttonToggleSign.Click += ButtonToggleSign_Click;
            buttonPercent.Click += ButtonPercent_Click;
            buttonEquals.Click += ButtonEquals_Click;

            buttonDivide.Click += ButtonOperator_Click;
            buttonMultiply.Click += ButtonOperator_Click;
            buttonSubtract.Click += ButtonOperator_Click;
            buttonAdd.Click += ButtonOperator_Click;

            buttonDecimal.Click += ButtonDecimal_Click;

            buttonZero.Click += ButtonNumber_Click;
            buttonOne.Click += ButtonNumber_Click;
            buttonTwo.Click += ButtonNumber_Click;
            buttonThree.Click += ButtonNumber_Click;
            buttonFour.Click += ButtonNumber_Click;
            buttonFive.Click += ButtonNumber_Click;
            buttonSix.Click += ButtonNumber_Click;
            buttonSeven.Click += ButtonNumber_Click;
            buttonEight.Click += ButtonNumber_Click;
            buttonNine.Click += ButtonNumber_Click;
        }

        private void ConfigureForm()
        {
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(FormClientWidth, FormClientHeight);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            BackColor = Color.FromArgb(30, 30, 30);
            Name = "Form1";
            Text = "Calculator";

            Controls.Add(displayTextBox);
            Controls.Add(expressionHistoryTextBox);
            Controls.Add(buttonClear);
            Controls.Add(buttonToggleSign);
            Controls.Add(buttonPercent);
            Controls.Add(buttonDivide);
            Controls.Add(buttonSeven);
            Controls.Add(buttonEight);
            Controls.Add(buttonNine);
            Controls.Add(buttonMultiply);
            Controls.Add(buttonFour);
            Controls.Add(buttonFive);
            Controls.Add(buttonSix);
            Controls.Add(buttonSubtract);
            Controls.Add(buttonOne);
            Controls.Add(buttonTwo);
            Controls.Add(buttonThree);
            Controls.Add(buttonAdd);
            Controls.Add(buttonZero);
            Controls.Add(buttonDecimal);
            Controls.Add(buttonEquals);
        }

        #endregion

        // ── Layout constants ──────────────────────────────────────────
        private const int FormClientWidth = 384;
        private const int FormClientHeight = 520;
        private const int LayoutLeft = 12;
        private const int LayoutTop = 12;
        private const int LayoutGap = 4;

        private const int DisplayHeight = 60;
        private const float DisplayFontSize = 22F;

        private const int ExpressionLabelHeight = 24;
        private const float ExpressionFontSize = 10F;

        private const int ButtonWidth = 82;
        private const int ButtonHeight = 72;
        private const int ButtonGap = 6;
        private const int ButtonGridTop = 108;
        private const float ButtonFontSize = 16F;

        // ── Button colour constants ───────────────────────────────────
        private static readonly Color ButtonColorNumber = Color.FromArgb(60, 60, 60);
        private static readonly Color ButtonColorOperator = Color.FromArgb(255, 149, 0);
        private static readonly Color ButtonColorFunction = Color.FromArgb(90, 90, 90);

        // ── Control declarations ──────────────────────────────────────
        private TextBox displayTextBox;
        private TextBox expressionHistoryTextBox;

        private Button buttonClear;
        private Button buttonToggleSign;
        private Button buttonPercent;
        private Button buttonDivide;
        private Button buttonSeven;
        private Button buttonEight;
        private Button buttonNine;
        private Button buttonMultiply;
        private Button buttonFour;
        private Button buttonFive;
        private Button buttonSix;
        private Button buttonSubtract;
        private Button buttonOne;
        private Button buttonTwo;
        private Button buttonThree;
        private Button buttonAdd;
        private Button buttonZero;
        private Button buttonDecimal;
        private Button buttonEquals;
    }
}