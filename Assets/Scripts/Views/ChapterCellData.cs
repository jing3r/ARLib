using UnityEngine;
using TMPro;
using UnityEngine.UI;

namespace ARLibrary
{
    /// <summary>
    /// Компонент-контейнер для UI-элементов внутри префаба ячейки раздела.
    /// Упрощает доступ к дочерним элементам.
    /// </summary>
    public class ChapterCellData : MonoBehaviour
    {
        [field: SerializeField] public TextMeshProUGUI TitleText { get; private set; }
        [field: SerializeField] public Image IconImage { get; private set; }
        [field: SerializeField] public Button CellButton { get; private set; }
    }
}