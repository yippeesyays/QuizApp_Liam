namespace QuizApp_Liam
{
    public partial class MainPage : ContentPage
    {
        string answer1 = "yes";
        string answer2 = "yes";
        string answer3 = "yes";
        string answer4 = "yes";
        string answer5 = "yes";
        string answer6 = "yes";
        string answer7 = "yes";
        string answer8 = "yes";
        string answer9 = "yes";
        string Yess = "answer10";

        int Correct = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object sender, EventArgs e)
        {

        }

        private void PressMee_Clicked(object sender, EventArgs e)
        {
            string text1 = question1.Text.ToString();
            if (string.Equals(text1, answer1, StringComparison.OrdinalIgnoreCase))
            {
                Correct += 1;
            }
        }
    }

}
