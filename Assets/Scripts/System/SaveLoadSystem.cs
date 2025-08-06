using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
// using Unity.VisualScripting; // не используется?
// using UnityEngine.UI;
using UnityEngine;

namespace ARLibrary
{
    public class SaveLoadSystem : MonoBehaviour
    {
        [SerializeField, Header("Настройки сохранения")]
        private string savePath;

        private string fileName = "UserData.json";

        public UserData data;

        private void Awake()
        {
            // Используем persistentDataPath для сохранения данных пользователя на всех платформах
            savePath = Path.Combine(Application.persistentDataPath, fileName);
        }

        // Сохраняет данные пользователя в локальный файл.
        // --- TODO: Backend Integration ---
        // Эта функция предназначена для ЛОКАЛЬНОГО сохранения.
        // Для реальной регистрации и работы с пользователями потребуется взаимодействие с сервером.
        // Логика сохранения/загрузки здесь может быть использована для кэширования или оффлайн-режима,
        // но не заменяет серверную базу данных.
        public void SaveToFile(string name, int age, string email, string password)
        {
            User newUser = new User();
            newUser.userName = name;
            newUser.userAge = age;
            newUser.userEmail = email;
            newUser.passwordUser = password;

            if (data == null)
            {
                data = new UserData();
            }
            if (data.user == null)
            {
                data.user = new List<User>();
            }

            data.user.Add(newUser);

            string json = JsonUtility.ToJson(data, true);

            try
            {
                File.WriteAllText(savePath, json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Error saving user data to {savePath}: {e.Message}");
            }
        }

        // Загружает данные пользователя из локального файла.
        public void LoadFromFile()
        {
            if (!File.Exists(savePath))
            {
                 // Инициализируем пустые данные, если файл не найден, чтобы избежать NRE
                data = new UserData { user = new List<User>() };
                return;
            }

            try
            {
                string json = File.ReadAllText(savePath);
                data = JsonUtility.FromJson<UserData>(json);
                // В случае успешной загрузки, data и data.user будут заполнены

            }
            catch (Exception e)
            {
                Debug.LogError($"Error loading user data from {savePath}: {e.Message}");
                 // В случае ошибки загрузки, убедиться, что data и user не null
                 if(data == null) data = new UserData();
                 if(data.user == null) data.user = new List<User>();
            }
        }

        // Метод для удаления файла с локальными данными пользователя (для отладки или очистки)
        public void DeleteSavedDataFile()
        {
            if (File.Exists(savePath))
            {
                try
                {
                    File.Delete(savePath);
                    data = new UserData { user = new List<User>() }; // Сбросить данные в памяти
                }
                catch (Exception e)
                {
                    Debug.LogError($"Error deleting saved data file {savePath}: {e.Message}");
                }
            }
        }
    }
}