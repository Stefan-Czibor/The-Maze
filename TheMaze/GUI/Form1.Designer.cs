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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            BSettings = new Button();
            BExit = new Button();
            BBack = new Button();
            PBGameScreen = new PictureBox();
            BStart = new Button();
            panelSettingsMenu = new Panel();
            BEnemySettings = new Button();
            panelMapSettings = new Panel();
            BBackMap = new Button();
            TBLightFOgIntensity = new TrackBar();
            TBFloorWidth = new TrackBar();
            TBDarkFogIntensity = new TrackBar();
            TBMapHeight = new TrackBar();
            TBWallThickness = new TrackBar();
            TBMapWidth = new TrackBar();
            LLightFogIntensity = new Label();
            LDarkFogIntensity = new Label();
            LWallThickness = new Label();
            LFloorWidth = new Label();
            LMapHeight = new Label();
            LMapWidth = new Label();
            panelEnemySettings = new Panel();
            BBackEnemy = new Button();
            TBEnemySlowness = new TrackBar();
            TBEnemyDamage = new TrackBar();
            TBEnemyDensityRatio = new TrackBar();
            TBEnemyVisionRadius = new TrackBar();
            LEnemyDensityRatio = new Label();
            LEnemyVisionRadius = new Label();
            LEnemyDamage = new Label();
            LEnemySlowness = new Label();
            panelPlayerSettings = new Panel();
            TBPlayerMaxPlayerHealth = new TrackBar();
            BBackPlayer = new Button();
            TBPlayerWeakVisionRadius = new TrackBar();
            TBPlayerMovementSlowness = new TrackBar();
            TBPlayerStrongVisionRadius = new TrackBar();
            TBPlayerAttackDamage = new TrackBar();
            TBPlayerAttackRadius = new TrackBar();
            LPlayerWeakVisionRadius = new Label();
            LPlayerSlowness = new Label();
            LPlayerStrongVisionRadius = new Label();
            LPlayerHealth = new Label();
            LPlayerAttackDamage = new Label();
            LPlayerAttackRadius = new Label();
            BPlayerSettings = new Button();
            BMapSettings = new Button();
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).BeginInit();
            panelSettingsMenu.SuspendLayout();
            panelMapSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TBLightFOgIntensity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBFloorWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBDarkFogIntensity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBMapHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBWallThickness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBMapWidth).BeginInit();
            panelEnemySettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TBEnemySlowness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyDamage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyDensityRatio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyVisionRadius).BeginInit();
            panelPlayerSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)TBPlayerMaxPlayerHealth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerWeakVisionRadius).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerMovementSlowness).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerStrongVisionRadius).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerAttackDamage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerAttackRadius).BeginInit();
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
            BBack.Location = new Point(843, 490);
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
            panelSettingsMenu.Controls.Add(panelMapSettings);
            panelSettingsMenu.Controls.Add(panelEnemySettings);
            panelSettingsMenu.Controls.Add(panelPlayerSettings);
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
            BEnemySettings.Location = new Point(713, 92);
            BEnemySettings.Name = "BEnemySettings";
            BEnemySettings.Size = new Size(255, 39);
            BEnemySettings.TabIndex = 6;
            BEnemySettings.Text = "Enemy";
            BEnemySettings.UseVisualStyleBackColor = true;
            BEnemySettings.Click += BEnemySettings_Click;
            // 
            // panelMapSettings
            // 
            panelMapSettings.Controls.Add(BBackMap);
            panelMapSettings.Controls.Add(TBLightFOgIntensity);
            panelMapSettings.Controls.Add(TBFloorWidth);
            panelMapSettings.Controls.Add(TBDarkFogIntensity);
            panelMapSettings.Controls.Add(TBMapHeight);
            panelMapSettings.Controls.Add(TBWallThickness);
            panelMapSettings.Controls.Add(TBMapWidth);
            panelMapSettings.Controls.Add(LLightFogIntensity);
            panelMapSettings.Controls.Add(LDarkFogIntensity);
            panelMapSettings.Controls.Add(LWallThickness);
            panelMapSettings.Controls.Add(LFloorWidth);
            panelMapSettings.Controls.Add(LMapHeight);
            panelMapSettings.Controls.Add(LMapWidth);
            panelMapSettings.Location = new Point(0, 169);
            panelMapSettings.Name = "panelMapSettings";
            panelMapSettings.Size = new Size(305, 478);
            panelMapSettings.TabIndex = 7;
            panelMapSettings.Visible = false;
            // 
            // BBackMap
            // 
            BBackMap.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BBackMap.Location = new Point(94, 379);
            BBackMap.Name = "BBackMap";
            BBackMap.Size = new Size(112, 34);
            BBackMap.TabIndex = 12;
            BBackMap.Text = "GO BACK";
            BBackMap.UseVisualStyleBackColor = true;
            BBackMap.Click += BBackMap_Click;
            // 
            // TBLightFOgIntensity
            // 
            TBLightFOgIntensity.Location = new Point(212, 399);
            TBLightFOgIntensity.Maximum = 255;
            TBLightFOgIntensity.Name = "TBLightFOgIntensity";
            TBLightFOgIntensity.Size = new Size(67, 69);
            TBLightFOgIntensity.TabIndex = 11;
            TBLightFOgIntensity.Value = 120;
            // 
            // TBFloorWidth
            // 
            TBFloorWidth.Location = new Point(28, 378);
            TBFloorWidth.Maximum = 20;
            TBFloorWidth.Minimum = 1;
            TBFloorWidth.Name = "TBFloorWidth";
            TBFloorWidth.Size = new Size(57, 69);
            TBFloorWidth.TabIndex = 10;
            TBFloorWidth.Value = 4;
            // 
            // TBDarkFogIntensity
            // 
            TBDarkFogIntensity.Location = new Point(149, 315);
            TBDarkFogIntensity.Maximum = 255;
            TBDarkFogIntensity.Name = "TBDarkFogIntensity";
            TBDarkFogIntensity.Size = new Size(40, 69);
            TBDarkFogIntensity.TabIndex = 9;
            TBDarkFogIntensity.Value = 230;
            // 
            // TBMapHeight
            // 
            TBMapHeight.Location = new Point(48, 283);
            TBMapHeight.Maximum = 125;
            TBMapHeight.Minimum = 10;
            TBMapHeight.Name = "TBMapHeight";
            TBMapHeight.Size = new Size(56, 69);
            TBMapHeight.TabIndex = 8;
            TBMapHeight.Value = 50;
            // 
            // TBWallThickness
            // 
            TBWallThickness.Location = new Point(173, 243);
            TBWallThickness.Minimum = 1;
            TBWallThickness.Name = "TBWallThickness";
            TBWallThickness.Size = new Size(52, 69);
            TBWallThickness.TabIndex = 7;
            TBWallThickness.Value = 2;
            // 
            // TBMapWidth
            // 
            TBMapWidth.Location = new Point(36, 206);
            TBMapWidth.Maximum = 125;
            TBMapWidth.Minimum = 10;
            TBMapWidth.Name = "TBMapWidth";
            TBMapWidth.Size = new Size(87, 69);
            TBMapWidth.TabIndex = 6;
            TBMapWidth.Value = 50;
            // 
            // LLightFogIntensity
            // 
            LLightFogIntensity.AutoSize = true;
            LLightFogIntensity.Location = new Point(140, 181);
            LLightFogIntensity.Name = "LLightFogIntensity";
            LLightFogIntensity.Size = new Size(187, 25);
            LLightFogIntensity.TabIndex = 5;
            LLightFogIntensity.Text = "LIGHT FOG INTENSITY";
            // 
            // LDarkFogIntensity
            // 
            LDarkFogIntensity.AutoSize = true;
            LDarkFogIntensity.Location = new Point(163, 101);
            LDarkFogIntensity.Name = "LDarkFogIntensity";
            LDarkFogIntensity.Size = new Size(186, 25);
            LDarkFogIntensity.TabIndex = 4;
            LDarkFogIntensity.Text = "DARK FOG INTENSITY";
            // 
            // LWallThickness
            // 
            LWallThickness.AutoSize = true;
            LWallThickness.Location = new Point(147, 30);
            LWallThickness.Name = "LWallThickness";
            LWallThickness.Size = new Size(151, 25);
            LWallThickness.TabIndex = 3;
            LWallThickness.Text = "WALL THICKNESS";
            // 
            // LFloorWidth
            // 
            LFloorWidth.AutoSize = true;
            LFloorWidth.Location = new Point(62, 156);
            LFloorWidth.Name = "LFloorWidth";
            LFloorWidth.Size = new Size(128, 25);
            LFloorWidth.TabIndex = 2;
            LFloorWidth.Text = "FLOOR WIDTH";
            // 
            // LMapHeight
            // 
            LMapHeight.AutoSize = true;
            LMapHeight.Location = new Point(26, 98);
            LMapHeight.Name = "LMapHeight";
            LMapHeight.Size = new Size(116, 25);
            LMapHeight.TabIndex = 1;
            LMapHeight.Text = "MAP HEIGHT";
            // 
            // LMapWidth
            // 
            LMapWidth.AutoSize = true;
            LMapWidth.Location = new Point(30, 37);
            LMapWidth.Name = "LMapWidth";
            LMapWidth.Size = new Size(111, 25);
            LMapWidth.TabIndex = 0;
            LMapWidth.Text = "MAP WIDTH";
            // 
            // panelEnemySettings
            // 
            panelEnemySettings.Controls.Add(BBackEnemy);
            panelEnemySettings.Controls.Add(TBEnemySlowness);
            panelEnemySettings.Controls.Add(TBEnemyDamage);
            panelEnemySettings.Controls.Add(TBEnemyDensityRatio);
            panelEnemySettings.Controls.Add(TBEnemyVisionRadius);
            panelEnemySettings.Controls.Add(LEnemyDensityRatio);
            panelEnemySettings.Controls.Add(LEnemyVisionRadius);
            panelEnemySettings.Controls.Add(LEnemyDamage);
            panelEnemySettings.Controls.Add(LEnemySlowness);
            panelEnemySettings.Location = new Point(727, 174);
            panelEnemySettings.Name = "panelEnemySettings";
            panelEnemySettings.Size = new Size(290, 478);
            panelEnemySettings.TabIndex = 7;
            panelEnemySettings.Visible = false;
            // 
            // BBackEnemy
            // 
            BBackEnemy.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BBackEnemy.Location = new Point(28, 378);
            BBackEnemy.Name = "BBackEnemy";
            BBackEnemy.Size = new Size(107, 35);
            BBackEnemy.TabIndex = 8;
            BBackEnemy.Text = "GO BACK";
            BBackEnemy.UseVisualStyleBackColor = true;
            BBackEnemy.Click += BBackEnemy_Click;
            // 
            // TBEnemySlowness
            // 
            TBEnemySlowness.Location = new Point(17, 39);
            TBEnemySlowness.Maximum = 8;
            TBEnemySlowness.Minimum = 1;
            TBEnemySlowness.Name = "TBEnemySlowness";
            TBEnemySlowness.Size = new Size(168, 69);
            TBEnemySlowness.TabIndex = 7;
            TBEnemySlowness.Value = 4;
            // 
            // TBEnemyDamage
            // 
            TBEnemyDamage.Location = new Point(191, 59);
            TBEnemyDamage.Maximum = 20;
            TBEnemyDamage.Name = "TBEnemyDamage";
            TBEnemyDamage.Size = new Size(42, 69);
            TBEnemyDamage.TabIndex = 6;
            TBEnemyDamage.Value = 5;
            // 
            // TBEnemyDensityRatio
            // 
            TBEnemyDensityRatio.Location = new Point(180, 354);
            TBEnemyDensityRatio.Maximum = 100;
            TBEnemyDensityRatio.Minimum = 1;
            TBEnemyDensityRatio.Name = "TBEnemyDensityRatio";
            TBEnemyDensityRatio.Size = new Size(53, 69);
            TBEnemyDensityRatio.TabIndex = 40;
            TBEnemyDensityRatio.Value = 40;
            // 
            // TBEnemyVisionRadius
            // 
            TBEnemyVisionRadius.Location = new Point(17, 324);
            TBEnemyVisionRadius.Maximum = 20;
            TBEnemyVisionRadius.Minimum = 1;
            TBEnemyVisionRadius.Name = "TBEnemyVisionRadius";
            TBEnemyVisionRadius.Size = new Size(98, 69);
            TBEnemyVisionRadius.TabIndex = 4;
            TBEnemyVisionRadius.Value = 8;
            // 
            // LEnemyDensityRatio
            // 
            LEnemyDensityRatio.AutoSize = true;
            LEnemyDensityRatio.Location = new Point(55, 283);
            LEnemyDensityRatio.Name = "LEnemyDensityRatio";
            LEnemyDensityRatio.Size = new Size(198, 25);
            LEnemyDensityRatio.TabIndex = 3;
            LEnemyDensityRatio.Text = "ENEMY DENSITY RATIO";
            // 
            // LEnemyVisionRadius
            // 
            LEnemyVisionRadius.AutoSize = true;
            LEnemyVisionRadius.Location = new Point(55, 221);
            LEnemyVisionRadius.Name = "LEnemyVisionRadius";
            LEnemyVisionRadius.Size = new Size(200, 25);
            LEnemyVisionRadius.TabIndex = 2;
            LEnemyVisionRadius.Text = "ENEMY VISION RADIUS";
            // 
            // LEnemyDamage
            // 
            LEnemyDamage.AutoSize = true;
            LEnemyDamage.Location = new Point(67, 159);
            LEnemyDamage.Name = "LEnemyDamage";
            LEnemyDamage.Size = new Size(148, 25);
            LEnemyDamage.TabIndex = 1;
            LEnemyDamage.Text = "ENEMY DAMAGE";
            // 
            // LEnemySlowness
            // 
            LEnemySlowness.AutoSize = true;
            LEnemySlowness.Location = new Point(62, 119);
            LEnemySlowness.Name = "LEnemySlowness";
            LEnemySlowness.Size = new Size(164, 25);
            LEnemySlowness.TabIndex = 0;
            LEnemySlowness.Text = "ENEMY SLOWNESS";
            // 
            // panelPlayerSettings
            // 
            panelPlayerSettings.Controls.Add(TBPlayerMaxPlayerHealth);
            panelPlayerSettings.Controls.Add(BBackPlayer);
            panelPlayerSettings.Controls.Add(TBPlayerWeakVisionRadius);
            panelPlayerSettings.Controls.Add(TBPlayerMovementSlowness);
            panelPlayerSettings.Controls.Add(TBPlayerStrongVisionRadius);
            panelPlayerSettings.Controls.Add(TBPlayerAttackDamage);
            panelPlayerSettings.Controls.Add(TBPlayerAttackRadius);
            panelPlayerSettings.Controls.Add(LPlayerWeakVisionRadius);
            panelPlayerSettings.Controls.Add(LPlayerSlowness);
            panelPlayerSettings.Controls.Add(LPlayerStrongVisionRadius);
            panelPlayerSettings.Controls.Add(LPlayerHealth);
            panelPlayerSettings.Controls.Add(LPlayerAttackDamage);
            panelPlayerSettings.Controls.Add(LPlayerAttackRadius);
            panelPlayerSettings.Location = new Point(317, 174);
            panelPlayerSettings.Name = "panelPlayerSettings";
            panelPlayerSettings.Size = new Size(395, 478);
            panelPlayerSettings.TabIndex = 7;
            panelPlayerSettings.Visible = false;
            // 
            // TBPlayerMaxPlayerHealth
            // 
            TBPlayerMaxPlayerHealth.Location = new Point(67, 407);
            TBPlayerMaxPlayerHealth.Maximum = 500;
            TBPlayerMaxPlayerHealth.Minimum = 40;
            TBPlayerMaxPlayerHealth.Name = "TBPlayerMaxPlayerHealth";
            TBPlayerMaxPlayerHealth.Size = new Size(129, 69);
            TBPlayerMaxPlayerHealth.TabIndex = 15;
            TBPlayerMaxPlayerHealth.Value = 40;
            // 
            // BBackPlayer
            // 
            BBackPlayer.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BBackPlayer.Location = new Point(243, 396);
            BBackPlayer.Name = "BBackPlayer";
            BBackPlayer.Size = new Size(110, 27);
            BBackPlayer.TabIndex = 16;
            BBackPlayer.Text = "GO BACK";
            BBackPlayer.UseVisualStyleBackColor = true;
            BBackPlayer.Click += BBackPlayer_Click;
            // 
            // TBPlayerWeakVisionRadius
            // 
            TBPlayerWeakVisionRadius.Location = new Point(239, 324);
            TBPlayerWeakVisionRadius.Maximum = 15;
            TBPlayerWeakVisionRadius.Minimum = 1;
            TBPlayerWeakVisionRadius.Name = "TBPlayerWeakVisionRadius";
            TBPlayerWeakVisionRadius.Size = new Size(90, 69);
            TBPlayerWeakVisionRadius.TabIndex = 14;
            TBPlayerWeakVisionRadius.Value = 7;
            // 
            // TBPlayerMovementSlowness
            // 
            TBPlayerMovementSlowness.Location = new Point(85, 335);
            TBPlayerMovementSlowness.Maximum = 8;
            TBPlayerMovementSlowness.Minimum = 1;
            TBPlayerMovementSlowness.Name = "TBPlayerMovementSlowness";
            TBPlayerMovementSlowness.Size = new Size(99, 69);
            TBPlayerMovementSlowness.TabIndex = 13;
            TBPlayerMovementSlowness.Value = 2;
            // 
            // TBPlayerStrongVisionRadius
            // 
            TBPlayerStrongVisionRadius.Location = new Point(264, 221);
            TBPlayerStrongVisionRadius.Minimum = 1;
            TBPlayerStrongVisionRadius.Name = "TBPlayerStrongVisionRadius";
            TBPlayerStrongVisionRadius.Size = new Size(73, 69);
            TBPlayerStrongVisionRadius.TabIndex = 12;
            TBPlayerStrongVisionRadius.Value = 3;
            // 
            // TBPlayerAttackDamage
            // 
            TBPlayerAttackDamage.Location = new Point(142, 217);
            TBPlayerAttackDamage.Maximum = 100;
            TBPlayerAttackDamage.Minimum = 1;
            TBPlayerAttackDamage.Name = "TBPlayerAttackDamage";
            TBPlayerAttackDamage.Size = new Size(71, 69);
            TBPlayerAttackDamage.TabIndex = 11;
            TBPlayerAttackDamage.Value = 35;
            // 
            // TBPlayerAttackRadius
            // 
            TBPlayerAttackRadius.Location = new Point(22, 207);
            TBPlayerAttackRadius.Maximum = 15;
            TBPlayerAttackRadius.Minimum = 1;
            TBPlayerAttackRadius.Name = "TBPlayerAttackRadius";
            TBPlayerAttackRadius.Size = new Size(79, 69);
            TBPlayerAttackRadius.TabIndex = 10;
            TBPlayerAttackRadius.Value = 4;
            // 
            // LPlayerWeakVisionRadius
            // 
            LPlayerWeakVisionRadius.AutoSize = true;
            LPlayerWeakVisionRadius.Location = new Point(180, 119);
            LPlayerWeakVisionRadius.Name = "LPlayerWeakVisionRadius";
            LPlayerWeakVisionRadius.Size = new Size(191, 25);
            LPlayerWeakVisionRadius.TabIndex = 9;
            LPlayerWeakVisionRadius.Text = "WEAK VISION RADIUS";
            // 
            // LPlayerSlowness
            // 
            LPlayerSlowness.AutoSize = true;
            LPlayerSlowness.Location = new Point(9, 145);
            LPlayerSlowness.Name = "LPlayerSlowness";
            LPlayerSlowness.Size = new Size(204, 25);
            LPlayerSlowness.TabIndex = 8;
            LPlayerSlowness.Text = "MOVEMENT SLOWNESS";
            // 
            // LPlayerStrongVisionRadius
            // 
            LPlayerStrongVisionRadius.AutoSize = true;
            LPlayerStrongVisionRadius.Location = new Point(180, 67);
            LPlayerStrongVisionRadius.Name = "LPlayerStrongVisionRadius";
            LPlayerStrongVisionRadius.Size = new Size(212, 25);
            LPlayerStrongVisionRadius.TabIndex = 7;
            LPlayerStrongVisionRadius.Text = "STRONG VISION RADIUS";
            // 
            // LPlayerHealth
            // 
            LPlayerHealth.AutoSize = true;
            LPlayerHealth.Location = new Point(169, 42);
            LPlayerHealth.Name = "LPlayerHealth";
            LPlayerHealth.Size = new Size(184, 25);
            LPlayerHealth.TabIndex = 6;
            LPlayerHealth.Text = "MAX PLAYER HEALTH";
            // 
            // LPlayerAttackDamage
            // 
            LPlayerAttackDamage.AutoSize = true;
            LPlayerAttackDamage.Location = new Point(22, 76);
            LPlayerAttackDamage.Name = "LPlayerAttackDamage";
            LPlayerAttackDamage.Size = new Size(152, 25);
            LPlayerAttackDamage.TabIndex = 5;
            LPlayerAttackDamage.Text = "ATTACK DAMAGE";
            // 
            // LPlayerAttackRadius
            // 
            LPlayerAttackRadius.AutoSize = true;
            LPlayerAttackRadius.Location = new Point(18, 30);
            LPlayerAttackRadius.Name = "LPlayerAttackRadius";
            LPlayerAttackRadius.Size = new Size(141, 25);
            LPlayerAttackRadius.TabIndex = 4;
            LPlayerAttackRadius.Text = "ATTACK RADIUS";
            // 
            // BPlayerSettings
            // 
            BPlayerSettings.Location = new Point(365, 83);
            BPlayerSettings.Name = "BPlayerSettings";
            BPlayerSettings.Size = new Size(249, 56);
            BPlayerSettings.TabIndex = 5;
            BPlayerSettings.Text = "PLAYER";
            BPlayerSettings.UseVisualStyleBackColor = true;
            BPlayerSettings.Click += BPlayerSettings_Click;
            // 
            // BMapSettings
            // 
            BMapSettings.Location = new Point(81, 97);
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
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(400, 400);
            Name = "Form1";
            Text = "The Maze";
            ((System.ComponentModel.ISupportInitialize)PBGameScreen).EndInit();
            panelSettingsMenu.ResumeLayout(false);
            panelMapSettings.ResumeLayout(false);
            panelMapSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TBLightFOgIntensity).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBFloorWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBDarkFogIntensity).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBMapHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBWallThickness).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBMapWidth).EndInit();
            panelEnemySettings.ResumeLayout(false);
            panelEnemySettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TBEnemySlowness).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyDamage).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyDensityRatio).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBEnemyVisionRadius).EndInit();
            panelPlayerSettings.ResumeLayout(false);
            panelPlayerSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)TBPlayerMaxPlayerHealth).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerWeakVisionRadius).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerMovementSlowness).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerStrongVisionRadius).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerAttackDamage).EndInit();
            ((System.ComponentModel.ISupportInitialize)TBPlayerAttackRadius).EndInit();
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
        private Panel panelPlayerSettings;
        private Panel panelMapSettings;
        private Panel panelEnemySettings;
        private Label LMapWidth;
        private Label LLightFogIntensity;
        private Label LDarkFogIntensity;
        private Label LWallThickness;
        private Label LFloorWidth;
        private Label LMapHeight;
        private TrackBar TBLightFOgIntensity;
        private TrackBar TBFloorWidth;
        private TrackBar TBDarkFogIntensity;
        private TrackBar TBMapHeight;
        private TrackBar TBWallThickness;
        private TrackBar TBMapWidth;
        private TrackBar TBEnemySlowness;
        private TrackBar TBEnemyDamage;
        private TrackBar TBEnemyDensityRatio;
        private TrackBar TBEnemyVisionRadius;
        private Label LEnemyDensityRatio;
        private Label LEnemyVisionRadius;
        private Label LEnemyDamage;
        private Label LEnemySlowness;
        private TrackBar TBPlayerMaxPlayerHealth;
        private TrackBar TBPlayerWeakVisionRadius;
        private TrackBar TBPlayerMovementSlowness;
        private TrackBar TBPlayerStrongVisionRadius;
        private TrackBar TBPlayerAttackDamage;
        private TrackBar TBPlayerAttackRadius;
        private Label LPlayerWeakVisionRadius;
        private Label LPlayerSlowness;
        private Label LPlayerStrongVisionRadius;
        private Label LPlayerHealth;
        private Label LPlayerAttackDamage;
        private Label LPlayerAttackRadius;
        private Button BBackMap;
        private Button BBackEnemy;
        private Button BBackPlayer;
    }
}
