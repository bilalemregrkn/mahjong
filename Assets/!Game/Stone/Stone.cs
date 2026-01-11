using System;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using MyServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MyStone
{
    public class Stone : MonoBehaviour, IPointerClickHandler, ISelectable
    {
        private string ID => myRenderer.sprite.name;

        public SpriteRenderer myRenderer;
        public StoneSelectionDisplay selectionDisplay;
        public StoneEnableDisplay enableDisplay;
        public StoneRays rays;

        private bool IsAvailable { get; set; }

        public void Initialize(Sprite sprite)
        {
            myRenderer.sprite = sprite;
        }

        private void Start()
        {
            UpdateAvailableState();
        }

        private void OnEnable()
        {
            ServiceLocator.Get<IEventBus>().Subscribe<MergeEvent>(OnMerge);
        }

        private void OnDisable()
        {
            ServiceLocator.Get<IEventBus>().Subscribe<MergeEvent>(OnMerge);
        }

        private void OnMerge(MergeEvent obj)
        {
            UpdateAvailableState();
        }

        private void UpdateAvailableState()
        {
            IsAvailable = !rays.IsHit();
            enableDisplay.UpdateDisplay(IsAvailable);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!IsAvailable)
            {
                //WARNING!
                return;
            }
                
            
            ServiceLocator.Get<IEventBus>().Publish(new SelectedEvent(this));
        }

        public string GetID()
        {
            return ID;
        }

        public void OnSelect()
        {
            selectionDisplay.OnSelect();
        }

        public void OnUnSelect()
        {
            selectionDisplay.OnUnSelect();
        }

        public async UniTask Merge()
        {
            await transform.DOScale(0, 0.2f).SetDelay(0.25f).SetEase(Ease.InBack).OnComplete(
                () => { gameObject.SetActive(false); }).AsyncWaitForCompletion();
        }
    }
}