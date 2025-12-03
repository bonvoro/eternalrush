using UnityEngine;

namespace Code.MainMenu
{
    [CreateAssetMenu(fileName = "NewShopItem", menuName = "Shop/Shop Item")]
    public class ShopItem : ScriptableObject
    {
        [Header("Visuals")]
        public string itemId;
        public string nameEng;
        public string nameUkr;
        public string itemName;
        public Sprite icon;

        [Header("Price")]
        public int price;

        [Header("Prefab to Equip")]
        public GameObject characterPrefab; 
    }
}