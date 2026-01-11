using System;
using MyServices;

/// <summary>
/// Simple, allocation-light EventBus.
/// - Supports: Subscribe<T>, Unsubscribe<T>, Publish<T>
/// - Value-type events recommended (struct) to avoid GC.
/// </summary>
public interface IEventBus : IService
{
    void Subscribe<T>(Action<T> handler);
    void Unsubscribe<T>(Action<T> handler);
    void Publish<T>(T evt);
}