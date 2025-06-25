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
    public partial class ViewTasks: Form
    {
        private List<Task> tasks;
        private Form callingForm;        
        public ViewTasks(List<Task> tasks, Form callingForm)
        {
            InitializeComponent();
            this.tasks = tasks;
            this.callingForm = callingForm;
            DisplayTasks();
        }

        private void DisplayTasks()
        {
            listViewTasks.Items.Clear();

            foreach (var task in tasks)
            {
                var reminder = task.Reminder?.ToString("yyyy-MM-dd") ?? "No Reminder";
                var item = new ListViewItem(new []
                    {
                        task.Title,
                        task.Description,
                        reminder
                    });
                listViewTasks.Items.Add(item);
            }
        }
        private void lsvTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listViewTasks_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ViewTasks_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            callingForm.Show(); 
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listViewTasks.SelectedIndices.Count > 0)
            {
                int index = listViewTasks.SelectedIndices[0];
                tasks.RemoveAt(index);
                DisplayTasks();
            }
        }
    }
}
