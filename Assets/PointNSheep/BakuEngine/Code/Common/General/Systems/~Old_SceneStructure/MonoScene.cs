// using System;
// using System.Collections.Generic;
// using System.Linq;
// using PointNSheep.BakuEngine.Blackboards;
// using PointNSheep.BakuEngine.Combat.ObjectBlackboard;
// using PointNSheep.BakuEngine.Utils;
// using UnityEngine;
// using UnityEngine.Events;
// using UnityEngine.Serialization;
//
// namespace PointNSheep.BakuEngine.SceneStructure
// {
//     [RequireComponent(typeof(SceneStarter))]
//     public class MonoScene : MonoBehaviour, ITriggerProvider
//     {
//         [FormerlySerializedAs("sceneCreated")] public UnityEvent initializedEvent;
//         public BlackboardComponent sceneBlackboard;
//         
//         public static MonoScene Current { get; private set; }
//
//         public AvailabilityGate AfterInitialized;
//         public AvailabilityGate AfterStarted;
//
//
//
//         public static T GetCurrentAs<T>()
//             where T: MonoScene
//         {
//             return Current as T;
//         }
//         //Abstract Functions
//
//         //Virtual Functions
//         protected virtual void BeforeInitialize() { }
//         protected virtual void OnInitialize() { }
//         //Public Functions
//         public void _RegisterSceneComponent(SceneComponent component)
//         {
//             var type = component.GetType();
//             Debug.Assert(!types.Contains(type), $"Tried to add more than one component of type {type.Name}");
//             components.Add(component);
//             types.Add(component.GetType());
//         }
//         public T GetSceneComponent<T>()
//         {
//             return components.OfType<T>().FirstOrDefault();
//         }
//         public void _Initialize()
//         {
//             Debug.Assert(!initialized);
//             Debug.Assert(Current == null);
//             initialized = true;
//             Current = this;
//
//             BeforeInitialize();
//             
//             sceneBlackboard.Initialize();
//             initializedEvent.Invoke();
//
//             MonoSceneManager.Instance.FireSceneCreated(this);
//
//             OnInitialize();
//             AfterInitialized.OnStarted();
//         }
//
//
//         public void _OnStart()
//         {
//             MonoSceneManager.Instance.FireSceneStarted(this);
//             AfterStarted.OnStarted();
//         }
//
//         #region private Variables
//         private List<SceneComponent> components = new List<SceneComponent>();
//         private HashSet<Type> types = new HashSet<Type>();
//         private bool initialized;
//
//         #endregion
//
//         public UnityEvent Trigger => initializedEvent;
//     }
// }
