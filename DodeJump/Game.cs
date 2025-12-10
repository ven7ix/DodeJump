using System.Diagnostics;
using System.Numerics;

namespace DodeJump
{
    public partial class Game : Form
    {
        public static Random Random { get; } = new Random(0);
        public static List<IObject> Objects { get; set; } = [];
        public static List<IEntity> Entities { get; set; } = [];
        private Player Player { get; set; }
        private HashSet<Keys> PressedMovementKeys { get; set; } = [];

        public Game()
        {
            InitializeComponent();
            Player = new Player(new(ClientSize.Width / 2, ClientSize.Height / 2), new(20, 20), new(4, 15), Size);
        }

        private void Game_Load(object sender, EventArgs e)
        {
            Tools.Initialize(1, Size);

            LabelCoinsCollected.Hide();
            LabelEnemiesKilled.Hide();
        }

        private void GenerateLevel()
        {
            var platformSize = new Size(60, 10);
            var coinSize = new Size(20, 20);
            var enemySize = new Size(30, 30);

            Objects.Add(new Platform(Player.Position + new Vector2(-Player.Size.Width, Player.Size.Height), platformSize));

            for (float y = Player.Position.Y - 60; y > Player.Position.Y - Size.Height * 100; y -= 30)
            {
                var position = new Vector2(Random.Next((int)(ClientSize.Width * 0.1f), (int)(ClientSize.Width * 0.9f)), y);

                if (y > Player.Position.Y - Size.Height)
                {
                    var platform = new Platform(position, platformSize);
                    Objects.Add(platform);
                }
                else
                {
                    double result = Random.NextDouble();
                    if (result < 0.8f)
                    {
                        var platform = new Platform(position, platformSize);
                        Objects.Add(platform);
                    }
                    else if (result < 0.9f)
                    {
                        var coin = new Coin(position, coinSize);
                        Entities.Add(coin);
                    }
                    else if (result < 1)
                    {
                        var enemy = new Enemy(position, enemySize);
                        Entities.Add(enemy);
                    }
                }
            }
        }

        private void GameMenu_Paint(object sender, PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;

            graphics.Clear(Color.SkyBlue);

            foreach (IDrawable obj in Objects.Cast<IDrawable>())
            {
                obj.Draw(graphics, Player.Position);
            }

            foreach (IDrawable entity in Entities.Cast<IDrawable>())
            {
                entity.Draw(graphics, Player.Position);
            }

            Player.Draw(graphics, new Vector2(Player.Position.X, Tools.ScreenCentre.Y));
        }

        private void GameTimer_Tick(object sender, EventArgs e)
        {
            if (!Player.IsAlive)
            {
                StopGame();
                return;
            }

            CheckMovenentKeys();

            Player.Update(Objects, Entities, Player.Position);
            Player.UpdateScore(LabelCoinsCollected);

            foreach (IEntity entity in Entities)
            {
                entity.Update(Objects, Entities, Player.Position);
            }

            Invalidate();
        }

        private void GameMenu_KeyDown(object sender, KeyEventArgs e)
        {
            if (!Player.IsAlive)
            {
                return;
            }

            _ = PressedMovementKeys.Add(e.KeyCode);
        }

        private void GameMenu_KeyUp(object sender, KeyEventArgs e)
        {
            _ = PressedMovementKeys.Remove(e.KeyCode);
        }

        private void CheckMovenentKeys()
        {
            Vector2 force = Vector2.Zero;
            float movementForce = 80;

            if (PressedMovementKeys.Contains(Keys.A))
            {
                force.X -= movementForce;
            }
            if (PressedMovementKeys.Contains(Keys.D))
            {
                force.X += movementForce;
            }
            if (PressedMovementKeys.Contains(Keys.W))
            {
                force.Y += -movementForce;
            }
            if (PressedMovementKeys.Contains(Keys.S))
            {
                force.Y += movementForce;
            }
            if (PressedMovementKeys.Contains(Keys.Space))
            {
                Player.Jump();
            }

            Player.ApplyForce(force);
        }

        private void ButtonStart_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void StartGame()
        {
            Player = new Player(new(ClientSize.Width / 2, ClientSize.Height / 2), new(20, 20), new(4, 15), Size);
            Objects.Clear();
            Entities.Clear();

            GenerateLevel();
            GameTimer.Start();

            LabelCoinsCollected.Show();
            LabelEnemiesKilled.Show();

            LabelTotalCoinsCollected.Hide();
            LabelTotalKilledEnemies.Hide();

            ButtonStart.Enabled = false;
            ButtonStart.Hide();
        }

        private void StopGame()
        {
            GameTimer.Stop();

            LabelCoinsCollected.Hide();
            LabelEnemiesKilled.Hide();

            LabelTotalCoinsCollected.Show();
            LabelTotalKilledEnemies.Show();

            ButtonStart.Enabled = true;
            ButtonStart.Show();
        }
    }
}
