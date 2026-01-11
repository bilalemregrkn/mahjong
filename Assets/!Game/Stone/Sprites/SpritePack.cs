using System.Collections.Generic;
using UnityEngine;

namespace MyStone
{
    [CreateAssetMenu(menuName = "Create SpritePack", fileName = "SpritePack", order = 0)]
    public class SpritePack : ScriptableObject
    {
        public List<Sprite> sprites;
    }
}