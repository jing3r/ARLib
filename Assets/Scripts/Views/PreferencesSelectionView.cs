using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using ARLibrary.ApiService;

namespace ARLibrary
{
    /// <summary>
    /// Управляет экраном первоначального выбора предпочтений.
    /// Инициирует загрузку контента на основе выбора пользователя.
    /// </summary>
    public class PreferencesSelectionView : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Список родительских GameObject'ов для кнопок-предпочтений.")]
        [SerializeField] private List<GameObject> preferenceButtonParents;
        [SerializeField] private Button continueButton;
        
        [Header("Scene Objects")]
        [Tooltip("Ссылка на корневой GameObject главного меню, который нужно активировать.")]
        [SerializeField] private GameObject mainMenuRootObject;

        private readonly Dictionary<UIPreferensesButton, int> _buttonToPartitionIdMap = new Dictionary<UIPreferensesButton, int>();
        private readonly HashSet<int> _selectedPartitionIds = new HashSet<int>();

        #region Unity Lifecycle
        
        private async void Awake()
        {
            if (mainMenuRootObject != null)
                mainMenuRootObject.SetActive(false);

            continueButton.onClick.RemoveAllListeners();
            continueButton.onClick.AddListener(OnContinueClicked);

            await PopulateButtons();
        }
        
        #endregion

        #region Initialization

        private async Task PopulateButtons()
        {
            // TODO: Показать индикатор загрузки
            await ContentManager.Instance.LoadAllPreferencesAsync();
            var allPreferences = ContentManager.Instance.AllPreferences;
            // TODO: Скрыть индикатор загрузки

            if (allPreferences == null) return;
            
            for (int i = 0; i < preferenceButtonParents.Count; i++)
            {
                var parentObject = preferenceButtonParents[i];
                var buttonComponent = parentObject.GetComponentInChildren<UIPreferensesButton>();

                if (buttonComponent == null)
                {
                    Debug.LogWarning($"В объекте {parentObject.name} не найден компонент UIPreferensesButton.", parentObject);
                    parentObject.SetActive(false);
                    continue;
                }

                if (i < allPreferences.Count)
                {
                    var preference = allPreferences[i];
                    parentObject.SetActive(true);
                    buttonComponent.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = preference.Name;
                    
                    _buttonToPartitionIdMap[buttonComponent] = preference.PartitionId;
                    
                    buttonComponent.GetComponent<Button>().onClick.AddListener(() => OnPreferenceClicked(preference.PartitionId));
                }
                else
                {
                    parentObject.SetActive(false);
                }
            }
        }
        
        #endregion

        #region UI Callbacks

        private void OnPreferenceClicked(int partitionId)
        {
            if (_selectedPartitionIds.Contains(partitionId))
                _selectedPartitionIds.Remove(partitionId);
            else
                _selectedPartitionIds.Add(partitionId);
        }
        
        public async void OnContinueClicked()
        {
            // TODO: Показать полноэкранный индикатор загрузки
            continueButton.interactable = false;

            var selectedIdsList = _selectedPartitionIds.ToList();
            ContentManager.Instance.SetUserPreferences(selectedIdsList);
            
            if (!string.IsNullOrEmpty(ARLibrary.ApiService.ApiService.Instance.ActiveUserToken))
            {
                var _ = ARLibrary.ApiService.ApiService.Instance.SavePreferencesAsync(selectedIdsList);
            }
            
            await ContentManager.Instance.LoadContentBasedOnPreferences();

            // TODO: Скрыть индикатор загрузки
            
            if (mainMenuRootObject != null)
                mainMenuRootObject.SetActive(true);
            
            gameObject.SetActive(false);
        }
        
        #endregion
    }
}