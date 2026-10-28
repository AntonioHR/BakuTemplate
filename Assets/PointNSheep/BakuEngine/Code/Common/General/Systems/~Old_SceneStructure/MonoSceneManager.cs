// using System;
// using System.Collections;
// using System.Collections.Generic;
// using PointNSheep.BakuEngine.BakuVars;
// using PointNSheep.BakuEngine.BakuVars;
// using PointNSheep.BakuEngine.Core;
// using PointNSheep.BakuEngine.TimeManipulation;
// using PointNSheep.BakuEngine.UI;
// using PointNSheep.BakuEngine.Utils;
// using UnityEngine;
// using UnityEngine.SceneManagement;
//
// namespace PointNSheep.BakuEngine.SceneStructure
// {
//     public class MonoSceneManagerOld: MonoBehaviour
//     {
//         public enum SceneTransitionMode { None, Portal, Respawn, Skip}
//
//         public SceneTransitionMode LatestSceneTransition { get; private set; }
//         //Events
//         public event Action<MonoScene> SceneStarted;
//         public event Action<MonoScene> SceneCreated;
//         public event Action WillExitSceneByPortal;
//         public event Action WillRespawn;
//         public event Action<ICheckpoint> CheckpointTouched;
//
//         public string PortalEntrance { get; set; }
//
//         //Public Properties
//         public MonoScene CurrentScene { get; private set; }
//         public string CheckpointSceneId => checkpointSceneName;
//         public string CheckpointId => checkpointId;
//         public ICheckpoint CheckpointInstance => (checkpointId != null && checkPointInstances.ContainsKey(checkpointId))? 
//                                             checkPointInstances[checkpointId] : null;
//
//
//         //Public Functions
//
//         public void RegisterCheckpointInstance(ICheckpoint checkpoint)
//         {
//             var id = checkpoint.Id;
//             checkPointInstances.Add(id,  checkpoint);
//         }
//         public void OnTouchedCheckpoint(ICheckpoint checkpoint)
//         {
//             throw new NotImplementedException();
//             //TODO Incorporate Blackboard Checkpoint Progress Elsewhere
//             //blackboardManager.OnProgressSaved();
//             checkpointId = checkpoint.Id;
//             checkpointSceneName = SceneManager.GetActiveScene().name;
//
//             CheckpointTouched?.Invoke(checkpoint);
//         }
//
//         public void FireSceneCreated(MonoScene scene)
//         {
//             SceneCreated?.Invoke(scene);
//             if(!isFirstScene)
//                 PauseController.Instance.RemovePauseDisable();
//
//             isFirstScene = false;
//             CurrentScene = scene;
//         }
//         public void FireSceneStarted(MonoScene monoScene)
//         {
//             Debug.Assert(monoScene == CurrentScene);
//             SceneStarted?.Invoke(monoScene);
//         }
//
//
//         public void GoToTitle(Action callback = null)
//         {
//             LatestSceneTransition = SceneTransitionMode.Respawn;
//             DoSceneTransition(0, callback);
//             // SceneManager.LoadScene(0);
//         }
//
//         public void Respawn(Action callback = null)
//         {
//             throw new NotImplementedException();
//             //TODO Incorporate Blackboard Checkpoint Progress Elsewhere
//             //blackboardManager.OnProgressLost();
//             LatestSceneTransition = SceneTransitionMode.Respawn;
//             PortalEntrance = "";
//             WillRespawn?.Invoke();
//             DoSceneTransition(respawnScene, callback);
//             // SceneManager.LoadScene(respawnScene);
//         }
//         
//         public void RespawnWithoutLoss(Action callback = null)
//         {
//             LatestSceneTransition = SceneTransitionMode.Respawn;
//             PortalEntrance = "";
//             WillRespawn?.Invoke();
//             DoSceneTransition(respawnScene, callback);
//             // SceneManager.LoadScene(respawnScene);
//         }
//         public void SkipToScene(string scene, Action callback = null)
//         {
//             LatestSceneTransition = SceneTransitionMode.Skip;
//             PortalEntrance = "";
//             DoSceneTransition(scene, callback);
//             // SceneManager.LoadScene(scene);
//         }
//         public void ExitToByPortal(string targetScene, Action callback = null)
//         {
//             LatestSceneTransition = SceneTransitionMode.Portal;
//             WillExitSceneByPortal.Invoke();
//             DoSceneTransition(targetScene, callback);
//             // SceneManager.LoadScene(targetScene);
//         }
//         public void SpawnAt(string targetScene, Action callback = null)
//         {
//             LatestSceneTransition = SceneTransitionMode.None;
//             PortalEntrance = "";
//             // SceneManager.LoadScene(targetScene);
//             DoSceneTransition(targetScene, callback);
//         }
//
//         //Unity Messages
//         private void Awake()
//         {
//             SceneManager.sceneUnloaded += OnSceneLeft;
//             ResetCheckpointInstances();
//         }
//         private void OnDestroy()
//         {
//             SceneManager.sceneUnloaded -= OnSceneLeft;
//         }
//         //Overrides
//
//
//
//         #region Private Functions
//
//         private void OnSceneLeft(Scene arg0)
//         {
//             PauseController.Instance.AddPauseDisable();
//             ResetCheckpointInstances();
//         }
//
//         private void ResetCheckpointInstances()
//         {
//             Debug.LogFormat("Checkpoint instances reset");
//             checkPointInstances = new Dictionary<string, ICheckpoint>();
//         }
//
//         public void SetSavedScene(string sceneName, string savedCheckpoint)
//         {
//             checkpointSceneName = sceneName;
//             checkpointId = savedCheckpoint;
//         }
//         
//         
//
//         private void DoSceneTransition(int i, Action callback)
//         {
//             StartCoroutine(SceneTransitionCoroutine(i, callback));
//         }
//
//         private void DoSceneTransition(string sceneName, Action callback)
//         {
//             StartCoroutine(SceneTransitionCoroutine(sceneName, callback));
//         }
//
//         private IEnumerator SceneTransitionCoroutine(object sceneRef, Action callback)
//         {
//             var loadingPopup = Popup.Spawn<LoadingScreenPopup>(true);
//             
//             Debug.Log("Starting Scene Change".WithColor(Color.magenta));
//             AsyncOperation load;
//             switch (sceneRef)
//             {
//                 case int buildIndex:
//                     load = SceneManager.LoadSceneAsync(buildIndex, LoadSceneMode.Single);
//                     break;
//                 case string sceneName:
//                     load = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
//                     break;
//                 default:
//                     throw new Exception($"Error in Scene Reference. Type {sceneRef.GetType()} is not allowed");
//             }
//
//             while (!load.isDone)
//             {
//                 loadingPopup.SetProgress(load.progress);
//                 yield return null;
//             }
//             Debug.Log("Finished Loading Scene".WithColor(Color.magenta));
//             loadingPopup.Close();
//             callback?.Invoke();
//         }
//
//         #endregion
//
//         #region Private Properties
//         private string respawnScene => checkpointSceneName ?? SceneManager.GetActiveScene().name;
//         #endregion
//
//         #region Private Variables
//         private string checkpointSceneName;
//         private string checkpointId;
//         private Dictionary<string, ICheckpoint> checkPointInstances = new Dictionary<string, ICheckpoint>();
//         private bool isFirstScene = true;
//         #endregion
//
//     }
// }