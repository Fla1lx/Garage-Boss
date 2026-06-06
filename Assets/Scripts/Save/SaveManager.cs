using UnityEngine;

namespace GarageBoss.Save
{
    public sealed class SaveManager : MonoBehaviour
    {
        private const string SaveKey = "GarageBoss.SaveData.v1";

        public bool HasSave => PlayerPrefs.HasKey(SaveKey);

        public SaveData Load(int startingMoney, int initialQueueCapacity)
        {
            if (!HasSave)
            {
                return SaveData.CreateNew(startingMoney, initialQueueCapacity);
            }

            string json = PlayerPrefs.GetString(SaveKey);
            if (string.IsNullOrWhiteSpace(json))
            {
                return SaveData.CreateNew(startingMoney, initialQueueCapacity);
            }

            SaveData data = JsonUtility.FromJson<SaveData>(json);
            if (data == null)
            {
                return SaveData.CreateNew(startingMoney, initialQueueCapacity);
            }

            data.Sanitize(startingMoney, initialQueueCapacity);
            return data;
        }

        public void Save(SaveData saveData)
        {
            if (saveData == null)
            {
                return;
            }

            string json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public void DeleteSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }
    }
}
