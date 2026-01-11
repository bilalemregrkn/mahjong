using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Grid = MyGrid.Grid;

namespace MyStone
{
    public class StoneService : MonoBehaviour
    {
        public SpritePack spritePack;
        public List<Grid> grids;
        public Stone prefabStone;
        
        private List<Sprite> Sprites => spritePack.sprites;

        [Button]
        public void CreateStone()
        {
            foreach (var grid in grids)
            {
                var layer = new GameObject
                {
                    name = "Layer"
                };

                foreach (var tile in grid.Tiles)
                {
                    var position = tile.transform.position;
                    #if UNITY_EDITOR
                    var stoneObject =
                        UnityEditor.PrefabUtility.InstantiatePrefab(prefabStone.gameObject, layer.transform) as GameObject;
                    var stone = stoneObject.GetComponent<Stone>();
                    stone.transform.position = position;
                    #else
                    var stone = Instantiate(prefabStone, position, Quaternion.identity, layer.transform);
                    #endif
                    
                    stone.Initialize(Sprites[Random.Range(0, Sprites.Count)]);
                }
            }
        }
    }
}