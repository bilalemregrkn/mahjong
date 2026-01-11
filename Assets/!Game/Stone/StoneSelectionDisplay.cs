using DG.Tweening;
using UnityEngine;

namespace MyStone
{
    public class StoneSelectionDisplay : MonoBehaviour
    {
        public SpriteRenderer myBGRenderer;

        public void OnSelect()
        {
            myBGRenderer.DOColor(Color.yellow, 0.2f);
            transform.DOScale(1.1f, 0.2f).SetEase(Ease.OutBack);
            transform.DOMoveY(0.1f, 0.2f).SetRelative();
        }

        public void OnUnSelect()
        {
            myBGRenderer.DOColor(Color.white, 0.2f);
            transform.DOScale(1f, 0.2f).SetEase(Ease.OutBack);
            transform.DOMoveY(-0.1f, 0.2f).SetRelative();
        }
    }
}