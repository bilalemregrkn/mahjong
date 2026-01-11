using System;
using Cysharp.Threading.Tasks;
using MyServices;
using UnityEngine;


public class SelectionService : MonoBehaviour, IService
{
    private ISelectable _currentlySelected;

    private void OnEnable()
    {
        ServiceLocator.Get<IEventBus>().Subscribe<SelectedEvent>(OnSelected);
    }

    private void OnDisable()
    {
        ServiceLocator.Get<IEventBus>().Unsubscribe<SelectedEvent>(OnSelected);
    }

    private void OnSelected(SelectedEvent payload)
    {
        if (_currentlySelected == null)
        {
            _currentlySelected = payload.Selected;
            _currentlySelected.OnSelect();
            return;
        }

        var same = _currentlySelected == payload.Selected;
        if (same)
        {
            _currentlySelected.OnUnSelect();
            _currentlySelected = null;
            return;
        }

        var sameID = _currentlySelected.GetID() == payload.Selected.GetID();
        if (sameID)
        {
            _ = HandleMerge(payload);
        }
        else
        {
            _currentlySelected.OnUnSelect();
            _currentlySelected = payload.Selected;
            _currentlySelected.OnSelect();
        }
    }

    private async UniTask HandleMerge(SelectedEvent payload)
    {
        payload.Selected.OnSelect();
        var taskMerge = payload.Selected.Merge();
        var taskMergeSecond = _currentlySelected.Merge();
        _currentlySelected = null;
        await UniTask.WhenAll(taskMerge, taskMergeSecond);
        ServiceLocator.Get<IEventBus>().Publish(new MergeEvent());
    }
}

public struct SelectedEvent
{
    public readonly ISelectable Selected;

    public SelectedEvent(ISelectable selected)
    {
        Selected = selected;
    }
}

public struct MergeEvent
{
}

public interface ISelectable
{
    string GetID();

    void OnSelect();
    void OnUnSelect();
    UniTask Merge();
}