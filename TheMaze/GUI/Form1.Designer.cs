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
            panelSettingsMenu = new Panel();
            BEnemySettings = new Button();
            BPlayerSettings = new Button();
            BMapSettings = new Button();
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).BeginInit();
            panelSettingsMenu.SuspendLayout();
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
            BSettings.Click += BSettings_Click;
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
            BBack.Location = new Point(744, 568);
            BBack.Name = "BBack";
            BBack.Size = new Size(251, 75);
            BBack.TabIndex = 3;
            BBack.Text = "GO BACK";
            BBack.UseVisualStyleBackColor = true;
            BBack.Click += BBack_Click;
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
            // panelSettingsMenu
            // 
            panelSettingsMenu.Controls.Add(BEnemySettings);
            panelSettingsMenu.Controls.Add(BPlayerSettings);
            panelSettingsMenu.Controls.Add(BMapSettings);
            panelSettingsMenu.Controls.Add(BBack);
            panelSettingsMenu.Location = new Point(3, 12);
            panelSettingsMenu.Name = "panelSettingsMenu";
            panelSettingsMenu.Size = new Size(1020, 671);
            panelSettingsMenu.TabIndex = 5;
            panelSettingsMenu.Visible = false;
            // 
            // BEnemySettings
            // 
            BEnemySettings.Location = new Point(224, 308);
            BEnemySettings.Name = "BEnemySettings";
            BEnemySettings.Size = new Size(255, 39);
            BEnemySettings.TabIndex = 6;
            BEnemySettings.Text = "Enemy";
            BEnemySettings.UseVisualStyleBackColor = true;
            // 
            // BPlayerSettings
            // 
            BPlayerSettings.Location = new Point(419, 136);
            BPlayerSettings.Name = "BPlayerSettings";
            BPlayerSettings.Size = new Size(249, 56);
            BPlayerSettings.TabIndex = 5;
            BPlayerSettings.Text = "PLAYER";
            BPlayerSettings.UseVisualStyleBackColor = true;
            // 
            // BMapSettings
            // 
            BMapSettings.Location = new Point(178, 150);
            BMapSettings.Name = "BMapSettings";
            BMapSettings.Size = new Size(112, 34);
            BMapSettings.TabIndex = 4;
            BMapSettings.Text = "MAP";
            BMapSettings.UseVisualStyleBackColor = true;
            BMapSettings.Click += BMapSettings_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1020, 673);
            Controls.Add(panelSettingsMenu);
            Controls.Add(BExit);
            Controls.Add(BSettings);
            Controls.Add(BStart);
            Controls.Add(PBGameScreen);
            MinimumSize = new Size(400, 400);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).EndInit();
            panelSettingsMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Button BSettings;
        private Button BExit;
        private Button BBack;
        private PictureBox PBGameScreen;
        private Button BStart;
        private Panel panelSettingsMenu;
        private Button BPlayerSettings;
        private Button BMapSettings;
        private Button BEnemySettings;
    }
}
