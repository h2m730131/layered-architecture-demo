namespace WinFormsApp
{
    partial class BmiForm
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
            heightLabel = new System.Windows.Forms.Label();
            weightLabel = new System.Windows.Forms.Label();
            resultLabel = new System.Windows.Forms.Label();
            heightTextBox = new System.Windows.Forms.TextBox();
            weightTextBox = new System.Windows.Forms.TextBox();
            resultTextBox = new System.Windows.Forms.TextBox();
            calculateButton = new System.Windows.Forms.Button();
            clearButton = new System.Windows.Forms.Button();
            historyButton = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // heightLabel
            // 
            heightLabel.Location = new System.Drawing.Point(50, 50);
            heightLabel.Name = "heightLabel";
            heightLabel.Size = new System.Drawing.Size(100, 23);
            heightLabel.TabIndex = 0;
            heightLabel.Text = "Height (cm)";
            // 
            // weightLabel
            // 
            weightLabel.Location = new System.Drawing.Point(50, 100);
            weightLabel.Name = "weightLabel";
            weightLabel.Size = new System.Drawing.Size(100, 23);
            weightLabel.TabIndex = 1;
            weightLabel.Text = "Weight (kg)";
            // 
            // resultLabel
            // 
            resultLabel.Location = new System.Drawing.Point(50, 150);
            resultLabel.Name = "resultLabel";
            resultLabel.Size = new System.Drawing.Size(100, 23);
            resultLabel.TabIndex = 2;
            resultLabel.Text = "Result";
            // 
            // heightTextBox
            // 
            heightTextBox.Location = new System.Drawing.Point(156, 47);
            heightTextBox.Name = "heightTextBox";
            heightTextBox.Size = new System.Drawing.Size(100, 23);
            heightTextBox.TabIndex = 0;
            // 
            // weightTextBox
            // 
            weightTextBox.Location = new System.Drawing.Point(156, 97);
            weightTextBox.Name = "weightTextBox";
            weightTextBox.Size = new System.Drawing.Size(100, 23);
            weightTextBox.TabIndex = 1;
            // 
            // resultTextBox
            // 
            resultTextBox.Location = new System.Drawing.Point(156, 147);
            resultTextBox.Name = "resultTextBox";
            resultTextBox.ReadOnly = true;
            resultTextBox.Size = new System.Drawing.Size(100, 23);
            resultTextBox.TabIndex = 2;
            // 
            // calculateButton
            // 
            calculateButton.Location = new System.Drawing.Point(332, 29);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new System.Drawing.Size(75, 44);
            calculateButton.TabIndex = 3;
            calculateButton.Text = "Calculate";
            calculateButton.Click += calculateButton_Click;
            // 
            // clearButton
            // 
            clearButton.Location = new System.Drawing.Point(332, 79);
            clearButton.Name = "clearButton";
            clearButton.Size = new System.Drawing.Size(75, 44);
            clearButton.TabIndex = 4;
            clearButton.Text = "Clear";
            clearButton.Click += clearButton_Click;
            // 
            // historyButton
            // 
            historyButton.Location = new System.Drawing.Point(332, 166);
            historyButton.Name = "historyButton";
            historyButton.Size = new System.Drawing.Size(75, 44);
            historyButton.TabIndex = 5;
            historyButton.Text = "Show History";
            historyButton.Click += historyButton_Click;
            // 
            // BmiForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(450, 240);
            Controls.Add(heightLabel);
            Controls.Add(weightLabel);
            Controls.Add(resultLabel);
            Controls.Add(heightTextBox);
            Controls.Add(weightTextBox);
            Controls.Add(resultTextBox);
            Controls.Add(calculateButton);
            Controls.Add(clearButton);
            Controls.Add(historyButton);
            Name = "BmiForm";
            Text = "BMI Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        public System.Windows.Forms.Label heightLabel;
        public System.Windows.Forms.Label weightLabel;
        public System.Windows.Forms.Label resultLabel;
        public System.Windows.Forms.TextBox heightTextBox;
        public System.Windows.Forms.TextBox weightTextBox;
        public System.Windows.Forms.TextBox resultTextBox;
        public System.Windows.Forms.Button calculateButton;
        public System.Windows.Forms.Button clearButton;
        public System.Windows.Forms.Button historyButton;
        #endregion
    }
}
