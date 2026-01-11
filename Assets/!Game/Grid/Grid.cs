using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MyGrid
{
    public class Grid : MonoBehaviour
    {
        public List<Tile> Tiles;

        public Tile GetTileAt(Vector2Int coord)
        {
            return Tiles.Find(tile => tile.Coordinate == coord);
        }


        [Button]
        public void Initialize()
        {
            Tiles = GetComponentsInChildren<Tile>().ToList();
            var ordered = Tiles.OrderBy(x => x.Coordinate.y).ThenBy(x => x.Coordinate.y);
            Tiles = ordered.ToList();

            foreach (var tile in Tiles)
            {
                var position = tile.transform.localPosition;
                position.y = tile.Coordinate.y * -0.01f;
                tile.transform.localPosition = position;
            }
        }
    }
}