using System.Drawing.Text;
using TheMaze.GUI;
using TheMaze.Logic;
using static System.Windows.Forms.AxHost;

namespace TheMaze
{
    public partial class Form1 : Form
    {
        enum STATE { MENU, SETTINGS, GAME };
        STATE state;
        Map maze;
        Settings settings = new Settings();

        Bitmap canvas;
        Graphics graphics;
        Render render;

        Game game;
        System.Windows.Forms.Timer timer;
        private const int FPS = 30;

        private float widthToHeightRatio;
        private Size previousSize;
        private FormWindowState previousWindowState;

        private const int BUTTON_WIDTH_RATIO = 3;
        private const int BUTTON_HEIGHT_RATIO = 8;
        private const int FONT_WIDTH_RATIO = 80;

        public HashSet<Keys> pressedKeys = new HashSet<Keys>();

        public Form1()
        {
            InitializeComponent();
            InitializeWindowSize();
            SetState(STATE.MENU);
            InitializeGameDisplay();
            InitializeMenuButtons();
            InitializeGame();
            InitializeTrackbars();

            BlockFocusFromMenu();

            this.KeyPreview = true;
            widthToHeightRatio = (float)this.ClientSize.Width / this.ClientSize.Height;
            previousSize = this.ClientSize;
            this.DoubleBuffered = true;
            previousWindowState = this.WindowState;
        }

        private void BlockFocusFromMenu()
        {
            BStart.TabStop = false;
            BSettings.TabStop = false;
            BExit.TabStop = false;
            BBack.TabStop = false;
        }

        private void InitializeGameDisplay()
        {
            PBGameScreen.SizeMode = PictureBoxSizeMode.Normal;
            PBGameScreen.Dock = DockStyle.Fill;
            PBGameScreen.BackColor = Color.Black;
        }

        private void InitializeWindowSize()
        {
            // Size of your physical monitor
            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            // Size of the Game window
            this.ClientSize = new Size(screenWidth / 2, screenHeight / 2);
            this.WindowState = FormWindowState.Normal;
        }

        private void InitializeCanvas()
        {
            Render.TILE_SIZE = Math.Min(this.ClientSize.Width / maze.Width, this.ClientSize.Height / maze.Height);
            canvas = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            graphics = Graphics.FromImage(canvas);
            PBGameScreen.Image = canvas;
            render = new Render(maze, graphics, settings);
        }

        private void InitializeMenuButtons()
        {
            //settings menu
            panelSettingsMenu.Size = this.ClientSize;
            panelSettingsMenu.Location = new Point(0, 0);

            // MAIN MENU buttons
            Button[] buttons = { BStart, BSettings, BExit };
            int buttonCount = buttons.Length;

            int buttonWidth = this.ClientSize.Width / BUTTON_WIDTH_RATIO;
            int buttonHeight = this.ClientSize.Height / BUTTON_HEIGHT_RATIO;
            int centerX = (this.ClientSize.Width - buttonWidth) / 2;
            int fontSize = this.ClientSize.Width / FONT_WIDTH_RATIO;
            int indentBetweenButtons = (this.ClientSize.Height - buttonCount * 2 * buttonHeight) / (buttonCount * 2);

            for (int i = 0; i < buttonCount; i++)
            {
                buttons[i].Width = buttonWidth;
                buttons[i].Height = buttonHeight;
                buttons[i].Left = centerX;
                buttons[i].Top = this.ClientSize.Height / (buttonCount + 1) + i * (buttonHeight + indentBetweenButtons);
                buttons[i].Font = new Font("Comic Sans MS", fontSize);
            }

            // Settings menu buttons
            Button[] settingsButtons = { BMapSettings, BPlayerSettings, BEnemySettings };
            int settingsButtonCount = settingsButtons.Length;

            float SIZE_RATIO = 3f / 4f;
            int settingsWidth = (int)(buttonWidth * SIZE_RATIO);
            int settingsHeight = buttonHeight;

            int panelCenterX = (panelSettingsMenu.Width - settingsWidth) / 2;
            int gapBetweenSettings = (int)(panelSettingsMenu.Height * 0.04f);
            int totalBlockHeight = (settingsButtonCount * settingsHeight) + ((settingsButtonCount - 1) * gapBetweenSettings);
            int startY = (panelSettingsMenu.Height - totalBlockHeight) / 2;

            for (int i = 0; i < settingsButtonCount; i++)
            {
                settingsButtons[i].Width = settingsWidth;
                settingsButtons[i].Height = settingsHeight;
                settingsButtons[i].Left = panelCenterX;
                settingsButtons[i].Top = startY + i * (settingsHeight + gapBetweenSettings);
                settingsButtons[i].Font = new Font("Comic Sans MS", fontSize);
            }

            // Go back button
            BBack.Width = settingsWidth;
            BBack.Height = settingsHeight;
            BBack.Font = new Font("Comic Sans MS", fontSize);
            BBack.Left = panelSettingsMenu.Width - BBack.Width - 20;
            BBack.Top = panelSettingsMenu.Height - BBack.Height - 20;
        }

