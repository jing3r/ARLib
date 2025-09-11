using UnityEngine;
using UnityEngine.Networking;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ARLibrary
{
    /// <summary>
    /// Глобальный сервис для асинхронной загрузки и кэширования изображений по URL.
    /// </summary>
    public class ImageLoader : MonoBehaviour
    {
        #region Singleton
        
        public static ImageLoader Instance { get; private set; }
        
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
        
        #endregion

        private const string BaseUrl = "https://77-222-38-14.swtest.ru";
        private readonly Dictionary<string, Sprite> _spriteCache = new Dictionary<string, Sprite>();

        /// <summary>
        /// Асинхронно загружает спрайт по относительному URL.
        /// Если спрайт уже есть в кэше, возвращает его мгновенно.
        /// </summary>
        /// <param name="relativeUrl">Относительный путь к файлу (например, /uploads/file.png).</param>
        /// <returns>Загруженный спрайт или null в случае ошибки.</returns>
        public async Task<Sprite> GetSpriteAsync(string relativeUrl)
        {
            if (string.IsNullOrEmpty(relativeUrl)) return null;

            if (_spriteCache.ContainsKey(relativeUrl))
            {
                return _spriteCache[relativeUrl];
            }

            string fullUrl = BaseUrl + relativeUrl;
            
            using (var request = UnityWebRequestTexture.GetTexture(fullUrl))
            {
                var operation = request.SendWebRequest();
                while (!operation.isDone)
                {
                    await Task.Yield();
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Texture2D texture = DownloadHandlerTexture.GetContent(request);
                    if (texture != null)
                    {
                        var rect = new Rect(0, 0, texture.width, texture.height);
                        var pivot = new Vector2(0.5f, 0.5f);
                        Sprite sprite = Sprite.Create(texture, rect, pivot);
                        
                        _spriteCache[relativeUrl] = sprite;
                        return sprite;
                    }
                }
                else
                {
                    Debug.LogWarning($"Не удалось загрузить изображение по URL: {fullUrl} | Ошибка: {request.error}");
                }
            }
            return null;
        }
    }
}