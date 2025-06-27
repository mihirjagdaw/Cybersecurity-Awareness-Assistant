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

        // List of phrases used to describe cybersecurity related tasks (AI-generated)
        private readonly Dictionary<string, List<string>> cybersecTaskPhrases = new Dictionary<string, List<string>>
{
    { "Update Software", new List<string>
        {
            "update software",
            "check for updates",
            "install updates",
            "get the latest updates",
            "run updates",
            "upgrade my apps"
        }
    },
    { "Change Passwords", new List<string>
        {
            "change passwords",
            "update passwords",
            "update my passwords",
            "reset my passwords",
            "renew passwords",
            "modify passwords"
        }
    },
    { "Enable Two-Factor Authentication", new List<string>
        {
            "enable two factor authentication",
            "turn on 2fa",
            "set up 2fa",
            "2fa",
            "activate two step verification",
            "use two factor auth"
        }
    },
    { "Backup Data", new List<string>
        {
            "backup my data",
            "create a backup",
            "make a backup",
            "save my files",
            "store data safely",
            "back up files"
        }
    },
    { "Check for Phishing Emails", new List<string>
        {
            "check for phishing emails",
            "look for suspicious emails",
            "scan inbox for phishing",
            "review emails for scams",
            "identify phishing attempts"
        }
    },
    { "Review Account Activity", new List<string>
        {
            "review account activity",
            "check recent logins",
            "see login history",
            "look at account activity",
            "check for suspicious access"
        }
    },
    { "Install Antivirus Software", new List<string>
        {
            "install antivirus software",
            "set up antivirus",
            "get virus protection",
            "add antivirus to my pc",
            "install security software"
        }
    },
    { "Run a Full Virus Scan", new List<string>
        {
            "run a full virus scan",
            "scan my pc",
            "scan for viruses",
            "check for malware",
            "start full scan"
        }
    },
    { "Secure Wi-Fi Network", new List<string>
        {
            "secure my wifi",
            "change wifi password",
            "protect my network",
            "lock my wireless network",
            "secure home wifi"
        }
    },
    { "Delete Unused Accounts", new List<string>
        {
            "delete unused accounts",
            "remove old accounts",
            "close unused profiles",
            "deactivate old accounts",
            "get rid of old logins"
        }
    },
    { "Educate Yourself on Phishing", new List<string>
        {
            "learn about phishing",
            "read about phishing",
            "watch videos on phishing",
            "educate myself about scams",
            "understand phishing attacks"
        }
    },
    { "Review App Permissions", new List<string>
        {
            "review app permissions",
            "check app permissions",
            "audit app access",
            "look at app privacy settings",
            "see what apps can access"
        }
    },
    { "Use a Password Manager", new List<string>
        {
            "use a password manager",
            "set up a password manager",
            "store passwords securely",
            "get a password manager",
            "save passwords safely"
        }
    },
    { "Enable Firewall", new List<string>
        {
            "enable firewall",
            "turn on firewall",
            "activate firewall",
            "check firewall settings",
            "start my firewall"
        }
    },
    { "Test Your Backups", new List<string>
        {
            "test my backups",
            "check my backups",
            "make sure backups work",
            "verify backup files",
            "see if backup is restorable"
        }
    },
    { "Perform a Dark Web Scan", new List<string>
        {
            "perform a dark web scan",
            "scan for dark web leaks",
            "check if data is on dark web",
            "look for breaches",
            "dark web exposure check"
        }
    },
    { "Secure Social Media", new List<string>
        {
            "secure my social media",
            "review social media privacy",
            "protect facebook account",
            "limit info on social platforms",
            "update social privacy settings"
        }
    },
    { "Uninstall Unused Software", new List<string>
        {
            "uninstall unused software",
            "remove old programs",
            "delete software I don’t use",
            "clean up installed programs",
            "get rid of unnecessary apps"
        }
    },
    { "Encrypt Sensitive Files", new List<string>
        {
            "encrypt sensitive files",
            "secure personal files",
            "lock my private documents",
            "protect important data",
            "encrypt documents"
        }
    },
    { "Review Browser Extensions", new List<string>
        {
            "review browser extensions",
            "check browser add-ons",
            "look at browser plugins",
            "audit my browser extensions",
            "remove unused extensions"
        }
    }
};

        // List of cybersecurity related tasks (AI-generated)
        private readonly Dictionary<string, string> cybersecTasks = new Dictionary<string, string>
{
    {
        "Update Software",
        "Ensure all applications and operating systems are updated to the latest versions to patch security vulnerabilities."
    },
    {
        "Change Passwords",
        "Change passwords regularly for important accounts and ensure they are strong and unique."
    },
    {
        "Enable Two-Factor Authentication",
        "Set up 2FA on all accounts that support it to add an extra layer of protection."
    },
    {
        "Backup Data",
        "Create secure backups of important data either to the cloud or an external drive."
    },
    {
        "Check for Phishing Emails",
        "Carefully review inbox for any suspicious or unexpected emails that could be phishing attempts."
    },
    {
        "Review Account Activity",
        "Check recent login activity on major accounts to spot any unauthorized access."
    },
    {
        "Install Antivirus Software",
        "Ensure up-to-date antivirus software is running on all devices."
    },
    {
        "Run a Full Virus Scan",
        "Perform a complete scan of the system to detect any hidden malware."
    },
    {
        "Secure Wi-Fi Network",
        "Change Wi-Fi password regularly and use WPA3 encryption if available."
    },
    {
        "Delete Unused Accounts",
        "Identify and remove accounts no longer used to reduce exposure online."
    },
    {
        "Educate Yourself on Phishing",
        "Spend time reading or watching content to learn how to spot phishing attacks and improve protection."
    },
    {
        "Review App Permissions",
        "Go through permissions granted to mobile apps and revoke any unnecessary ones."
    },
    {
        "Use a Password Manager",
        "Set up and use a trusted password manager to securely store credentials."
    },
    {
        "Enable Firewall",
        "Make sure the operating system's firewall is turned on and properly configured."
    },
    {
        "Test Your Backups",
        "Verify that backup files are accessible and restorable when needed."
    },
    {
        "Perform a Dark Web Scan",
        "Use trusted services to check if personal data has been exposed on the dark web."
    },
    {
        "Secure Social Media",
        "Review privacy settings on social media and limit public exposure of information."
    },
    {
        "Uninstall Unused Software",
        "Remove software no longer used to reduce potential security risks."
    },
    {
        "Encrypt Sensitive Files",
        "Apply encryption to files or folders containing personal or financial information to keep them safe."
    },
    {
        "Review Browser Extensions",
        "Audit and remove browser extensions that are unused or untrusted."
    }
};

        public TaskManager()
        {

        }

        public void addTask(string message, List<Task> tasks, RichTextBox rtbOutput, TextBox tbInput)
        {
            bool taskFound = false;

            //loops through all tasks and their trigger phrases (kvp = key value pair)
            foreach (var kvp in cybersecTaskPhrases)
            {
                string taskKey = kvp.Key;
                List<string> phrases = kvp.Value;

                //loops through each phrase for the current task
                foreach (string phrase in phrases)
                {
                    // Check if the message contains the phrase (case-insensitive)
                    if (message.IndexOf(phrase, StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        taskFound = true;

                        //finds description for the task in the cybersecTasks dictionary ("No description available" is the fallback message)
                        string description = cybersecTasks.ContainsKey(taskKey) ? cybersecTasks[taskKey] : "No description available.";

                        var reminderFeedback =
                            MessageBox.Show($"🤖:  Would you like to add a reminder for the task '{taskKey}'?",
                                "Add Reminder",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                        if (reminderFeedback == DialogResult.Yes)
                        {
                            rtbOutput.AppendText(
                                $"🤖:  Please enter the date for the reminder for the task '{taskKey}' (format: YYYY-MM-DD):\n");

                            tempTitle = taskKey;
                            tempDescription = description;
                            tasksRef = tasks;
                            rtbRef = rtbOutput;
                            waitingForReminder = true;
                        }
                        else
                        {
                            tasks.Add(new Task(taskKey, description));
                            ActivityLogger.LogActivity($"Task created: {taskKey}");
                            rtbOutput.AppendText($"🤖:  Task '{taskKey}' with description '{description}' has been added to your Task List without a reminder.\n");
                        }

                        break;
                    }
                }

                if (taskFound) break;
            }

            if (!taskFound)
            {
                rtbOutput.AppendText("🤖: Sorry bud, idk wtf you're on.\n");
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
                ActivityLogger.LogActivity($"Task created with reminder: {tempTitle} for {parsedDate}.");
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
