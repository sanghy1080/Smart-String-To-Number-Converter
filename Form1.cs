using SmartStringToNumberConverter.Parsers;

namespace Smart_String_To_Number_Converter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            try
            {
                string input = txtInput.Text;

                if (string.IsNullOrWhiteSpace(input))
                {
                    MessageBox.Show("Please enter text!");
                    return;
                }

                int result = 0;

                bool isRoman = true;

                foreach (char c in input.ToUpper())
                {
                    if ("IVXLCDM".Contains(c) == false)
                    {
                        isRoman = false;    
                        break;
                    }
                }

                if (isRoman)
                {
                    RomanParser romanParser =
                        new RomanParser();

                    result = romanParser.Parse(input);
                }
                else
                {
                    EnglishNumberParser englishParser =
                        new EnglishNumberParser();

                    result = englishParser.Parse(input);
                }

                lblResult.Text = result.ToString();

                lstHistory.Items.Add(input + " -> " + result);
            }
            catch
            {
                MessageBox.Show("Invalid input!");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();

            lblResult.Text = "0";

            txtInput.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}