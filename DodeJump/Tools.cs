using System.Numerics;
using System.Resources;

namespace DodeJump
{
    internal static class Tools
    {
        public static int TileSize { get; private set; }
        public static Size ScreenSize { get; private set; }
        public static Point ScreenCentre { get; private set; }
        public static float RenderDistance { get; private set; } = 0;

        public static void Initialize(int tileSize, Size screenSize)
        {
            TileSize = tileSize;
            ScreenSize = screenSize;
            ScreenCentre = new Point(screenSize.Width / 2, screenSize.Height / 2);
        }

        public static void UpdateScreenSize(Size screenSize)
        {
            ScreenSize = screenSize;
            ScreenCentre = new Point(screenSize.Width / 2, screenSize.Height / 2);
        }

        public static PointF ConvertPosition_GAME_SCREEN(Vector2 gamePosition)
        {
            var screenPosition = new PointF
            {
                X = gamePosition.X * TileSize + ScreenCentre.X,
                Y = -gamePosition.Y * TileSize + ScreenCentre.Y
            };

            return screenPosition;
        }

        public static Vector2 ConvertPosition_SCREEN_GAME(PointF screenPosition)
        {
            var gamePosition = new Vector2();

            if (screenPosition.X < ScreenCentre.X)
                gamePosition.X = -Math.Abs(ScreenCentre.X - screenPosition.X) / TileSize;
            else
                gamePosition.X = Math.Abs(ScreenCentre.X - screenPosition.X) / TileSize;

            if (screenPosition.Y < ScreenCentre.Y)
                gamePosition.Y = Math.Abs(ScreenCentre.Y - screenPosition.Y) / TileSize;
            else
                gamePosition.Y = -Math.Abs(ScreenCentre.Y - screenPosition.Y) / TileSize;

            return gamePosition;
        }

        public static Vector2 GetPositionRelativeToPlayer(Vector2 playerPosition, Vector2 position)
        {
            var positionRelativeToPlayer = new Vector2()
            {
                X = position.X - (playerPosition.X - ScreenCentre.X),
                Y = position.Y - (playerPosition.Y - ScreenCentre.Y)
            };

            return positionRelativeToPlayer;
        }

        public static RectangleF GetBoundsRelativeToEntity(IEntity relativeEntity, IEntity entity)
        {
            var boundsRelativeToEntity = new RectangleF()
            {
                Location = new PointF()
                {
                    X = relativeEntity.Position.X - (entity.Position.X - ScreenCentre.X),
                    Y = relativeEntity.Position.Y - (entity.Position.Y - ScreenCentre.Y)
                },
                Size = relativeEntity.Size
            };

            return boundsRelativeToEntity;
        }
    }
}