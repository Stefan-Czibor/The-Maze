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
            BSettings = new Button();
            BExit = new Button();
            BBack = new Button();
            PBGameScreen = new PictureBox();
            BStart = new Button();
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).BeginInit();
            SuspendLayout();
            // 
            // BSettings
            // 
            BSettings.Location = new Point(317, 213);
            BSettings.Name = "BSettings";
            BSettings.Size = new Size(300, 86);
            BSettings.TabIndex = 1;
            BSettings.Text = "SETTINGS";
            BSettings.UseVisualStyleBackColor = true;
            // 
            // BExit
            // 
            BExit.Location = new Point(320, 342);
            BExit.Name = "BExit";
            BExit.Size = new Size(297, 126);
            BExit.TabIndex = 2;
            BExit.Text = "EXIT TO DESKTOP";
            BExit.UseVisualStyleBackColor = true;
            BExit.Click += BExit_Click;
            // 
            // BBack
            // 
            BBack.Location = new Point(704, 480);
            BBack.Name = "BBack";
            BBack.Size = new Size(251, 75);
            BBack.TabIndex = 3;
            BBack.Text = "GO BACK";
            BBack.UseVisualStyleBackColor = true;
            // 
            // PBGameScreen
            // 
            PBGameScreen.Location = new Point(0, 0);
            PBGameScreen.Margin = new Padding(0);
            PBGameScreen.Name = "PBGameScreen";
            PBGameScreen.Size = new Size(996, 644);
            PBGameScreen.TabIndex = 4;
            PBGameScreen.TabStop = false;
            // 
            // BStart
            // 
            BStart.Location = new Point(313, 104);
            BStart.Name = "BStart";
            BStart.Size = new Size(302, 85);
            BStart.TabIndex = 0;
            BStart.Text = "START";
            BStart.UseVisualStyleBackColor = true;
            BStart.Click += BStart_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 673);
            Controls.Add(BBack);
            Controls.Add(BExit);
            Controls.Add(BSettings);
            Controls.Add(BStart);
            Controls.Add(PBGameScreen);
            MinimumSize = new Size(400, 400);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Button BSettings;
        private Button BExit;
        private Button BBack;
        private PictureBox PBGameScreen;
        private Button BStart;
    }
}