        private void InitializeGame()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = FPS;
            timer.Tick += GameLoop;
        }

        private void InitializeTrackbars()
        {

            // Map
            TBMapWidth.Scroll += UpdateMapSettings;
            TBMapHeight.Scroll += UpdateMapSettings;
            TBFloorWidth.Scroll += UpdateMapSettings;
            TBWallThickness.Scroll += UpdateMapSettings;
            TBDarkFogIntensity.Scroll += UpdateMapSettings;
            TBLightFOgIntensity.Scroll += UpdateMapSettings;

            // Player
            TBPlayerAttackRadius.Scroll += UpdatePlayerSettings;
            TBPlayerAttackDamage.Scroll += UpdatePlayerSettings;
            TBPlayerMovementSlowness.Scroll += UpdatePlayerSettings;
            TBPlayerMaxPlayerHealth.Scroll += UpdatePlayerSettings;
            TBPlayerStrongVisionRadius.Scroll += UpdatePlayerSettings;
            TBPlayerWeakVisionRadius.Scroll += UpdatePlayerSettings;

            // Enemy
            TBEnemySlowness.Scroll += UpdateEnemySettings;
            TBEnemyDamage.Scroll += UpdateEnemySettings;
            TBEnemyVisionRadius.Scroll += UpdateEnemySettings;
            TBEnemyDensityRatio.Scroll += UpdateEnemySettings;
        }

        private void UpdateMapSettings(object sender, EventArgs e)
        {
            settings.mapWidth = TBMapWidth.Value;
            settings.mapHeight = TBMapHeight.Value;
            settings.floorWidth = TBFloorWidth.Value;
            settings.wallThickness = TBWallThickness.Value;
            settings.darkFogIntensity = TBDarkFogIntensity.Value;
            settings.lightFogIntensity = TBLightFOgIntensity.Value;
        }

        private void UpdatePlayerSettings(object sender, EventArgs e)
        {
            settings.playerAttackRadius = TBPlayerAttackRadius.Value;
            settings.playerAttackDamage = TBPlayerAttackDamage.Value;
            settings.playerSlowness = TBPlayerMovementSlowness.Value;
            settings.playerHealth = TBPlayerMaxPlayerHealth.Value;
            settings.playerStrongVisionRadius = TBPlayerStrongVisionRadius.Value;
            settings.playerWeakVisionRadius = TBPlayerWeakVisionRadius.Value;
        }

        private void UpdateEnemySettings(object sender, EventArgs e)
        {
            settings.enemySlowness = TBEnemySlowness.Value;
            settings.enemyDamage = TBEnemyDamage.Value;
            settings.enemyVisionRadius = TBEnemyVisionRadius.Value;
            settings.enemyDensityRatio = TBEnemyDensityRatio.Value;
        }

        private void SetState(STATE newState)
        {
            switch (newState)
            {
                case STATE.MENU:
                    UniqueCase(true, true, true, false, false, false);
                    break;
                case STATE.SETTINGS:
                    UniqueCase(false, false, false, true, false, true);
                    break;
                case STATE.GAME:
                    UniqueCase(false, false, false, false, true, false);
                    break;
                default:
                    break;
            }
            state = newState;
        }

        public void UniqueCase(bool start, bool settings, bool exit, bool back, bool screen, bool settingsPanel)
        {
            BStart.Visible = start;
            BSettings.Visible = settings;
            BExit.Visible = exit;
            BBack.Visible = back;
            PBGameScreen.Visible = screen;
            panelSettingsMenu.Visible = settingsPanel;
        }

        private void BStart_Click(object sender, EventArgs e)
        {
            timer.Stop();
            maze = new Map(settings.mapWidth, settings.mapHeight, settings.floorWidth, settings.wallThickness);
            SetState(STATE.GAME);
            game = new Game(maze, settings);
            InitializeCanvas();
            timer.Start();
            this.Focus();
        }

        private void DrawGame()
        {
            render.DrawScreen(game.player);
            render.DrawEnemies(game.enemies);
            render.DrawPlayer(game.player);
            render.DrawFog(game.player);
            PBGameScreen.Refresh();
        }

