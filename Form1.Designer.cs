namespace Smart_String_To_Number_Converter
{
    partial class Form1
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
            lblTitle = new Label();
            lblInput = new Label();
            txtInput = new TextBox();
            btnConvert = new Button();
            btnClear = new Button();
            btnExit = new Button();
            lblResultTitle = new Label();
            lblResult = new Label();
            lblHistory = new Label();
            lstHistory = new ListBox();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(180, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(464, 41);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "SMART NUMBER INTERPRETER";
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInput.ForeColor = Color.White;
            lblInput.Location = new Point(23, 89);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(90, 23);
            lblInput.TabIndex = 1;
            lblInput.Text = "Enter Text";
            // 
            // txtInput
            // 
            txtInput.BackColor = Color.FromArgb(50, 50, 50);
            txtInput.BorderStyle = BorderStyle.FixedSingle;
            txtInput.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            txtInput.ForeColor = Color.White;
            txtInput.Location = new Point(23, 125);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(384, 34);
            txtInput.TabIndex = 2;
            // 
            // btnConvert
            // 
            btnConvert.BackColor = Color.DeepSkyBlue;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(12, 187);
            btnConvert.Name = "btnConvert";
            btnConvert.Size = new Size(113, 35);
            btnConvert.TabIndex = 3;
            btnConvert.Text = "Convert";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.Gray;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(154, 187);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(113, 35);
            btnClear.TabIndex = 4;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.IndianRed;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.ForeColor = Color.White;
            btnExit.Location = new Point(294, 187);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(113, 35);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultTitle.ForeColor = Color.White;
            lblResultTitle.Location = new Point(23, 261);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(65, 25);
            lblResultTitle.TabIndex = 6;
            lblResultTitle.Text = "Result";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResult.ForeColor = Color.Lime;
            lblResult.Location = new Point(23, 299);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(40, 46);
            lblResult.TabIndex = 7;
            lblResult.Text = "0";
            // 
            // lblHistory
            // 
            lblHistory.AutoSize = true;
            lblHistory.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHistory.ForeColor = Color.White;
            lblHistory.Location = new Point(23, 367);
            lblHistory.Name = "lblHistory";
            lblHistory.Size = new Size(75, 25);
            lblHistory.TabIndex = 8;
            lblHistory.Text = "History";
            // 
            // lstHistory
            // 
            lstHistory.BackColor = Color.FromArgb(45, 45, 45);
            lstHistory.BorderStyle = BorderStyle.FixedSingle;
            lstHistory.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lstHistory.ForeColor = Color.White;
            lstHistory.FormattingEnabled = true;
            lstHistory.Location = new Point(23, 412);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(463, 117);
            lstHistory.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(30, 30, 30);
            ClientSize = new Size(782, 553);
            Controls.Add(lstHistory);
            Controls.Add(lblHistory);
            Controls.Add(lblResult);
            Controls.Add(lblResultTitle);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnConvert);
            Controls.Add(txtInput);
            Controls.Add(lblInput);
            Controls.Add(lblTitle);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart Number Interpreter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblInput;
        private TextBox txtInput;
        private Button btnConvert;
        private Button btnClear;
        private Button btnExit;
        private Label lblResultTitle;
        private Label lblResult;
        private Label lblHistory;
        private ListBox lstHistory;
    }
}
