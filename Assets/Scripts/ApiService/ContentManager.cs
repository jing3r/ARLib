using UnityEngine;
using System.Collections.Generic;
using System.Threading.Tasks;
using ARLibrary.ApiService;

namespace ARLibrary
{
    public class ContentManager : MonoBehaviour
    {
        #region Singleton
        
        private static ContentManager _instance;
        public static ContentManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    var go = new GameObject("ContentManager");
                    _instance = go.AddComponent<ContentManager>();
                }
                return _instance;
            }
        }

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (_instance != this)
            {
                Destroy(gameObject);
            }
        }
        
        #endregion

        #region Cached Data

        public List<Preference> AllPreferences { get; private set; }
        public List<Model> AllModels { get; private set; }
        public List<int> UserPreferredPartitionIds { get; private set; }
        public Dictionary<int, List<Model>> ModelsByPartition { get; private set; } = new Dictionary<int, List<Model>>();

        #endregion

        #region Public Methods

        public void SetUserPreferences(List<int> partitionIds)
        {
            UserPreferredPartitionIds = partitionIds;
        }

        public async Task LoadAllPreferencesAsync()
        {
            if (AllPreferences != null) return;
            
            AllPreferences = await ARLibrary.ApiService.ApiService.Instance.GetPreferencesAsync();
            AllPreferences ??= new List<Preference>();
        }
        
        public async Task LoadContentBasedOnPreferences()
        {
            if (UserPreferredPartitionIds != null && UserPreferredPartitionIds.Count > 0)
            {
                var tcs = new TaskCompletionSource<List<Model>>();
                ARLibrary.ApiService.ApiService.Instance.GetModelsByPartition(
                    UserPreferredPartitionIds,
                    (models) => tcs.TrySetResult(models),
                    (error) => tcs.TrySetException(new System.Exception(error)) // Ошибка передается в Task
                );
                AllModels = await tcs.Task;
            }
            else
            {
                var tcs = new TaskCompletionSource<bool>();
                LoadAllModels(() => tcs.TrySetResult(true)); // onComplete
                await tcs.Task;
            }
            
            AllModels ??= new List<Model>();
        }
        
        public void LoadAllModels(System.Action onComplete)
        {
            if (AllModels != null)
            {
                onComplete?.Invoke();
                return;
            }

            ARLibrary.ApiService.ApiService.Instance.GetAllModels(
                (loadedModels) => {
                    AllModels = loadedModels ?? new List<Model>();
                    onComplete?.Invoke();
                },
                Debug.LogError
            );
        }
        
        public void LoadModelsForPartition(int partitionId, System.Action onComplete)
        {
            if (ModelsByPartition.ContainsKey(partitionId))
            {
                onComplete?.Invoke();
                return;
            }
            
            var partitionIdsList = new List<int> { partitionId };
            ARLibrary.ApiService.ApiService.Instance.GetModelsByPartition(partitionIdsList,
                (loadedModels) => {
                    if (loadedModels != null) ModelsByPartition[partitionId] = loadedModels;
                    onComplete?.Invoke();
                },
                Debug.LogError
            );
        }
        
        #endregion
    }
}