        private void GameLoop(object sender, EventArgs e)
        {
            game.HandleKeyPress(pressedKeys);
            game.Update();
            DrawGame();

            if (game.IsWon)
            {
                timer.Stop();
                MessageBox.Show("\tCONGRATULATION!\t\n\n\tYou made it out alive\t\n\t\tfrom:\t\n\n\tTHE AMAZING MAZE\t");
                SetState(STATE.MENU);
            }
        }

        private void HandleResizingWithMouse()
        {
            // The resizement is horizontal
            if (this.ClientSize.Width != previousSize.Width)
            {
                int newWidth = this.ClientSize.Width;
                int newHeight = (int)(newWidth / widthToHeightRatio);
                this.ClientSize = new Size(newWidth, newHeight);
            }
            // The resizement is vertical
            else if (this.ClientSize.Height != previousSize.Height)
            {
                int newHeight = this.ClientSize.Height;
                int newWidth = (int)(newHeight * widthToHeightRatio);
                this.ClientSize = new Size(newWidth, newHeight);
            }
            previousSize = this.ClientSize;
        }

        private void HandleResize()
        {
            if (ClientSize.Width == 0 || ClientSize.Height == 0)
                return;

            HandleResizingWithMouse();
            InitializeMenuButtons();

            if (render != null && game != null)
            {
                InitializeCanvas();
                render.DrawScreen(game.player);
                PBGameScreen.Refresh();
            }
        }

        // Used at resizement by cursor
        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResizeEnd(e);
            HandleResize();
        }

        // Used at resizement to full screen
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (this.WindowState != previousWindowState)
            {
                previousWindowState = this.WindowState;
                HandleResize();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            // Only want to detect key press if we are in the game
            if (state != STATE.GAME)
                return;

            //Want to escape to the menu
            if (e.KeyCode == Keys.Escape)
            {
                timer.Stop();
                DialogResult result = MessageBox.Show("Are you sure you want to quit?\n" +
                    "Your progress will be lost.",
                    "Only losers quit...",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    SetState(STATE.MENU);
                else timer.Start();

                return;
            }

            else if (e.KeyCode == Keys.Space)
            {
                game.player.Attack(game.enemies);
                return;
            }

            // The key pressed is connected to the movement
            else
                pressedKeys.Add(e.KeyCode);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            pressedKeys.Remove(e.KeyCode);
        }

        private void BExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void BSettings_Click(object sender, EventArgs e)
        {
            SetState(STATE.SETTINGS);
        }

        private void BBack_Click(object sender, EventArgs e)
        {
            SetState(STATE.MENU);
        }

        private void ShowPanel(Panel wantedPanel)
        {
            panelEnemySettings.Visible = false;
            panelPlayerSettings.Visible = false;
            panelMapSettings.Visible = false;

            wantedPanel.Visible = true;

            wantedPanel.Size = this.ClientSize;
            wantedPanel.Location = new Point(0, 0);
        }

        private void BMapSettings_Click(object sender, EventArgs e)
        {
            ShowPanel(panelMapSettings);
            TBMapWidth.Value = settings.mapWidth;
            TBMapHeight.Value = settings.mapHeight;
            TBFloorWidth.Value = settings.floorWidth;
            TBWallThickness.Value = settings.wallThickness;
            TBDarkFogIntensity.Value = settings.darkFogIntensity;
            TBLightFOgIntensity.Value = settings.lightFogIntensity;
        }

        private void BEnemySettings_Click(object sender, EventArgs e)
        {
            ShowPanel(panelEnemySettings);
            TBEnemySlowness.Value = settings.enemySlowness;
            TBEnemyDamage.Value = settings.enemyDamage;
            TBEnemyVisionRadius.Value = settings.enemyVisionRadius;
            TBEnemyDensityRatio.Value = settings.enemyDensityRatio;
        }

        private void BPlayerSettings_Click(object sender, EventArgs e)
        {
            ShowPanel(panelPlayerSettings);
            TBPlayerAttackRadius.Value = settings.playerAttackRadius;
            TBPlayerAttackDamage.Value = settings.playerAttackDamage;
            TBPlayerMovementSlowness.Value = settings.playerSlowness;
            TBPlayerMaxPlayerHealth.Value = settings.playerHealth;
            TBPlayerStrongVisionRadius.Value = settings.playerStrongVisionRadius;
            TBPlayerWeakVisionRadius.Value = settings.playerWeakVisionRadius;
        }

    }
}
