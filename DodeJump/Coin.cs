using System.Numerics;

namespace DodeJump
{
    internal class Coin(Vector2 position, Size size) : IEntity, IDrawable
    {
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

            graphics.FillRectangle(Brushes.Gold, new RectangleF(position, Size));
        }
    }
}
