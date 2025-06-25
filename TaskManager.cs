using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CybersecurityAwarenessChatbot
{
    class TaskManager
    {
        public bool waitingForReminder = false;
        public string tempTitle = "";
        public string tempDescription = "";
        public List<Task> tasksRef;
        public RichTextBox rtbRef;

        public TaskManager()
        {

        }

        public void addTask(string message, List<Task> tasks, Dictionary<string, string> cybersecTasks, RichTextBox rtbOutput, TextBox tbInput)
        {
            bool taskFound = false;

            // Checks if the message contains any of the keys in the cybersecTasks dictionary.
            foreach (var task in cybersecTasks)
            {
                // If the message contains the task key, it adds the task to the Task List and displays a success message.
                if (message.IndexOf(task.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    taskFound = true;
                    string title = task.Key;
                    string description = task.Value;

                    var reminderFeedback =
                        MessageBox.Show($"🤖:  Would you like to add a reminder for the task '{title}'?",
                            "Add Reminder",
                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (reminderFeedback == DialogResult.Yes)
                    {
                        rtbOutput.AppendText(
                            $"🤖:  Please enter the date for the reminder for the task '{title}' (format: YYYY-MM-DD):\n");

                        tempTitle = title;
                        tempDescription = description;
                        tasksRef = tasks;
                        rtbRef = rtbOutput;
                        waitingForReminder = true;
                    }
                    else
                    {
                        tasks.Add(new Task(title, description));
                        rtbOutput.AppendText($"🤖:  Task '{title}' with description '{description}' has been added to your Task List without a reminder.\n");
                    }
                    break;
                }

            }
            // ** ADD LOGIC TO MANUALLY ENTER TASK DETAILS, IF NOT IN DICTIONARY ** 
            if (!taskFound)
            {
                rtbOutput.AppendText("Sorry bud, idk wtf you're on.");
            }
        }

        public void HandleReminderInput(string input)
        {
            if (!waitingForReminder)
            {
                return;
            }

            DateTime parsedDate;
            if (DateTime.TryParse(input, out parsedDate))
            {
                tasksRef.Add(new Task(tempTitle, tempDescription, parsedDate));
                rtbRef.AppendText($"🤖:  Task '{tempTitle}' with description '{tempDescription}' has been added to your Task List with a reminder set for {parsedDate.ToShortDateString()}.\n");

                // Reset the temporary variables and waiting state
                tempTitle = "";
                tempDescription = "";
                waitingForReminder = false;
            }
            else
            {
                rtbRef.AppendText($"🤖:  Invalid date format. Please enter a valid date in the format YYYY-MM-DD.\n");
            }
        }
    }
}
