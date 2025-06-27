using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CybersecurityAwarenessChatbot
{
    public partial class QuizForm: Form
    {
        private List<Question> questions;

        private int currentQuestionIndex = 0;

        private int score = 0;

        public QuizForm()
        {
            InitializeComponent();
        }

        private void QuizForm_Load(object sender, EventArgs e)
        {
            questions = new List<Question>
            {
                new Question
                {
                    question = "What is phishing?",
                    answers = new List<string>
                    {
                        "A technique used to increase website traffic",
                        "A form of social engineering where attackers try to trick you into revealing personal information",
                        "A secure way to communicate online",
                        "A method of encrypting passwords"
                    },
                    correctAnswerIndex = 1,
                    explanation = "Phishing is a form of social engineering where attackers trick individuals into revealing sensitive information by pretending to be trustworthy sources."
                },
                new Question
                {
                    question = "Using '123456' as your password is safe as long as you don’t share it.",
                    answers = new List<string> { "True", "False" },
                    correctAnswerIndex = 1,
                    explanation = "'123456' is one of the most commonly used and easily guessable passwords. It is highly insecure even if kept private."
                },
                new Question
                {
                    question = "What does the 'https://' at the beginning of a URL indicate?",
                    answers = new List<string>
                    {
                        "The site is unsafe",
                        "It is a social media website",
                        "It is a secure website using encryption",
                        "It is only accessible on mobile devices"
                    },
                    correctAnswerIndex = 2,
                    explanation = "‘https://’ indicates that the website uses SSL/TLS to encrypt data, making it more secure."
                },
                new Question
                {
                question = "Social engineering attacks manipulate people into giving away confidential information.",
                answers = new List<string> { "True", "False" },
                correctAnswerIndex = 0,
                explanation = "True – Social engineering relies on psychological manipulation to trick users into revealing confidential information."
                },
                new Question
                {
                    question = "Which of the following is the most secure password?",
                    answers = new List<string>
                    {
                        "mydog123",
                        "qwerty",
                        "P@ssw0rd!",
                        "9#Xv!2Lp@8Q"
                    },
                    correctAnswerIndex = 3,
                    explanation = "The strongest password is the one that is long, complex, and contains a mix of letters, numbers, and special characters."
                },
                new Question
                {
                    question = "Phishing emails often create a sense of urgency to trick users.",
                    answers = new List<string> { "True", "False" },
                    correctAnswerIndex = 0,
                    explanation = "Phishing emails frequently use urgent language to pressure victims into acting quickly without thinking."
                },
                new Question
                {
                    question = "What should you check before clicking a link in an email?",
                    answers = new List<string>
                    {
                        "Whether it has your name",
                        "If the link looks familiar",
                        "The sender's email address and the actual URL of the link",
                        "The font style of the link"
                    },
                    correctAnswerIndex = 2,
                    explanation = "Always verify the sender and hover over links to check if they lead to a legitimate website."
                },
                new Question
                {
                    question = "What is an example of a social engineering attack?",
                    answers = new List<string>
                    {
                        "Installing antivirus software",
                        "Using a VPN to browse the internet",
                        "A stranger calling you pretending to be tech support",
                        "Enabling two-factor authentication"
                    },
                    correctAnswerIndex = 2,
                    explanation = "A common social engineering tactic is impersonating trusted individuals to extract sensitive information."
                },
                new Question
                {
                    question = "Reusing the same password across multiple accounts is a good practice.",
                    answers = new List<string> { "True", "False" },
                    correctAnswerIndex = 1,
                    explanation = "Reusing passwords is dangerous. If one account is compromised, all others using the same password are at risk."
                },
                new Question
                {
                    question = "Which of the following is a safe online behavior?",
                    answers = new List<string>
                    {
                        "Clicking pop-ups that say you’ve won a prize",
                        "Downloading software from unknown websites",
                        "Ignoring software updates",
                        "Only downloading files from trusted sources"
                    },
                    correctAnswerIndex = 3,
                    explanation = "To stay safe online, only download files and programs from trusted and verified sources."
                }

            };

            loadQuestion();
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            btnSubmit.Enabled = false; // Disable the button to prevent multiple submissions
            int selectedAnswerIndex = -1;

            for (int i = 0; i < grpAnswers.Controls.Count; i++)
            {
                if (grpAnswers.Controls[i] is RadioButton rb && rb.Checked)
                {
                    selectedAnswerIndex = i;
                    break;
                }
            }

            if (selectedAnswerIndex == -1)
            {
                MessageBox.Show("Please select an answer.");
                btnSubmit.Enabled = true; // Re-enable the button if no answer is selected
                return;
            }

            var currentQuestion = questions[currentQuestionIndex];

            if (selectedAnswerIndex == currentQuestion.correctAnswerIndex)
            {
                score++;
                lblFeedback.Text = "✅ Correct! " + currentQuestion.explanation;
            }
            else
            {
                lblFeedback.Text = "❌ Incorrect. " + currentQuestion.explanation;
            }

            currentQuestionIndex++;

            await System.Threading.Tasks.Task.Delay(5000); // Wait for 5 seconds to show feedback before loading the next question

            if (currentQuestionIndex < questions.Count)
            {
                loadQuestion();
                btnSubmit.Enabled = true; // Re-enable the button for the next question
            }
            else
            {
                showFinalScore();
            }
        }

        private void loadQuestion()
        {
            lblFeedback.Text = "";

            var currentQuestion = questions[currentQuestionIndex];
            lblQuestion.Text = $"Question {currentQuestionIndex + 1}:{currentQuestion.question}";
            grpAnswers.Controls.Clear();

            for (int i = 0; i < currentQuestion.answers.Count; i++)
            {
                RadioButton rb = new RadioButton();
                rb.Text = currentQuestion.answers[i];
                rb.Location = new Point(10, 30 + (i * 30));
                rb.AutoSize = false;
                rb.Width = grpAnswers.Width-20;
                rb.Height = 30;
                rb.TextAlign = ContentAlignment.MiddleLeft;
                grpAnswers.Controls.Add(rb);
            }
        }

        private void showFinalScore()
        {
            ActivityLogger.LogActivity($"Quiz completed with a score of {score}/{questions.Count}.");
            string message;
            if (score > 6)
            {
                message = "Excellent job! You have a strong understanding of cybersecurity awareness.";
            }
            else
            {
                message = "Good effort! Carry on learning with me to stay safe online ;)";
            }
            MessageBox.Show($"Quiz completed! Your score: {score}/{questions.Count}\n{message}", "Quiz Result", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void lblQuestion_Click(object sender, EventArgs e)
        {

        }

        private void lblFeedback_Click(object sender, EventArgs e)
        {

        }
    }
}
// === References ===

//   Disclosure of AI Usage in my Assessment

//   Tool Used: ChatGPT
//   Sections: List<Question> questions
//   Purpose: I used ChatGPT to generate a list of cybersecurity awareness questions and answers.
//   Date Used: 26-06-2025
//   Link to chat:  https://chatgpt.com/share/685cff93-ff70-8011-b10d-86c7c9e8c811