using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace MyStone
{
    public class StoneEnableDisplay : MonoBehaviour
    {
        public List<SpriteRenderer> myRenderers;

        public Color colorEnable;
        public Color colorDisable;

        public void UpdateDisplay(bool available)
        {
            foreach (var item in myRenderers)
            {
                var color = available ? colorEnable : colorDisable;
                item.DOColor(color, 0.2f);
            }
        }
    }
}