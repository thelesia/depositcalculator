namespace DepositCalculator
{
    partial class DepositCalculatorForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            depositDurationNumericUpDown = new NumericUpDown();
            interestPaymentMethodComboBox = new ComboBox();
            depositCalculatorDbContextBindingSource = new BindingSource(components);
            currencyComboBox = new ComboBox();
            depositAmountNumericUpDown = new NumericUpDown();
            durationLabel = new Label();
            expectedIncomeNumericUpDown = new NumericUpDown();
            expectedIncomeCurrencyLabel = new Label();
            label6 = new Label();
            interestRateNumericUpDown = new NumericUpDown();
            label7 = new Label();
            depositAmountCurrencyLabel = new Label();
            ((System.ComponentModel.ISupportInitialize)depositDurationNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)depositCalculatorDbContextBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)depositAmountNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)expectedIncomeNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)interestRateNumericUpDown).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F);
            label1.Location = new Point(12, 14);
            label1.Name = "label1";
            label1.Size = new Size(116, 20);
            label1.TabIndex = 0;
            label1.Text = "Deposit amount";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(12, 47);
            label2.Name = "label2";
            label2.Size = new Size(121, 20);
            label2.TabIndex = 1;
            label2.Text = "Deposit duration";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(12, 115);
            label3.Name = "label3";
            label3.Size = new Size(120, 20);
            label3.TabIndex = 2;
            label3.Text = "Deposit currency";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(12, 81);
            label4.Name = "label4";
            label4.Size = new Size(176, 20);
            label4.TabIndex = 3;
            label4.Text = "Interest payment method";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(12, 176);
            label5.Name = "label5";
            label5.Size = new Size(123, 20);
            label5.TabIndex = 4;
            label5.Text = "Expected income";
            // 
            // depositDurationNumericUpDown
            // 
            depositDurationNumericUpDown.Font = new Font("Segoe UI", 9F);
            depositDurationNumericUpDown.Location = new Point(228, 40);
            depositDurationNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            depositDurationNumericUpDown.Name = "depositDurationNumericUpDown";
            depositDurationNumericUpDown.Size = new Size(150, 27);
            depositDurationNumericUpDown.TabIndex = 2;
            depositDurationNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            depositDurationNumericUpDown.ValueChanged += depositDurationNumericUpDown_ValueChanged;
            // 
            // interestPaymentMethodComboBox
            // 
            interestPaymentMethodComboBox.Font = new Font("Segoe UI", 9F);
            interestPaymentMethodComboBox.FormattingEnabled = true;
            interestPaymentMethodComboBox.Location = new Point(229, 73);
            interestPaymentMethodComboBox.Name = "interestPaymentMethodComboBox";
            interestPaymentMethodComboBox.Size = new Size(150, 28);
            interestPaymentMethodComboBox.TabIndex = 3;
            interestPaymentMethodComboBox.SelectedIndexChanged += interestPaymentMethodComboBox_SelectedIndexChanged;
            // 
            // depositCalculatorDbContextBindingSource
            // 
            depositCalculatorDbContextBindingSource.DataSource = typeof(Infrastructure.Database.DepositCalculatorDbContext);
            // 
            // currencyComboBox
            // 
            currencyComboBox.Font = new Font("Segoe UI", 9F);
            currencyComboBox.FormattingEnabled = true;
            currencyComboBox.Location = new Point(229, 107);
            currencyComboBox.Name = "currencyComboBox";
            currencyComboBox.Size = new Size(150, 28);
            currencyComboBox.TabIndex = 4;
            currencyComboBox.SelectedIndexChanged += currencyComboBox_SelectedIndexChanged;
            // 
            // depositAmountNumericUpDown
            // 
            depositAmountNumericUpDown.DecimalPlaces = 2;
            depositAmountNumericUpDown.Font = new Font("Segoe UI", 9F);
            depositAmountNumericUpDown.Location = new Point(229, 7);
            depositAmountNumericUpDown.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            depositAmountNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            depositAmountNumericUpDown.Name = "depositAmountNumericUpDown";
            depositAmountNumericUpDown.Size = new Size(150, 27);
            depositAmountNumericUpDown.TabIndex = 1;
            depositAmountNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            depositAmountNumericUpDown.ValueChanged += depositAmountNumericUpDown_ValueChanged;
            // 
            // durationLabel
            // 
            durationLabel.AutoSize = true;
            durationLabel.Font = new Font("Segoe UI", 9F);
            durationLabel.Location = new Point(386, 47);
            durationLabel.Name = "durationLabel";
            durationLabel.Size = new Size(68, 20);
            durationLabel.TabIndex = 10;
            durationLabel.Text = "month(s)";
            // 
            // expectedIncomeNumericUpDown
            // 
            expectedIncomeNumericUpDown.DecimalPlaces = 2;
            expectedIncomeNumericUpDown.Enabled = false;
            expectedIncomeNumericUpDown.Font = new Font("Segoe UI", 9F);
            expectedIncomeNumericUpDown.Location = new Point(228, 174);
            expectedIncomeNumericUpDown.Maximum = new decimal(new int[] { -559939584, 902409669, 54, 0 });
            expectedIncomeNumericUpDown.Name = "expectedIncomeNumericUpDown";
            expectedIncomeNumericUpDown.Size = new Size(150, 27);
            expectedIncomeNumericUpDown.TabIndex = 11;
            // 
            // expectedIncomeCurrencyLabel
            // 
            expectedIncomeCurrencyLabel.AutoSize = true;
            expectedIncomeCurrencyLabel.Font = new Font("Segoe UI", 9F);
            expectedIncomeCurrencyLabel.Location = new Point(384, 181);
            expectedIncomeCurrencyLabel.Name = "expectedIncomeCurrencyLabel";
            expectedIncomeCurrencyLabel.Size = new Size(40, 20);
            expectedIncomeCurrencyLabel.TabIndex = 12;
            expectedIncomeCurrencyLabel.Text = "UAH";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(12, 148);
            label6.Name = "label6";
            label6.Size = new Size(88, 20);
            label6.TabIndex = 13;
            label6.Text = "Interest rate";
            // 
            // interestRateNumericUpDown
            // 
            interestRateNumericUpDown.Enabled = false;
            interestRateNumericUpDown.Location = new Point(228, 141);
            interestRateNumericUpDown.Name = "interestRateNumericUpDown";
            interestRateNumericUpDown.Size = new Size(150, 27);
            interestRateNumericUpDown.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(387, 148);
            label7.Name = "label7";
            label7.Size = new Size(21, 20);
            label7.TabIndex = 15;
            label7.Text = "%";
            // 
            // depositAmountCurrencyLabel
            // 
            depositAmountCurrencyLabel.AutoSize = true;
            depositAmountCurrencyLabel.Location = new Point(387, 14);
            depositAmountCurrencyLabel.Name = "depositAmountCurrencyLabel";
            depositAmountCurrencyLabel.Size = new Size(40, 20);
            depositAmountCurrencyLabel.TabIndex = 16;
            depositAmountCurrencyLabel.Text = "UAH";
            // 
            // DepositCalculatorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(533, 233);
            Controls.Add(depositAmountCurrencyLabel);
            Controls.Add(label7);
            Controls.Add(interestRateNumericUpDown);
            Controls.Add(label6);
            Controls.Add(expectedIncomeCurrencyLabel);
            Controls.Add(expectedIncomeNumericUpDown);
            Controls.Add(durationLabel);
            Controls.Add(depositAmountNumericUpDown);
            Controls.Add(currencyComboBox);
            Controls.Add(interestPaymentMethodComboBox);
            Controls.Add(depositDurationNumericUpDown);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "DepositCalculatorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = " Deposit Calculator";
            Load += DepositCalculatorForm_Load;
            ((System.ComponentModel.ISupportInitialize)depositDurationNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)depositCalculatorDbContextBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)depositAmountNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)expectedIncomeNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)interestRateNumericUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private NumericUpDown depositDurationNumericUpDown;
        private ComboBox interestPaymentMethodComboBox;
        private ComboBox currencyComboBox;
        private NumericUpDown depositAmountNumericUpDown;
        private Label durationLabel;
        private NumericUpDown expectedIncomeNumericUpDown;
        private Label expectedIncomeCurrencyLabel;
        private Label label6;
        private NumericUpDown interestRateNumericUpDown;
        private Label label7;
        private BindingSource depositCalculatorDbContextBindingSource;
        private Label depositAmountCurrencyLabel;
    }
}
