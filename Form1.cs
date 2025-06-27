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
    public partial class CAA_UI: Form
    {
        ChatbotWorkerClass chatbotWorker = new ChatbotWorkerClass();
        private List<string> activityLog = new List<string>();
        

        public CAA_UI()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            chatbotWorker.HandleUserInput(tbInput, rtbOutput);
        }

        private void btnTasks_Click(object sender, EventArgs e)
        {
            ViewTasks viewTasksForm = new ViewTasks(chatbotWorker.GetTasks(), this);
            viewTasksForm.Show();
            this.Hide();
        }

        private void btnQuiz_Click(object sender, EventArgs e)
        {
            ActivityLogger.LogActivity("Quiz started.");
            QuizForm quizForm = new QuizForm();
            quizForm.Show();
            this.Hide();
            quizForm.FormClosed += (s, args) =>
            {
                this.Show();
            };
        }

        private void btnActivityLog_Click(object sender, EventArgs e)
        {
            ActivityLog activityLogForm = new ActivityLog();
            activityLogForm.Show();
            this.Hide();
            activityLogForm.FormClosed += (s, args) =>
            {
                this.Show();
            };
        }

        private void CAA_UI_Load(object sender, EventArgs e)
        {

        }
    }
}
