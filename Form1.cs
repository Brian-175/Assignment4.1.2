//I didn't get around to it, but I wanted to make a method that handles the lastAction switch for me.
//Right now my plus button else statement would always add even if the last operation was a different operation.


namespace Assignment4._1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        int currentNumber = 0;
        int? secondNumber;
        Calculator calculator = new Calculator();
        int lastAction = 0;

        private void nineButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 9).ToString();

        }

        private void eightButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 8).ToString();
        }

        private void sevenButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 7).ToString();
        }

        private void sixButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 6).ToString();
        }

        private void fiveButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 5).ToString();
        }

        private void fourButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 4).ToString();
        }

        private void threeButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 3).ToString();
        }

        private void twoButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 2).ToString();
        }

        private void oneButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10 + 1).ToString();
        }

        private void zeroButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            entryField.Text = (currentNumber * 10).ToString();
        }

        private void plusButton_Click(object sender, EventArgs e)
        {
            currentNumber = Convert.ToInt32(entryField.Text);
            if (secondNumber == null)
            {
                secondNumber = currentNumber;
                currentNumber = 0;
                entryField.Text = currentNumber.ToString();
            }
            else
            {
                currentNumber = calculator.Add(currentNumber, (int)secondNumber);
                entryField.Text = currentNumber.ToString();
            }
            lastAction = 1;

        }

        private void equalButton_Click(object sender, EventArgs e)
        {
            switch (lastAction)
            {
                case 0:
                    break;
                case 1:
                    currentNumber = Convert.ToInt32(entryField.Text);
                    if (secondNumber == null)
                    {
                        secondNumber = currentNumber;
                        currentNumber = 0;
                        entryField.Text = currentNumber.ToString();
                    }
                    else
                    {
                        currentNumber = calculator.Add(currentNumber, (int)secondNumber);
                        entryField.Text = currentNumber.ToString();
                    }
                    break;

            }
        }

        private void clearButton_Click(object sender, EventArgs e)
        {
            secondNumber = null;
            currentNumber = 0;
            entryField.Text = currentNumber.ToString();
        }
    }
}
