using UnityEngine;

namespace _Game.Code.PersistenceProgress
{
    public class PrefsPlayerRepository : IPlayerRepository
    {
        private const string PlayerDataKey = "PlayerData";

        public void SavePlayerData(PlayerData playerData)
        {
            PlayerPrefs.SetString(PlayerDataKey, JsonUtility.ToJson(playerData));
            PlayerPrefs.Save();
        }

        public PlayerData LoadPlayerData()
        {
            string json = PlayerPrefs.GetString(PlayerDataKey);

            return JsonUtility.FromJson<PlayerData>(json) ?? new PlayerData();
        }
    }
}