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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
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
            cmbOperation.Items.AddRange(new object[] { "+", "-" });
            cmbOperation.Location = new Point(12, 30);
            cmbOperation.Name = "cmbOperation";
            cmbOperation.Size = new Size(83, 29);
            cmbOperation.TabIndex = 3;
            cmbOperation.Text = "+";
            cmbOperation.SelectedIndexChanged += cmbOperation_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(232, 15);
            label1.Name = "label1";
            label1.Size = new Size(52, 21);
            label1.TabIndex = 4;
            label1.Text = "куб.м.";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(232, 50);
            label2.Name = "label2";
            label2.Size = new Size(52, 21);
            label2.TabIndex = 5;
            label2.Text = "куб.м.";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(232, 91);
            label3.Name = "label3";
            label3.Size = new Size(52, 21);
            label3.TabIndex = 6;
            label3.Text = "куб.м.";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(293, 141);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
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
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
