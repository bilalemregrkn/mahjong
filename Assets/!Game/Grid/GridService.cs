using Sirenix.OdinInspector;
using Unity.VisualScripting;
using UnityEngine;

namespace MyGrid
{
    public class GridService : MonoBehaviour
    {
        [SerializeField] private int defaultWidth = 8;
        [SerializeField] private int defaultHeight = 8;
        [SerializeField] private Vector2 cellSize;
        [SerializeField] private Tile tilePrefab;

        [Button(ButtonSizes.Large)]
        public void CreateDefault()
        {
            Create(defaultWidth, defaultHeight);
        }
        
        private void Create(int width, int height)
        {
            if (tilePrefab == null)
            {
                Debug.LogError($"{nameof(GridService)}: Tile Prefab is not assigned.", this);
                return;
            }

            width = Mathf.Max(1, width);
            height = Mathf.Max(1, height);

            var tilesParent = new GameObject($"Grid_{width}x{height}").transform;
            tilesParent.AddComponent<Grid>();
            tilesParent.SetParent(transform, false);

            var centerOffset = new Vector3(
                (width - 1) * cellSize.x * 0.5f,
                0f,
                (height - 1) * cellSize.y * 0.5f
            );

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    var coord = new Vector2Int(x, y);
                    var localPos = new Vector3(x * cellSize.x, 0f, y * cellSize.y) - centerOffset;
#if UNITY_EDITOR
                    //Instantiate as prefab
                    var tileObject =
                        UnityEditor.PrefabUtility.InstantiatePrefab(tilePrefab.gameObject, tilesParent) as GameObject;
                    var tile = tileObject.GetComponent<Tile>();
#else
                var tile = Instantiate(tilePrefab, tilesParent);
#endif

                    tile.transform.localPosition = localPos;
                    tile.transform.localRotation = Quaternion.identity;
                    tile.SetCoordinate(coord);
                }
            }
        }
    }
}