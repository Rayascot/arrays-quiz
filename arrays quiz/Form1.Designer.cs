namespace arrays_quiz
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
            q01Button = new Button();
            q02Button = new Button();
            q04Button = new Button();
            q03Button = new Button();
            outputLabel = new Label();
            q02Textbox = new TextBox();
            sortButton = new Button();
            smallestButton = new Button();
            largestButton = new Button();
            SuspendLayout();
            // 
            // q01Button
            // 
            q01Button.Location = new Point(149, 66);
            q01Button.Name = "q01Button";
            q01Button.Size = new Size(94, 29);
            q01Button.TabIndex = 0;
            q01Button.Text = "button1";
            q01Button.UseVisualStyleBackColor = true;
            q01Button.Click += q01Button_Click;
            // 
            // q02Button
            // 
            q02Button.Location = new Point(539, 66);
            q02Button.Name = "q02Button";
            q02Button.Size = new Size(94, 29);
            q02Button.TabIndex = 1;
            q02Button.Text = "button2";
            q02Button.UseVisualStyleBackColor = true;
            q02Button.Click += q02Button_Click;
            // 
            // q04Button
            // 
            q04Button.Location = new Point(550, 179);
            q04Button.Name = "q04Button";
            q04Button.Size = new Size(94, 29);
            q04Button.TabIndex = 2;
            q04Button.Text = "q04";
            q04Button.UseVisualStyleBackColor = true;
            q04Button.Click += q04Button_Click;
            // 
            // q03Button
            // 
            q03Button.Location = new Point(165, 159);
            q03Button.Name = "q03Button";
            q03Button.Size = new Size(94, 29);
            q03Button.TabIndex = 3;
            q03Button.Text = "q03";
            q03Button.UseVisualStyleBackColor = true;
            q03Button.Click += q03Button_Click;
            // 
            // outputLabel
            // 
            outputLabel.BorderStyle = BorderStyle.FixedSingle;
            outputLabel.Location = new Point(53, 304);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(666, 120);
            outputLabel.TabIndex = 4;
            // 
            // q02Textbox
            // 
            q02Textbox.Location = new Point(519, 110);
            q02Textbox.Name = "q02Textbox";
            q02Textbox.Size = new Size(125, 27);
            q02Textbox.TabIndex = 5;
            // 
            // sortButton
            // 
            sortButton.Location = new Point(473, 214);
            sortButton.Name = "sortButton";
            sortButton.Size = new Size(94, 29);
            sortButton.TabIndex = 6;
            sortButton.Text = "sort";
            sortButton.UseVisualStyleBackColor = true;
            sortButton.Click += sortButton_Click;
            // 
            // smallestButton
            // 
            smallestButton.Location = new Point(646, 239);
            smallestButton.Name = "smallestButton";
            smallestButton.Size = new Size(94, 29);
            smallestButton.TabIndex = 7;
            smallestButton.Text = "small";
            smallestButton.UseVisualStyleBackColor = true;
            smallestButton.Click += smallestButton_Click;
            // 
            // largestButton
            // 
            largestButton.Location = new Point(538, 264);
            largestButton.Name = "largestButton";
            largestButton.Size = new Size(94, 29);
            largestButton.TabIndex = 8;
            largestButton.Text = "large";
            largestButton.UseVisualStyleBackColor = true;
            largestButton.Click += largestButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(largestButton);
            Controls.Add(smallestButton);
            Controls.Add(sortButton);
            Controls.Add(q02Textbox);
            Controls.Add(outputLabel);
            Controls.Add(q03Button);
            Controls.Add(q04Button);
            Controls.Add(q02Button);
            Controls.Add(q01Button);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button q01Button;
        private Button q02Button;
        private Button q04Button;
        private Button q03Button;
        private Label outputLabel;
        private TextBox q02Textbox;
        private Button sortButton;
        private Button smallestButton;
        private Button largestButton;
    }
}
