using System.Numerics;

namespace DodeJump
{
    internal class Enemy(Vector2 position, Size size) : IEntity, IDrawable
    {
        public Bitmap Sprite { get; set; } = Properties.Resources.enemy;
        public int MaximumHP { get; set; } = 1;
        public int CurrentHP { get; set; } = 1;
        public bool IsAlive => CurrentHP > 0;
        public Vector2 Position { get; set; } = position;
        public Size Size { get; set; } = size;
        public Vector2 Velocity { get; set; } = new Vector2(Random.Shared.Next(0, 4), 0);

        public void ResolveCollision(in IEntity collidedEntity)
        {
            if (!IsAlive)
            {
                return;
            }

            if (collidedEntity is Player player)
            {
                if (player.Velocity.Y > 0)
                {
                    CurrentHP = 0;
                    player.ApplyForce(player.JumpForce);
                    player.Kills++;
                    Player.TotalKills++;
                    return;
                }
            }

            collidedEntity.CurrentHP = 0;
        }

        public void Move()
        {
            Position += Velocity;

            if (Position.X + Size.Width > Tools.ScreenSize.Width || Position.X < 0)
            {
                Velocity = -Velocity;
            }
        }

        public void Update(in List<IObject> objects, in List<IEntity> entities, Vector2 playerPosition)
        {
            Move();
        }

        public void Draw(Graphics graphics, Vector2 playerPosition)
        {
            if (!IsAlive)
            {
                return;
            }

            if (Tools.GetPositionRelativeToPlayer(playerPosition, Position).Length() < Tools.RenderDistance)
            {
                return;
            }

            var position = new PointF(Position.X, Tools.GetPositionRelativeToPlayer(playerPosition, Position).Y);

            graphics.DrawImage(Sprite, new RectangleF(position, Size));
        }
    }
}
