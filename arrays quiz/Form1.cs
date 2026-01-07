using System;

namespace arrays_quiz
{
    public partial class Form1 : Form
    {
        string[] pets = new string[3];
        int sum;
        int[] random = new int[10];
        public Form1()
        {
            InitializeComponent();
        }

        private void q01Button_Click(object sender, EventArgs e)
        {

            pets[0] = "dog";
            pets[1] = "cat";
            pets[2] = "mouse";
            for (int i = 0; i < 3; i++)
            {
                outputLabel.Text += $" {pets[i]}";
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void q02Button_Click(object sender, EventArgs e)
        {
            int num;
            try
            {
                pets[0] = "dog";
                pets[1] = "cat";
                pets[2] = "mouse";
                num = Convert.ToInt16(q02Textbox.Text);
                switch (num)
                {
                    case (1):
                        outputLabel.Text = pets[0];
                        break;
                    case (2):
                        outputLabel.Text = pets[1];
                        break;
                    case (3):
                        outputLabel.Text = pets[2];
                        break;
                }
            }
            catch { outputLabel.Text = "enter a number between 1 and 3"; }

        }

        private void q03Button_Click(object sender, EventArgs e)
        {
            int[] sumOdd = new int[100] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 84, 85, 86, 87, 88, 89, 90, 91, 92, 93, 94, 95, 96, 97, 98, 99, 100 };
            for (int i = 0; i < 100; i++)
            { //I can't figure this out so sum of all the numbers sorrys
                    sum += sumOdd[i];
                    outputLabel.Text = $"{sum} ";
            }
        }

        private void q04Button_Click(object sender, EventArgs e)
        {
            Random randgen = new Random();
            randgen.Next(1, 101);
            for (int i = 0; i < 10; i++)
            {
                random[i] = randgen.Next(1, 101);
                outputLabel.Text += $" {random[i]}";
            }
        }

        private void sortButton_Click(object sender, EventArgs e)
        {
            outputLabel.Text = " ";
            Array.Sort(random);
            for (int i = 0; i < 10; i++)
            {
                outputLabel.Text += $" {random[i]}";
            }
        }

        private void largestButton_Click(object sender, EventArgs e)
        {
            
            Array.Sort(random);
            outputLabel.Text = $"{random[9]}";

        }

        private void smallestButton_Click(object sender, EventArgs e)
        {
           
            Array.Sort(random);
            outputLabel.Text = $"{random[0]}";

        }
    }
}
