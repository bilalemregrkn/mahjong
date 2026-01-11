using UnityEngine;

namespace MyGrid
{
    public class Tile : MonoBehaviour
    {
        [field: SerializeField] public Vector2Int Coordinate { get; private set; }

        public void SetCoordinate(Vector2Int coordinate)
        {
            Coordinate = coordinate;
            gameObject.name = $"Tile_{coordinate.x}_{coordinate.y}";
        }
    }
}