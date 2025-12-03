using Code.MainMenu;
using UnityEngine;

namespace Code.GameProcess
{
    public class CharacterEquipManager : MonoBehaviour
    {
        [Header("List of all skins on character")]
        public GameObject[] skinObjects;
        public ShopItem[] shopItems;

        private void Start()
        {
            EquipSavedItem();
        }

        public void EquipSavedItem()
        {
            string savedId = PlayerPrefs.GetString("equipped_item", shopItems[0].itemId);

            EquipById(savedId);
        }

        public void EquipById(string itemId)
        {
            foreach (var skin in skinObjects)
                skin.SetActive(false);
            
            for (int i = 0; i < shopItems.Length; i++)
            {
                if (shopItems[i].itemId != itemId) continue;
                skinObjects[i].SetActive(true);
                PlayerPrefs.SetString("equipped_item", itemId);
                return;
            }

            Debug.LogWarning("EquipById: не знайдено itemId -> " + itemId);
        }
    }
}