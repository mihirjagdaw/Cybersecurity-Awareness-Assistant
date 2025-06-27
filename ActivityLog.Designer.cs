namespace CybersecurityAwarenessChatbot
{
    partial class ActivityLog
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblHeading = new System.Windows.Forms.Label();
            this.listViewActivityLog = new System.Windows.Forms.ListView();
            this.timeStamp = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.activity = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnShowMore = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHeading
            // 
            this.lblHeading.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHeading.ForeColor = System.Drawing.Color.White;
            this.lblHeading.Location = new System.Drawing.Point(12, 9);
            this.lblHeading.Name = "lblHeading";
            this.lblHeading.Size = new System.Drawing.Size(776, 24);
            this.lblHeading.TabIndex = 0;
            this.lblHeading.Text = "📝 Activity Logs:";
            this.lblHeading.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblHeading.Click += new System.EventHandler(this.lblHeading_Click);
            // 
            // listViewActivityLog
            // 
            this.listViewActivityLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(44)))));
            this.listViewActivityLog.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.timeStamp,
            this.activity});
            this.listViewActivityLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listViewActivityLog.ForeColor = System.Drawing.Color.White;
            this.listViewActivityLog.FullRowSelect = true;
            this.listViewActivityLog.GridLines = true;
            this.listViewActivityLog.HideSelection = false;
            this.listViewActivityLog.Location = new System.Drawing.Point(15, 36);
            this.listViewActivityLog.Name = "listViewActivityLog";
            this.listViewActivityLog.Size = new System.Drawing.Size(773, 361);
            this.listViewActivityLog.TabIndex = 1;
            this.listViewActivityLog.UseCompatibleStateImageBehavior = false;
            this.listViewActivityLog.View = System.Windows.Forms.View.Details;
            // 
            // timeStamp
            // 
            this.timeStamp.Text = "Timestamp";
            this.timeStamp.Width = 150;
            // 
            // activity
            // 
            this.activity.Text = "Activity";
            this.activity.Width = 400;
            // 
            // btnShowMore
            // 
            this.btnShowMore.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.btnShowMore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowMore.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowMore.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnShowMore.Location = new System.Drawing.Point(633, 403);
            this.btnShowMore.Name = "btnShowMore";
            this.btnShowMore.Size = new System.Drawing.Size(155, 35);
            this.btnShowMore.TabIndex = 2;
            this.btnShowMore.Text = "SHOW FULL LOG";
            this.btnShowMore.UseVisualStyleBackColor = false;
            this.btnShowMore.Click += new System.EventHandler(this.btnShowMore_Click);
            // 
            // ActivityLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnShowMore);
            this.Controls.Add(this.listViewActivityLog);
            this.Controls.Add(this.lblHeading);
            this.Name = "ActivityLog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Activity Log";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblHeading;
        private System.Windows.Forms.ListView listViewActivityLog;
        private System.Windows.Forms.ColumnHeader timeStamp;
        private System.Windows.Forms.ColumnHeader activity;
        private System.Windows.Forms.Button btnShowMore;
    }
}