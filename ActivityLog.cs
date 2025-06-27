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
    public partial class ActivityLog : Form
    {
        
        public ActivityLog()
        {
            InitializeComponent();
            this.Load += ActivityLog_Load;
        }

        public void showActivtyLog(bool showAllLogs = false)
        {
            listViewActivityLog.Items.Clear();

            // from my understanding, if showAllLogs is true it will show all logs, otherwise it will show the recent logs
            List<string> logs = showAllLogs ? ActivityLogger.GetAllLogs() : ActivityLogger.GetRecentLogs();

            foreach (string log in logs)
            {
                var tokens = log.Split(new[] { ": " }, 2, StringSplitOptions.None);
                if (tokens.Length == 2)
                {
                    var item = new ListViewItem(tokens[0]); // Timestamp
                    item.SubItems.Add(tokens[1]); // Activity
                    listViewActivityLog.Items.Add(item);
                }
            }

            btnShowMore.Visible = !showAllLogs && ActivityLogger.GetAllLogs().Count > 10; // Show "Show More" button only if more than 10 logs
        }

        private void lblHeading_Click(object sender, EventArgs e)
        {

        }

        private void btnShowMore_Click(object sender, EventArgs e)
        {
            showActivtyLog(true);
        }

        private void ActivityLog_Load(object sender, EventArgs e)
        {
            showActivtyLog();
        }
    }
}

// === References ===

// I learnt how to use the ternary operator here:
// https://www.freecodecamp.org/news/c-ternary-operator/#:~:text=Programmers%20use%20the%20ternary%20operator,result%20upon%20a%20false%20comparison
    

