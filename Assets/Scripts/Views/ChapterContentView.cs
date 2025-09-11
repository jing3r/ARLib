using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Threading.Tasks;
using ARLibrary.ApiService;
using TMPro;

namespace ARLibrary
{
    /// <summary>
    /// Управляет панелью, отображающей содержимое одного выбранного раздела.
    /// </summary>
    public class ChapterContentView : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private TextMeshProUGUI chapterTitle;
        [SerializeField] private Transform cellParentPool;
        
        [Header("Prefabs")]
        [SerializeField] private GameObject modelCellPrefab;

        private int _currentPartitionId = -1;
        
        #region Public Methods

        /// <summary>
        /// Главный метод, вызываемый извне для отображения моделей конкретного раздела.
        /// </summary>
        public void DisplayModelsForPartition(string title, int partitionId)
        {
            if (_currentPartitionId == partitionId && cellParentPool.childCount > 0)
            {
                return; // Раздел уже отображается
            }

            _currentPartitionId = partitionId;
            chapterTitle.text = title;
            
            foreach (Transform child in cellParentPool)
            {
                Destroy(child.gameObject);
            }

            // TODO: Показать индикатор загрузки
            ContentManager.Instance.LoadModelsForPartition(partitionId, OnModelsLoaded);
        }
        
        #endregion

        #region Private Methods

        /// <summary>
        /// Коллбэк, который выполняется после загрузки моделей для раздела.
        /// </summary>
        private void OnModelsLoaded()
        {
            // TODO: Скрыть индикатор загрузки
            
            if (ContentManager.Instance.ModelsByPartition.TryGetValue(_currentPartitionId, out List<Model> models))
            {
                foreach (var model in models)
                {
                    var cellGO = Instantiate(modelCellPrefab, cellParentPool);
                    var cellData = cellGO.GetComponent<ModelCellData>();

                    if (cellData != null)
                    {
                        cellData.TitleText.text = model.Name;
                        var _ = SetIconAsync(cellData.IconImage, model.ImagePath);
                        cellData.CellButton.onClick.RemoveAllListeners();
                        cellData.CellButton.onClick.AddListener(() => OnModelClicked(model.Id));
                    }
                }
            }
        }

        private async Task SetIconAsync(Image targetImage, string url)
        {
            if (targetImage == null || string.IsNullOrEmpty(url)) return;
            
            Sprite loadedSprite = await ImageLoader.Instance.GetSpriteAsync(url);
            
            if (targetImage != null && loadedSprite != null) 
            {
                targetImage.sprite = loadedSprite;
            }
        }
        
        #endregion

        #region UI Callbacks

        private void OnModelClicked(int modelId)
        {
            Debug.Log($"Выбрана модель с ID: {modelId} из раздела '{chapterTitle.text}'");
            IndexStorage.instance.idObject = modelId;
            // TODO: Переход на AR-сцену
        }
        
        #endregion
    }
}