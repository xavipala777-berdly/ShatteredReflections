using UnityEngine;

namespace SR_MXM
{
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
    public static class DirectionExtensions
    {
        public static Direction Opposite(this Direction direction)
        {
            return direction switch
            {
                Direction.Up => Direction.Down,
                Direction.Down => Direction.Up,
                Direction.Left => Direction.Right,
                Direction.Right => Direction.Left,
                _ => throw new System.ArgumentOutOfRangeException()
            };
        }

        public static Vector2Int ToVector2Int(this Direction direction)
        {
            return direction switch
            {
                Direction.Up => new Vector2Int(0, 1),
                Direction.Down => new Vector2Int(0, -1),
                Direction.Left => new Vector2Int(-1, 0),
                Direction.Right => new Vector2Int(1, 0),
                _ => throw new System.ArgumentOutOfRangeException()
            };
        }
        public static bool IsVertical(this Direction direction)
        {
            return direction switch
            {
                Direction.Up => true,
                Direction.Down => true,
                Direction.Left => false,
                Direction.Right => false,
                _ => throw new System.ArgumentOutOfRangeException()
            };
        }
        public static bool IsHorizontal(this Direction direction)
        {
            return direction switch
            {
                Direction.Up => false,
                Direction.Down => false,
                Direction.Left => true,
                Direction.Right => true,
                _ => throw new System.ArgumentOutOfRangeException()
            };
        }
        public static Direction vector2IntToDirection(Vector2Int vector)
        {
            if (vector == new Vector2Int(0, 1)) return Direction.Up;
            if (vector == new Vector2Int(0, -1)) return Direction.Down;
            if (vector == new Vector2Int(-1, 0)) return Direction.Left;
            if (vector == new Vector2Int(1, 0)) return Direction.Right;
            throw new System.ArgumentException("Invalid vector for direction");
        }
    }
}