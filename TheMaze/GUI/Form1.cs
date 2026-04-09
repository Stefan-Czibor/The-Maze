using TheMaze.Logic;

namespace TheMaze
{
    public partial class Form1 : Form
    {
        enum STATE { MENU, SETTINGS, GAME};

        Bitmap canvas;
        Graphics graphics;
        Dictionary<int, Color> tileTypes = new Dictionary<int, Color>();

        Map maze = new Map(25, 25, 2);
        const int TILE_SIZE = 32;

        public Form1()
        {
            InitializeComponent();

            InitializeColors();

            canvas = new Bitmap(maze.Width * TILE_SIZE, maze.Height * TILE_SIZE);
            graphics = Graphics.FromImage(canvas);
        }

        private void InitializeColors()
        {
            tileTypes.Add(Map.WALL, Color.LightCoral);
            tileTypes.Add(Map.FLOOR, Color.DarkGoldenrod);
        }

        private void DrawScreen()
        {
            graphics.Clear(Color.Black);

            for (int i = 0; i < maze.Width; i++)
            {
                for (int j = 0; j < maze.Height; j++)
                {
                    if (maze.IsWall(new Pos(i, j)))
                        graphics.FillRectangle(new SolidBrush(tileTypes[Map.WALL]), i * TILE_SIZE, j * TILE_SIZE, TILE_SIZE, TILE_SIZE);
                    else
                        graphics.FillRectangle(new SolidBrush(tileTypes[Map.FLOOR]), i * TILE_SIZE, j * TILE_SIZE, TILE_SIZE, TILE_SIZE);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            DrawScreen();
            e.Graphics.DrawImage(canvas, 0, 0);
        }
    }
}
