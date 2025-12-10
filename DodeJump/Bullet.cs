using System.Numerics;

namespace DodeJump
{
    internal class Bullet(Vector2 position, Size size, Vector2 velocity) : IEntity, IDrawable
    {
        public int MaximumHP { get; set; } = 1;
        public int CurrentHP { get; set; } = 1;
        public bool IsAlive => CurrentHP > 0;
        public Vector2 Position { get; set; } = position;
        public Size Size { get; set; } = size;
        public Vector2 Velocity { get; set; } = velocity;

        public void ResolveCollision(in IEntity collidedEntity)
        {
            if (!IsAlive)
            {
                return;
            }

            if (collidedEntity is Enemy enemy)
            {
                CurrentHP = 0;
                enemy.CurrentHP = 0;
            }
        }

        public void Move()
        {
            Position += Velocity;
        }

        public static bool SimpleSweptAABB(RectangleF moving, RectangleF stationary, Vector2 velocity)
        {
            // 1. Расширяем стационарный объект в направлении движения
            RectangleF expanded = stationary;

            // Расширяем по X
            if (velocity.X > 0)
                expanded.Width += velocity.X;
            else
            {
                expanded.X += velocity.X;
                expanded.Width -= velocity.X;
            }

            // Расширяем по Y
            if (velocity.Y > 0)
                expanded.Height += velocity.Y;
            else
            {
                expanded.Y += velocity.Y;
                expanded.Height -= velocity.Y;
            }

            // 2. Проверяем пересечение
            return moving.IntersectsWith(expanded);
        }

        private void CheckCollisionEntities(in List<IEntity> entities)
        {
            var bounds = new RectangleF(Position.X, Position.Y, Size.Width, Size.Height);

            foreach (IEntity entity in entities)
            {
                if (entity == this)
                {
                    continue;
                }

                if (SimpleSweptAABB(new RectangleF((PointF)entity.Position, entity.Size), bounds, Velocity))
                {
                    entity.ResolveCollision(this);
                }
            }
        }

        public void Update(in List<IObject> objects, in List<IEntity> entities, Vector2 playerPosition)
        {
            if (Tools.GetPositionRelativeToPlayer(playerPosition, Position).Length() < 4 * Tools.RenderDistance)
            {
                CurrentHP = 0;
            }

            Move();
            CheckCollisionEntities(entities);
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

            graphics.FillRectangle(Brushes.Brown, new RectangleF(position, Size));
        }
    }
}
