using System.Collections.Generic;
using System.Linq;
using MyStone;
using Sirenix.OdinInspector;
using UnityEngine;

namespace MyLevel
{
    public class LevelController : MonoBehaviour
    {
        public List<Stone> stones;

        [FoldoutGroup("Sprites")]
        [ShowInInspector, ReadOnly, LabelText("Total Sprites")]
        public int TotalSpriteAmount => pack != null ? pack.sprites.Count : 0;

        [FoldoutGroup("Sprites")] public SpritePack pack;
        [FoldoutGroup("Sprites")] public int limit;


        [Button]
        public void SetupLevel()
        {
            stones = GetComponentsInChildren<Stone>().ToList();

            var pool = new List<Stone>(stones);
            pool.Shuffle();

            var spriteIndex = 0;
            while (pool.Count > 0)
            {
                Fill(pool, pack.sprites[spriteIndex % limit]);
                spriteIndex++;
            }
        }

        private void Fill(List<Stone> pool, Sprite sprite)
        {
            if (pool.Count == 0)
                return;

            for (int i = 0; i < 2; i++)
            {
                pool[0].Initialize(sprite);
                pool.RemoveAt(0);
            }
        }
    }

    public static class ListExtensions
    {
        public static void Shuffle<T>(this IList<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}