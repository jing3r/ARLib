using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Threading.Tasks;
using ARLibrary.ApiService;
using TMPro;

namespace ARLibrary
{
    /// <summary>
    /// Отображает список рекомендованных моделей.
    /// Данные берутся из ContentManager, который уже должен быть заполнен.
    /// </summary>
    public class RecommendedView : MonoBehaviour
    {
        [Header("UI Configuration")]
        [SerializeField] private GameObject modelCellPrefab;
        [SerializeField] private Transform container;

        #region Unity Lifecycle

        private void OnEnable()
        {
            DisplayModels(ContentManager.Instance.AllModels);
        }
        
        #endregion

        #region Private Methods

        /// <summary>
        /// Очищает контейнер и создает ячейки для переданного списка моделей.
        /// </summary>
        private void DisplayModels(List<Model> modelsToDisplay)
        {
            foreach (Transform child in container)
            {
                Destroy(child.gameObject);
            }

            if (modelsToDisplay == null)
            {
                Debug.LogWarning("Список моделей для отображения пуст.");
                return;
            }

            foreach (var model in modelsToDisplay)
            {
                var cellGO = Instantiate(modelCellPrefab, container);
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
            Debug.Log($"Выбрана модель с ID: {modelId} из 'Рекомендуемого'");
            IndexStorage.instance.idObject = modelId;
            // TODO: Переход на AR-сцену
        }
        
        #endregion
    }
}