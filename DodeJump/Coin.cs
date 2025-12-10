using System.Numerics;

namespace DodeJump
{
    internal class Coin(Vector2 position, Size size) : IEntity, IDrawable
    {
        public Bitmap Sprite { get; set; } = Properties.Resources.coin;
        public int MaximumHP { get; set; } = 1;
        public int CurrentHP { get; set; } = 1;
        public bool IsAlive => CurrentHP > 0;
        public Vector2 Position { get; set; } = position;
        public Size Size { get; set; } = size;

        public void ResolveCollision(in IEntity collidedEntity)
        {
            if (!IsAlive)
            {
                return;
            }

            if (collidedEntity is Player player)
            {
                CurrentHP = 0;
                player.CollectedCoins++;
                Player.TotalCollectedCoins++;
            }
        }

        public void Update(in List<IObject> objects, in List<IEntity> entities, Vector2 playerPosition)
        {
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
