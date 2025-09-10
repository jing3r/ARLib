using System.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;
using ARLibrary.ApiService;

namespace ARLibrary
{
    /// <summary>
    /// Хранит и управляет контентом, загруженным с сервера (разделы, модели и т.д.).
    /// Реализован как синглтон для глобального доступа к кэшированным данным.
    /// </summary>
    public class ContentManager : MonoBehaviour
    {
        public static ContentManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public List<Preference> AllPreferences { get; private set; }

        /// <summary>
        /// Загружает список предпочтений с сервера, если он еще не был загружен.
        /// </summary>
        public async Task LoadAllPreferencesAsync()
        {
            if (AllPreferences != null) return;

            AllPreferences = await ARLibrary.ApiService.ApiService.Instance.GetPreferencesAsync();

            if (AllPreferences == null)
            {
                AllPreferences = new List<Preference>();
            }
        }
    }
}