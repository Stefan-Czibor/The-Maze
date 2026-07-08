using TheMaze.GUI;
using TheMaze.Logic;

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

        private MusicPlayer menuMusic;
        private MusicPlayer gameMusic;
        private MusicPlayer victoryMusic;
        private MusicPlayer loseMusic;

        public Form1()
        {
            InitializeComponent();
            InitializeWindowSize();
            InitializeAudio();
            HidePanels();
            SetState(STATE.MENU);
            InitializeGameDisplay();
            InitializeMenuButtons();
            InitializeGame();
            InitializeTrackbars();

            BlockFocusFromMenu();

            KeyPreview = true;      // for smoother key press handling

            // needed for future window resizing
            widthToHeightRatio = (float)ClientSize.Width / ClientSize.Height;
            previousSize = ClientSize;

            DoubleBuffered = true;  // for smoother picture rendering
            previousWindowState = WindowState;
        }

        private void InitializeAudio()
        {
            menuMusic = new MusicPlayer("assets/Audio/Music/StartMenuMusic.wav");
            gameMusic = new MusicPlayer("assets/Audio/Music/InGameMusic/");
            victoryMusic = new MusicPlayer("assets/Audio/Sounds/Victory.wav");
            loseMusic = new MusicPlayer("assets/Audio/Music/GameOver.wav");
            menuMusic.Play();
        }

        private void BlockFocusFromMenu()
        {
            // won't be able to access the menu after
            // game started with the help of the TAB
            BStart.TabStop = false;
            BSettings.TabStop = false;
            BExit.TabStop = false;
            BBack.TabStop = false;
            BBackMap.TabStop = false;
            BBackEnemy.TabStop = false;
            BBackPlayer.TabStop = false;
        }

        private void InitializeGameDisplay()
        {
            PBGameScreen.Dock = DockStyle.Fill;     // When resizin the window the picture is also resizing
            PBGameScreen.BackColor = Color.Black;
        }

        private void InitializeWindowSize()
        {
            // Size of your physical monitor
            int screenWidth = Screen.PrimaryScreen.WorkingArea.Width;
            int screenHeight = Screen.PrimaryScreen.WorkingArea.Height;
            // Size of the Game window
            ClientSize = new Size(screenWidth / 2, screenHeight / 2);
            WindowState = FormWindowState.Normal;
        }

        private void InitializeCanvas()
        {
            // Clears memory
            graphics?.Dispose();
            canvas?.Dispose();

            Render.TILE_SIZE = Math.Min(ClientSize.Width / maze.Width, ClientSize.Height / maze.Height);
            canvas = new Bitmap(ClientSize.Width, ClientSize.Height);
            graphics = Graphics.FromImage(canvas);
            PBGameScreen.Image = canvas;
            render = new Render(maze, graphics, settings);
        }

        private void InitializeMenuButtons()
        {
            // Visual alignment of the Menu

            //settings menu
            panelSettingsMenu.Size = ClientSize;    // as big as the window and starts in the top-left corner
            panelSettingsMenu.Location = new Point(0, 0);

            // MAIN MENU buttons
            Button[] buttons = { BStart, BSettings, BExit };
            int buttonCount = buttons.Length;

            int buttonWidth = ClientSize.Width / BUTTON_WIDTH_RATIO;
            int buttonHeight = ClientSize.Height / BUTTON_HEIGHT_RATIO;
            int centerX = (ClientSize.Width - buttonWidth) / 2;
            int fontSize = ClientSize.Width / FONT_WIDTH_RATIO;
            int indentBetweenButtons = (ClientSize.Height - buttonCount * 2 * buttonHeight) / (buttonCount * 2);

            for (int i = 0; i < buttonCount; i++)
            {
                buttons[i].Width = buttonWidth;
                buttons[i].Height = buttonHeight;
                buttons[i].Left = centerX;
                buttons[i].Top = ClientSize.Height / (buttonCount + 1) + i * (buttonHeight + indentBetweenButtons);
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
            timer.Tick += GameLoop; // at every single tick we call the GameLoop method

            // Go Back button visible
            BBackEnemy.BringToFront();
            BBackMap.BringToFront();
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
                    UniqueCase(true, true, true, false, false);
                    gameMusic?.Stop();
                    victoryMusic?.Stop();
                    loseMusic?.Stop();
                    if (!menuMusic.IsPlaying)
                        menuMusic.Play();
                    break;
                case STATE.SETTINGS:
                    UniqueCase(false, false, false, false, true);
                    break;
                case STATE.GAME:
                    UniqueCase(false, false, false, true, false);
                    break;
                default:
                    break;
            }
            state = newState;
        }

        private void HidePanels()
        {
            panelMapSettings.Visible = false;
            panelPlayerSettings.Visible = false;
            panelEnemySettings.Visible = false;
        }

        private void UniqueCase(bool start, bool settings, bool exit, bool screen, bool settingsPanel)
        {
            BStart.Visible = start;
            BSettings.Visible = settings;
            BExit.Visible = exit;
            PBGameScreen.Visible = screen;
            panelSettingsMenu.Visible = settingsPanel;

            if (!settingsPanel)
            {
                panelMapSettings.Visible = false;
                panelPlayerSettings.Visible = false;
                panelEnemySettings.Visible = false;
            }
        }

        private void BStart_Click(object sender, EventArgs e)
        {
            // Let the maze generate and start the game play
            timer.Stop();
            menuMusic.Stop();
            gameMusic.Restart();
            maze = new Map(settings.mapWidth, settings.mapHeight, settings.floorWidth, settings.wallThickness);
            SetState(STATE.GAME);
            game = new Game(maze, settings);
            InitializeCanvas();
            timer.Start();
            Focus();    // Sets focus on canvas
        }

        private void DrawGame()
        {
            render.DrawScreen(game.player);
            render.DrawEnemies(game.enemies);
            render.DrawPlayer(game.player);
            render.DrawFog(game.player);
            render.DrawHealthBar(game.player);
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
                gameMusic.Stop();
                victoryMusic.Play();
                MessageBox.Show("\tCONGRATULATION!\t\n\n\tYou made it out alive\t\n\t\tfrom:\t\n\n\tTHE AMAZING MAZE\t");
                SetState(STATE.MENU);
            }

            if (game.IsLost)
            {
                timer.Stop();
                gameMusic.Stop();
                loseMusic.Play();
                MessageBox.Show("\t\tGAME OVER\t\n\n\t\t   You died!\t\n\n\t\tBetter luck next time...\t\t");
                SetState(STATE.MENU);
            }
        }

        private void HandleResizingWithMouse()
        {
            // The resizement is horizontal
            if (ClientSize.Width != previousSize.Width)
            {
                int newWidth = ClientSize.Width;
                int newHeight = (int)(newWidth / widthToHeightRatio);
                ClientSize = new Size(newWidth, newHeight);
            }
            // The resizement is vertical
            else if (ClientSize.Height != previousSize.Height)
            {
                int newHeight = ClientSize.Height;
                int newWidth = (int)(newHeight * widthToHeightRatio);
                ClientSize = new Size(newWidth, newHeight);
            }
            previousSize = ClientSize;
        }

        private void HandleResize()
        {
            // the - button was pressed
            if (ClientSize.Width == 0 || ClientSize.Height == 0)
                return;

            HandleResizingWithMouse();
            InitializeMenuButtons();    // Must recalcuate positions of buttons

            // if the game is going on ~ we aren't in the menu
            if (render != null && game != null)
            {
                InitializeCanvas();             // new canvas
                render.DrawScreen(game.player); // redraw
                PBGameScreen.Refresh();
            }
        }

        // Used at resizement by cursor
        protected override void OnResizeEnd(EventArgs e)    // when user completed the resizement
        {
            base.OnResizeEnd(e);        // .Net's original OnResizeEnd method
            HandleResize();
        }

        // Used at resizement to full screen
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (WindowState != previousWindowState)
            {
                previousWindowState = WindowState;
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
                    "Never give up!",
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
            HidePanels();

            // Hide Buttons
            BMapSettings.Visible = false;
            BPlayerSettings.Visible = false;
            BEnemySettings.Visible = false;
            BBack.Visible = false;

            wantedPanel.Size = panelSettingsMenu.ClientSize;
            wantedPanel.Location = new Point(0, 0);
            wantedPanel.Visible = true;
            wantedPanel.BringToFront();

            // Shows the wanted panel's elements
            if (wantedPanel == panelMapSettings)
            {
                Label[] labels = { LMapWidth, LMapHeight, LFloorWidth, LWallThickness, LDarkFogIntensity, LLightFogIntensity };
                TrackBar[] trackBars = { TBMapWidth, TBMapHeight, TBFloorWidth, TBWallThickness, TBDarkFogIntensity, TBLightFOgIntensity };
                PanelLayout(panelMapSettings, labels, trackBars, BBackMap);
            }
            else if (wantedPanel == panelPlayerSettings)
            {
                Label[] labels = { LPlayerAttackRadius, LPlayerAttackDamage, LPlayerSlowness, LPlayerHealth, LPlayerStrongVisionRadius, LPlayerWeakVisionRadius };
                TrackBar[] trackBars = { TBPlayerAttackRadius, TBPlayerAttackDamage, TBPlayerMovementSlowness, TBPlayerMaxPlayerHealth, TBPlayerStrongVisionRadius, TBPlayerWeakVisionRadius };
                PanelLayout(panelPlayerSettings, labels, trackBars, BBackPlayer);
            }
            else if (wantedPanel == panelEnemySettings)
            {
                Label[] labels = { LEnemySlowness, LEnemyDamage, LEnemyVisionRadius, LEnemyDensityRatio };
                TrackBar[] trackBars = { TBEnemySlowness, TBEnemyDamage, TBEnemyVisionRadius, TBEnemyDensityRatio };
                PanelLayout(panelEnemySettings, labels, trackBars, BBackEnemy);
            }
        }

        private void PanelLayout(Panel panel, Label[] labels, TrackBar[] trackbars, Button backButton)
        {
            int itemCount = labels.Length;

            int rows = (itemCount + 1) / 2;
            int paddingX = (int)(panel.Width * 0.05f);
            int paddingY = (int)(panel.Height * 0.1f);

            int usableHeight = (int)(panel.Height * 0.75f) - paddingY;
            int usableWidth = panel.Width - (2 * paddingX);

            int columnWidth = (int)(usableWidth * 0.45f);
            int gapX = usableWidth - (2 * columnWidth);

            int rowHeight = usableHeight / rows;
            int fontSize = ClientSize.Width / FONT_WIDTH_RATIO;

            // Arrange trackbars and labels
            for (int i = 0; i < itemCount; i++)
            {
                int columnIndex = i % 2;
                int rowIndex = i / 2;

                int currentX = paddingX + columnIndex * (columnWidth + gapX);
                int currentY = paddingY + rowIndex * rowHeight;

                labels[i].AutoSize = true;
                labels[i].Left = currentX;
                labels[i].Top = currentY;

                trackbars[i].Width = columnWidth;
                trackbars[i].Height = rowHeight / 2;
                trackbars[i].Left = currentX;
                trackbars[i].Top = labels[i].Bottom + (int)(rowHeight * 0.05f);
            }

            backButton.Width = ClientSize.Width / BUTTON_WIDTH_RATIO;
            backButton.Height = ClientSize.Height / BUTTON_HEIGHT_RATIO;
            backButton.Font = new Font("Comic Sans MS", fontSize);
            backButton.Left = panel.Width - backButton.Width - 20;
            backButton.Top = panel.Height - backButton.Height - 20;
            backButton.Visible = true;
            backButton.BringToFront();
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

        private void BackToSettingsMenu()
        {
            HidePanels();

            // The settings options are visible again
            BMapSettings.Visible = true;
            BPlayerSettings.Visible = true;
            BEnemySettings.Visible = true;
            BBack.Visible = true;

            BMapSettings.BringToFront();
            BPlayerSettings.BringToFront();
            BEnemySettings.BringToFront();
            BBack.BringToFront();
        }

        private void BBackMap_Click(object sender, EventArgs e)
        {
            BackToSettingsMenu();
        }

        private void BBackPlayer_Click(object sender, EventArgs e)
        {
            BackToSettingsMenu();
        }

        private void BBackEnemy_Click(object sender, EventArgs e)
        {
            BackToSettingsMenu();
        }
    }
}
