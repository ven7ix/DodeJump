using System.Numerics;

namespace DodeJump
{
    public interface IObject
    {
        Vector2 Position { get; set; }
        Size Size { get; set; }
    }

    public interface IDrawable
    {
        void Draw(Graphics graphics, Vector2 playerPosition);
    }

    public interface IMoveable
    {
        Vector2 Velocity { get; set; }

        void Move(Vector2 direction);

        bool CollisionCheckObject(Vector2 newPosition);
    }

    public interface IEntity : IObject
    {
        int MaximumHP { get; set; }
        int CurrentHP { get; set; }
        bool IsAlive => CurrentHP > 0;

        void ResolveCollision(in IEntity collidedEntity);

        void Update(in List<IObject> objects, in List<IEntity> entities, Vector2 playerPosition);
    }
}
