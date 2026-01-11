using System;
using System.Collections.Generic;
using UnityEngine;

namespace MyServices
{
    [DefaultExecutionOrder(-100)]
    public sealed class ServiceLocator : MonoBehaviour
    {
        public static ServiceLocator Instance { get; set; }

        // Map interface/type -> service instance
        private readonly Dictionary<Type, IService> _services = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            BindAllInScene();
        }

        private void BindAllInScene()
        {
            _services.Clear();

            // Finds all MonoBehaviours that implement IService (includes inactive)
            var behaviours = FindObjectsByType<MonoBehaviour>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            foreach (var mb in behaviours)
            {
                var service = mb as IService;
                if (service == null)
                    continue;

                Bind(service);
            }
        }

        private void Bind(IService service)
        {
            if (service == null)
                return;

            var serviceType = service.GetType();

            // Bind its concrete type
            Add(serviceType, service);

            // Bind all IService interfaces it implements (so you can Get<IYourService>())
            var interfaces = serviceType.GetInterfaces();
            foreach (var itf in interfaces)
            {
                if (itf == typeof(IService))
                    continue;

                if (typeof(IService).IsAssignableFrom(itf))
                    Add(itf, service);
            }
        }

        private void Add(Type key, IService service)
        {
            if (_services.TryGetValue(key, out var existing) && !ReferenceEquals(existing, service))
            {
                Debug.LogWarning(
                    $"ServiceLocator: Duplicate bind for [{key.Name}]. Keeping first: [{existing.GetType().Name}], Ignoring: [{service.GetType().Name}]",
                    this
                );
                return;
            }

            _services[key] = service;
        }

        public static T Get<T>() where T : class, IService
        {
            if (Instance == null)
                throw new InvalidOperationException(
                    "ServiceLocator.Instance is null. Add ServiceLocator to the scene.");

            if (Instance._services.TryGetValue(typeof(T), out var svc))
                return (T)svc;

            throw new KeyNotFoundException($"ServiceLocator: Service not found for type [{typeof(T).Name}]");
        }

        public static bool TryGet<T>(out T service) where T : class, IService
        {
            service = null;

            if (Instance == null)
                return false;

            if (Instance._services.TryGetValue(typeof(T), out var svc))
            {
                service = (T)svc;
                return true;
            }

            return false;
        }
    }
}