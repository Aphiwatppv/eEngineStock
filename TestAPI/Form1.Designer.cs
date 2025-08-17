namespace TestAPI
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
            button1 = new Button();
            textBoxOpenH = new TextBox();
            textBoxOpen = new TextBox();
            textBoxOpenL = new TextBox();
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label2 = new Label();
            textBoxHighH = new TextBox();
            textBoxHighL = new TextBox();
            textBoxHigh = new TextBox();
            panel3 = new Panel();
            label3 = new Label();
            textBoxLowH = new TextBox();
            textBoxLowL = new TextBox();
            textBoxLow = new TextBox();
            panel4 = new Panel();
            label4 = new Label();
            textBoxCloseH = new TextBox();
            textBoxCloseL = new TextBox();
            textBoxClose = new TextBox();
            textBoxSym = new TextBox();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(27, 324);
            button1.Name = "button1";
            button1.Size = new Size(1070, 46);
            button1.TabIndex = 0;
            button1.Text = "Predict";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // textBoxOpenH
            // 
            textBoxOpenH.BackColor = Color.Teal;
            textBoxOpenH.ForeColor = Color.White;
            textBoxOpenH.Location = new Point(77, 49);
            textBoxOpenH.Name = "textBoxOpenH";
            textBoxOpenH.Size = new Size(100, 23);
            textBoxOpenH.TabIndex = 1;
            // 
            // textBoxOpen
            // 
            textBoxOpen.Location = new Point(77, 106);
            textBoxOpen.Name = "textBoxOpen";
            textBoxOpen.Size = new Size(100, 23);
            textBoxOpen.TabIndex = 2;
            // 
            // textBoxOpenL
            // 
            textBoxOpenL.BackColor = Color.FromArgb(255, 192, 128);
            textBoxOpenL.ForeColor = Color.White;
            textBoxOpenL.Location = new Point(77, 169);
            textBoxOpenL.Name = "textBoxOpenL";
            textBoxOpenL.Size = new Size(100, 23);
            textBoxOpenL.TabIndex = 3;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(textBoxOpenH);
            panel1.Controls.Add(textBoxOpenL);
            panel1.Controls.Add(textBoxOpen);
            panel1.Location = new Point(27, 62);
            panel1.Name = "panel1";
            panel1.Size = new Size(245, 239);
            panel1.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(90, 16);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 4;
            label1.Text = "Open Value";
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(textBoxHighH);
            panel2.Controls.Add(textBoxHighL);
            panel2.Controls.Add(textBoxHigh);
            panel2.Location = new Point(302, 62);
            panel2.Name = "panel2";
            panel2.Size = new Size(245, 239);
            panel2.TabIndex = 5;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(90, 16);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 4;
            label2.Text = "High Value";
            // 
            // textBoxHighH
            // 
            textBoxHighH.BackColor = Color.Teal;
            textBoxHighH.ForeColor = Color.White;
            textBoxHighH.Location = new Point(77, 49);
            textBoxHighH.Name = "textBoxHighH";
            textBoxHighH.Size = new Size(100, 23);
            textBoxHighH.TabIndex = 1;
            // 
            // textBoxHighL
            // 
            textBoxHighL.BackColor = Color.FromArgb(255, 192, 128);
            textBoxHighL.ForeColor = Color.White;
            textBoxHighL.Location = new Point(77, 169);
            textBoxHighL.Name = "textBoxHighL";
            textBoxHighL.Size = new Size(100, 23);
            textBoxHighL.TabIndex = 3;
            // 
            // textBoxHigh
            // 
            textBoxHigh.Location = new Point(77, 106);
            textBoxHigh.Name = "textBoxHigh";
            textBoxHigh.Size = new Size(100, 23);
            textBoxHigh.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Controls.Add(label3);
            panel3.Controls.Add(textBoxLowH);
            panel3.Controls.Add(textBoxLowL);
            panel3.Controls.Add(textBoxLow);
            panel3.Location = new Point(577, 62);
            panel3.Name = "panel3";
            panel3.Size = new Size(245, 239);
            panel3.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(90, 16);
            label3.Name = "label3";
            label3.Size = new Size(60, 15);
            label3.TabIndex = 4;
            label3.Text = "Low Value";
            // 
            // textBoxLowH
            // 
            textBoxLowH.BackColor = Color.Teal;
            textBoxLowH.ForeColor = Color.White;
            textBoxLowH.Location = new Point(77, 49);
            textBoxLowH.Name = "textBoxLowH";
            textBoxLowH.Size = new Size(100, 23);
            textBoxLowH.TabIndex = 1;
            // 
            // textBoxLowL
            // 
            textBoxLowL.BackColor = Color.FromArgb(255, 192, 128);
            textBoxLowL.ForeColor = Color.White;
            textBoxLowL.Location = new Point(77, 169);
            textBoxLowL.Name = "textBoxLowL";
            textBoxLowL.Size = new Size(100, 23);
            textBoxLowL.TabIndex = 3;
            // 
            // textBoxLow
            // 
            textBoxLow.Location = new Point(77, 106);
            textBoxLow.Name = "textBoxLow";
            textBoxLow.Size = new Size(100, 23);
            textBoxLow.TabIndex = 2;
            // 
            // panel4
            // 
            panel4.Controls.Add(label4);
            panel4.Controls.Add(textBoxCloseH);
            panel4.Controls.Add(textBoxCloseL);
            panel4.Controls.Add(textBoxClose);
            panel4.Location = new Point(852, 62);
            panel4.Name = "panel4";
            panel4.Size = new Size(245, 239);
            panel4.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(90, 16);
            label4.Name = "label4";
            label4.Size = new Size(67, 15);
            label4.TabIndex = 4;
            label4.Text = "Close Value";
            // 
            // textBoxCloseH
            // 
            textBoxCloseH.BackColor = Color.Teal;
            textBoxCloseH.ForeColor = Color.White;
            textBoxCloseH.Location = new Point(77, 49);
            textBoxCloseH.Name = "textBoxCloseH";
            textBoxCloseH.Size = new Size(100, 23);
            textBoxCloseH.TabIndex = 1;
            // 
            // textBoxCloseL
            // 
            textBoxCloseL.BackColor = Color.FromArgb(255, 192, 128);
            textBoxCloseL.ForeColor = Color.White;
            textBoxCloseL.Location = new Point(77, 169);
            textBoxCloseL.Name = "textBoxCloseL";
            textBoxCloseL.Size = new Size(100, 23);
            textBoxCloseL.TabIndex = 3;
            // 
            // textBoxClose
            // 
            textBoxClose.Location = new Point(77, 106);
            textBoxClose.Name = "textBoxClose";
            textBoxClose.Size = new Size(100, 23);
            textBoxClose.TabIndex = 2;
            // 
            // textBoxSym
            // 
            textBoxSym.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            textBoxSym.Location = new Point(121, 12);
            textBoxSym.Name = "textBoxSym";
            textBoxSym.Size = new Size(151, 34);
            textBoxSym.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(27, 26);
            label5.Name = "label5";
            label5.Size = new Size(88, 15);
            label5.TabIndex = 8;
            label5.Text = "Stock Symbol : ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 406);
            Controls.Add(label5);
            Controls.Add(textBoxSym);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(button1);
            Name = "Form1";
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox textBoxOpenH;
        private TextBox textBoxOpen;
        private TextBox textBoxOpenL;
        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label2;
        private TextBox textBoxHighH;
        private TextBox textBoxHighL;
        private TextBox textBoxHigh;
        private Panel panel3;
        private Label label3;
        private TextBox textBoxLowH;
        private TextBox textBoxLowL;
        private TextBox textBoxLow;
        private Panel panel4;
        private Label label4;
        private TextBox textBoxCloseH;
        private TextBox textBoxCloseL;
        private TextBox textBoxClose;
        private TextBox textBoxSym;
        private Label label5;
    }
}
