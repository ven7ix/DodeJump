using System.Numerics;
using System.Resources;

namespace DodeJump
{
    internal class Player(Vector2 position, Size size, Vector2 maxVelocity, Size screenSize) : IEntity, IDrawable
    {
        public Bitmap Sprite { get; set; } = Properties.Resources.player;
        public int MaximumHP { get; set; } = 1;
        public int CurrentHP { get; set; } = 1;
        public bool IsAlive => CurrentHP > 0;
        public Vector2 Position { get; set; } = position;
        public Size Size { get; set; } = size;
        public Size PlatformInteractableHitboxSize { get; set; } = size / 2;
        public Vector2 Velocity { get; set; }
        public Vector2 MaxVelocity { get; set; } = maxVelocity;
        public bool IsGrounded
        {
            get
            {
                if (Velocity.Y < 0)
                {
                    return false;
                }

                float tolerance = 1f;

                var groundCheckArea = new RectangleF(
                    Position.X,
                    Position.Y + Size.Height,
                    Size.Width,
                    tolerance
                );

                foreach (var platform in Game.Objects)
                {
                    var platformRect = new RectangleF((PointF)platform.Position, platform.Size);

                    if (groundCheckArea.IntersectsWith(platformRect))
                    {
                        return true;
                    }
                }

                return false;
            }
        }
        public Vector2 JumpForce { get; private set; } = new Vector2(0, -1500f);
        public Size ScreenSize { get; private set; } = screenSize;
        public int CollectedCoins { get; set; } = 0;
        public int Kills { get; set; } = 0;
        public static int TotalCollectedCoins { get; set; } = 0;
        public static int TotalKills { get; set; } = 0;

        private bool CheckCollisionObjects(in List<IObject> objects, Vector2 position)
        {
            if (Velocity.Y < 0)
            {
                return false;
            }

            var bounds = new RectangleF(position.X, position.Y, Size.Width, Size.Height);

            foreach (IObject obj in objects)
            {
                if (bounds.IntersectsWith(new RectangleF((PointF)obj.Position, obj.Size)))
                {
                    return true;
                }
            }

            return false;
        }

        private Vector2 ResolveCollisionX(in List<IObject> objects, Vector2 start, Vector2 end)
        {
            // Бинарный поиск точки столкновения по X
            float left = start.X;
            float right = end.X;
            float result = left;

            for (int i = 0; i < 8; i++) // 8 итераций = точность 1/256
            {
                float mid = (left + right) / 2;
                var test = new Vector2(mid, start.Y);

                if (!CheckCollisionObjects(objects, test))
                {
                    result = mid;
                    left = mid; // Можно двигаться дальше
                }
                else
                {
                    right = mid; // Слишком далеко
                }
            }

            return new Vector2(result, start.Y);
        }

        private Vector2 ResolveCollisionY(in List<IObject> objects, Vector2 start, Vector2 end)
        {
            // Бинарный поиск точки столкновения по Y
            float bottom = start.Y;
            float top = end.Y;
            float result = bottom;

            for (int i = 0; i < 8; i++)
            {
                float mid = (bottom + top) / 2;
                var test = new Vector2(start.X, mid);

                if (!CheckCollisionObjects(objects, test))
                {
                    result = mid;
                    bottom = mid;
                }
                else
                {
                    top = mid;
                }
            }

            return new Vector2(start.X, result);
        }

        public void MoveWithSubstepping(in List<IObject> objects, float deltaTime = 1 / 60f, int substeps = 4)
        {
            float subDelta = deltaTime / substeps;

            for (int step = 0; step < substeps; step++)
            {
                // Рассчитываем движение на этом подшаге
                Vector2 subVelocity = Velocity * subDelta;

                // Двигаем по X
                var xMove = new Vector2(subVelocity.X, 0);
                Vector2 newPosX = Position + xMove;

                if (!CheckCollisionObjects(objects, newPosX))
                {
                    Position = newPosX;
                }
                else
                {
                    // Находим точку столкновения по X
                    Position = ResolveCollisionX(objects, Position, newPosX);
                    Velocity = new Vector2(0, Velocity.Y);
                }

                // Двигаем по Y
                var yMove = new Vector2(0, subVelocity.Y);
                Vector2 newPosY = Position + yMove;

                if (!CheckCollisionObjects(objects, newPosY))
                {
                    Position = newPosY;
                }
                else
                {
                    // Находим точку столкновения по Y
                    Position = ResolveCollisionY(objects, Position, newPosY);
                    Velocity = new Vector2(Velocity.X, 0);
                }
            }

            if (Position.X < 0)
            {
                Position = new Vector2(ScreenSize.Width, Position.Y);
            }
            else if (Position.X > ScreenSize.Width)
            {
                Position = new Vector2(0, Position.Y);
            }
        }

        private void CheckCollisionEntities(in List<IEntity> entities)
        {
            var bounds = new RectangleF(Position.X, Position.Y, Size.Width, Size.Height);

            foreach (IEntity entity in entities)
            {
                if (bounds.IntersectsWith(new RectangleF((PointF)entity.Position, entity.Size)))
                {
                    entity.ResolveCollision(this);
                }
            }
        }

        public void Update(in List<IObject> objects, in List<IEntity> entities, Vector2 playerPosition)
        {
            KillCheck();
            Jump();

            FixStuckPosition(objects);

            ApplyGravitationalForce(-30);
            ApplyFriction(0.7f, 0.2f);

            if (Velocity == Vector2.Zero)
                return;

            MoveWithSubstepping(objects);
            CheckCollisionEntities(entities);
        }

        private void FixStuckPosition(in List<IObject> objects)
        {
            if (Velocity.Y != 0)
            {
                return;
            }

            var bounds = new RectangleF((PointF)Position, Size);
            
            foreach (IObject obj in objects)
            {
                if (bounds.IntersectsWith(new RectangleF((PointF)obj.Position, obj.Size)))
                {
                    ApplyForce(JumpForce);
                    break;
                }
            }
        }

        public void KillCheck()
        {
            if (Position.Y > 500)
            {
                CurrentHP = 0;
            }
        }

        public void ApplyGravitationalForce(float force)
        {
            ApplyForce(new Vector2(0, -force));
        }

        public void ApplyFriction(float dragCoefficient, float crossSectionArea)
        {
            float speed = Velocity.Length();

            if (speed > 0.1f)
            {
                Vector2 dragForce = -dragCoefficient * crossSectionArea * speed * Vector2.Normalize(Velocity);
                ApplyForce(dragForce);
            }
            else
            {
                Velocity = Vector2.Zero;
            }
        }

        public void ApplyForce(Vector2 force)
        {
            Velocity += force;
        }

        public void Draw(Graphics graphics, Vector2 playerPosition)
        {
            if (!IsAlive)
            {
                return;
            }

            graphics.DrawImage(Sprite, new RectangleF((PointF)playerPosition, Size));
        }

        public void Jump()
        {
            if (IsGrounded)
            {
                ApplyForce(JumpForce);
            }
        }

        public void ResolveCollision(in IEntity collidedEntity)
        {
            throw new NotImplementedException();
        }
    }
}
