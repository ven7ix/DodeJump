using System.Numerics;

namespace DodeJump
{
    public class Platform(Vector2 position, Size size) : IObject, IDrawable
    {
        public Vector2 Position { get; set; } = position;
        public Size Size { get; set; } = size;

        public void Draw(Graphics graphics, Vector2 playerPosition)
        {
            if (Tools.GetPositionRelativeToPlayer(playerPosition, Position).Length() < Tools.RenderDistance)
            {
                return;
            }

            var position = new PointF(Position.X, Tools.GetPositionRelativeToPlayer(playerPosition, Position).Y);

            graphics.FillRectangle(Brushes.Black, new RectangleF(position, Size));
        }
    }
}