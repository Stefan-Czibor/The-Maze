using TheMaze.GUI;
using TheMaze.Logic;

namespace TheMaze
{
    public partial class Form1 : Form
    {
        enum STATE { MENU, SETTINGS, GAME };
        STATE state;
        Map maze = new Map(25, 25, 2);

        Bitmap canvas;
        Graphics graphics;
        Render render;

        private float widthToHeightRatio;
        private Size previousSize;

        public Form1()
        {
            InitializeComponent();
            InitializeWindowSize();
            SetState(STATE.MENU);
            InitializeGameScreen();

            widthToHeightRatio = (float)this.ClientSize.Width / this.ClientSize.Height;
            previousSize = this.ClientSize;
            this.DoubleBuffered = true;
            PBGameScreen.SizeMode = PictureBoxSizeMode.AutoSize;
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

        private void InitializeGameScreen()
        {
            Render.TILE_SIZE = this.ClientSize.Width / Render.TILE_TO_SCREEN_RATIO;
            canvas = new Bitmap(maze.Width * Render.TILE_SIZE, maze.Height * Render.TILE_SIZE);
            graphics = Graphics.FromImage(canvas);
            PBGameScreen.Image = canvas;
            render = new Render(maze, graphics, this.ClientSize.Width);
        }

        private void SetState(STATE newState)
        {
            switch (newState)
            {
                case STATE.MENU:
                    UniqueCase(true, true, true, false, false);
                    break;
                case STATE.SETTINGS:
                    UniqueCase(false, false, false, true, false);
                    break;
                case STATE.GAME:
                    UniqueCase(false, false, false, false, true);
                    break;
                default:
                    break;
            }
            state = newState;
        }

        public void UniqueCase(bool start, bool settings, bool exit, bool back, bool screen)
        {
            BStart.Visible = start;
            BSettings.Visible = settings;
            BExit.Visible = exit;
            BBack.Visible = back;
            PBGameScreen.Visible = screen;
        }

        private void BStart_Click(object sender, EventArgs e)
        {
            SetState(STATE.GAME);
            render.DrawScreen();
            PBGameScreen.Refresh();
        }

        private void HandleResizeInput()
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

        protected override void OnResizeEnd(EventArgs e)
        {
            base.OnResize(e);
            HandleResizeInput();

            if (render != null)
            {
                InitializeGameScreen();
                render.DrawScreen();
                PBGameScreen.Refresh();
            }
        }
    }
}
