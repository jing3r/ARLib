using UnityEngine;
using System.Threading.Tasks;
using ARLibrary.ApiService;

namespace ARLibrary
{
    /// <summary>
    /// Управляет панелью со списком всех разделов (предпочтений).
    /// </summary>
    public class ChaptersView : MonoBehaviour
    {
        [Header("UI Configuration")]
        [SerializeField] private GameObject chapterCellPrefab;
        [SerializeField] private Transform container;
        
        [Header("Dependencies")]
        [SerializeField] private UIButtonMainMenu uiButtonMainMenu;
        [SerializeField] private ChapterContentView chapterContentView; 

        private bool _isInitialized = false;
        
        #region Unity Lifecycle

        private async void OnEnable()
        {
            if (!_isInitialized)
            {
                await InitializeView();
                _isInitialized = true;
            }
        }
        
        #endregion

        #region Private Methods

        private async Task InitializeView()
        {
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }
            
            // TODO: Показать индикатор загрузки
            await ContentManager.Instance.LoadAllPreferencesAsync();
            // TODO: Скрыть индикатор загрузки
            
            var allPreferences = ContentManager.Instance.AllPreferences;
            if (allPreferences == null) return;
            
            foreach (var preference in allPreferences)
            {
                var cellGO = Instantiate(chapterCellPrefab, container);
                var cellData = cellGO.GetComponent<ChapterCellData>();

                if (cellData != null)
                {
                    cellData.TitleText.text = preference.Name;
                    // TODO: Загрузить иконку по URL 'preference.PhotoPath'
                    
                    cellData.CellButton.onClick.RemoveAllListeners();
                    cellData.CellButton.onClick.AddListener(() => OnChapterClicked(preference.Name, preference.PartitionId));
                }
            }
        }

        #endregion
        
        #region UI Callbacks

        private void OnChapterClicked(string chapterName, int partitionId)
        {
            if (uiButtonMainMenu == null || chapterContentView == null) return;
            
            uiButtonMainMenu.TransitionChapterPanel();
            chapterContentView.DisplayModelsForPartition(chapterName, partitionId);
        }
        
        #endregion
    }
}