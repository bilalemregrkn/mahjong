using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// EventBus implementation as a service (MonoBehaviour).
/// Add this to scene so ServiceLocator auto-binds it.
/// </summary>
public sealed class EventBus : MonoBehaviour, IEventBus
{
    // Type -> Delegate (actually Action<T> chain stored as Delegate)
    private readonly Dictionary<Type, Delegate> _handlers = new();

    public void Subscribe<T>(Action<T> handler)
    {
        if (handler == null) return;

        var type = typeof(T);

        if (_handlers.TryGetValue(type, out var existing))
            _handlers[type] = (Action<T>)existing + handler;
        else
            _handlers[type] = handler;
    }

    public void Unsubscribe<T>(Action<T> handler)
    {
        if (handler == null) return;

        var type = typeof(T);

        if (!_handlers.TryGetValue(type, out var existing))
            return;

        var next = (Action<T>)existing - handler;

        if (next == null)
            _handlers.Remove(type);
        else
            _handlers[type] = next;
    }

    public void Publish<T>(T evt)
    {
        var type = typeof(T);

        if (_handlers.TryGetValue(type, out var existing))
            ((Action<T>)existing)?.Invoke(evt);
    }

    private void OnDestroy()
    {
        _handlers.Clear();
    }
}