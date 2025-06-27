using System;
using System.Collections.Generic;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CybersecurityAwarenessChatbot
{
    public static class ActivityLogger
    {
        private static List<string> activityLog = new List<string>();

        public static void LogActivity(string activity)
        {
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm");
            activityLog.Add($"{timestamp}: {activity}");
        }

        public static List<string> GetRecentLogs()
        {
            List<string> recentLogs = new List<string>();
            for (int i = activityLog.Count - 1; i >= 0 && recentLogs.Count < 10; i--)
            {
                recentLogs.Add(activityLog[i]);
            }
            recentLogs.Reverse(); // Reverse to show the most recent logs first
            return recentLogs;
        }

        public static List<string> GetAllLogs()
        {
            return new List<string>(activityLog);
        }
    }
}
