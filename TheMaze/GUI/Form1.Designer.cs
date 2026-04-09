namespace TheMaze
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BStart = new Button();
            BSettings = new Button();
            BExit = new Button();
            SuspendLayout();
            // 
            // BStart
            // 
            BStart.Location = new Point(313, 104);
            BStart.Name = "BStart";
            BStart.Size = new Size(302, 85);
            BStart.TabIndex = 0;
            BStart.Text = "Start";
            BStart.UseVisualStyleBackColor = true;
            // 
            // BSettings
            // 
            BSettings.Location = new Point(317, 213);
            BSettings.Name = "BSettings";
            BSettings.Size = new Size(300, 86);
            BSettings.TabIndex = 1;
            BSettings.Text = "Settings";
            BSettings.UseVisualStyleBackColor = true;
            // 
            // BExit
            // 
            BExit.Location = new Point(320, 342);
            BExit.Name = "BExit";
            BExit.Size = new Size(297, 126);
            BExit.TabIndex = 2;
            BExit.Text = "Exit to desktop";
            BExit.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(989, 578);
            Controls.Add(BExit);
            Controls.Add(BSettings);
            Controls.Add(BStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button BStart;
        private Button BSettings;
        private Button BExit;
    }
}
