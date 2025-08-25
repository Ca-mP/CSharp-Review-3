namespace CalculateLetterGrade
{
    public partial class frmCalculateGrade : Form
    {
        public frmCalculateGrade()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            decimal numbergrade = Convert.ToDecimal(txtNumberGrade.Text);
            string letterGrade = "";

            if (numbergrade >= 88)
            {
                letterGrade = "A";
            }
            else if (numbergrade >= 80 && numbergrade <= 87)
            {
                letterGrade = "B";
            }
            else if (numbergrade >= 68 && numbergrade <= 79)
            {
                letterGrade = "C";
            }
            else if (numbergrade >= 60 && numbergrade <= 67)
            {
                letterGrade = "D";
            }
            else
            {
                letterGrade = "F";
            }

            txtLetterGrade.Text = letterGrade;

            txtNumberGrade.Focus();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}