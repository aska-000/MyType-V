namespace WinFormsApp4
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
            txtFirst = new TextBox();
            txtSecond = new TextBox();
            txtResult = new TextBox();
            cmbOperation = new ComboBox();
            cmbFirstType = new ComboBox();
            cmbSecondType = new ComboBox();
            cmbResultType = new ComboBox();
            txtResultBul = new TextBox();
            SuspendLayout();
            // 
            // txtFirst
            // 
            txtFirst.Location = new Point(101, 12);
            txtFirst.Name = "txtFirst";
            txtFirst.Size = new Size(125, 29);
            txtFirst.TabIndex = 0;
            txtFirst.TextChanged += txtFirst_TextChanged;
            // 
            // txtSecond
            // 
            txtSecond.Location = new Point(101, 47);
            txtSecond.Name = "txtSecond";
            txtSecond.Size = new Size(125, 29);
            txtSecond.TabIndex = 1;
            txtSecond.TextChanged += txtSecond_TextChanged;
            // 
            // txtResult
            // 
            txtResult.Location = new Point(12, 88);
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(214, 29);
            txtResult.TabIndex = 2;
            // 
            // cmbOperation
            // 
            cmbOperation.FormattingEnabled = true;
            cmbOperation.Items.AddRange(new object[] { "+", "-", "*", ">", "<", "==", "!=" });
            cmbOperation.Location = new Point(12, 30);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(83, 29);
            cmbOperation.TabIndex = 3;
            cmbOperation.Text = "+";
            cmbOperation.SelectedIndexChanged += cmbOperation_SelectedIndexChanged;
            // 
            // cmbFirstType
            // 
            cmbFirstType.FormattingEnabled = true;
            cmbFirstType.Location = new Point(232, 12);
            cmbFirstType.Name = "cmbFirstType";
            cmbFirstType.Size = new Size(67, 29);
            cmbFirstType.TabIndex = 4;
            cmbFirstType.SelectedIndexChanged += cmbFirstType_SelectedIndexChanged;
            // 
            // cmbSecondType
            // 
            cmbSecondType.FormattingEnabled = true;
            cmbSecondType.Location = new Point(232, 47);
            cmbSecondType.Name = "cmbSecondType";
            cmbSecondType.Size = new Size(67, 29);
            cmbSecondType.TabIndex = 5;
            cmbSecondType.SelectedIndexChanged += cmbSecondType_SelectedIndexChanged;
            // 
            // cmbResultType
            // 
            cmbResultType.FormattingEnabled = true;
            cmbResultType.Location = new Point(232, 88);
            cmbResultType.Name = "cmbResultType";
            cmbResultType.Size = new Size(67, 29);
            cmbResultType.TabIndex = 6;
            cmbResultType.SelectedIndexChanged += cmbResultType_SelectedIndexChanged;
            // 
            // txtResultBul
            // 
            txtResultBul.Location = new Point(12, 123);
            txtResultBul.Name = "txtResultBul";
            txtResultBul.Size = new Size(287, 29);
            txtResultBul.TabIndex = 7;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(311, 161);
            Controls.Add(txtResultBul);
            Controls.Add(cmbResultType);
            Controls.Add(cmbSecondType);
            Controls.Add(cmbFirstType);
            Controls.Add(cmbOperation);
            Controls.Add(txtResult);
            Controls.Add(txtSecond);
            Controls.Add(txtFirst);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtFirst;
        private TextBox txtSecond;
        private TextBox txtResult;
        private ComboBox cmbOperation;
        private ComboBox cmbFirstType;
        private ComboBox cmbSecondType;
        private ComboBox cmbResultType;
        private TextBox txtResultBul;
    }
}
