using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Code.MainMenu
{
    public class Shop : MonoBehaviour
    {
        [Header("UI Elements")]
        public Image itemImage;
        public TMP_Text itemName;
        public TMP_Text itemPrice;
        public Image coinImg;
        public TMP_Text coinsText;

        public Button nextButton;
        public Button prevButton;
        public Button buyButton;
        public TMP_Text buyButtonText;

        [Header("Items")]
        public ShopItem[] items;

        private int _index;

        private void OnDestroy()
        {
            if (LanguageManager.Instance != null)
                LanguageManager.Instance.OnLanguageChanged -= ShowItem;
        }

        private void Start()
        {
            LanguageManager.Instance.OnLanguageChanged += ShowItem;

            nextButton.onClick.AddListener(NextItem);
            prevButton.onClick.AddListener(PrevItem);
            buyButton.onClick.AddListener(BuyOrEquipItem);

            ShowItem();
            UpdateCoinsUI();
        }

        private void NextItem()
        {
            _index = (_index + 1) % items.Length;
            ShowItem();
        }

        private void PrevItem()
        {
            _index--;
            if (_index < 0) _index = items.Length - 1;
            ShowItem();
        }

        private void ShowItem()
        {
            var item = items[_index];

            itemName.text = GetLocalizedItemName(item);

            itemImage.sprite = item.icon;

            bool purchased = PlayerPrefs.GetInt("item_" + item.itemId, 0) == 1;

            itemPrice.gameObject.SetActive(!purchased);
            coinImg.gameObject.SetActive(!purchased);

            if (!purchased)
                itemPrice.text = item.price.ToString();

            UpdateBuyButton();
            UpdateCoinsUI();
        }

        private void UpdateBuyButton()
        {
            string id = items[_index].itemId;
            bool purchased = PlayerPrefs.GetInt("item_" + id, 0) == 1;
            string eq = PlayerPrefs.GetString("equipped_item", "none");

            if (!purchased)
                buyButtonText.text = GetLocalizedText("buy");
            else
                buyButtonText.text = (eq == id ? GetLocalizedText("equipped") : GetLocalizedText("equip"));
        }

        private void BuyOrEquipItem()
        {
            var item = items[_index];
            string id = item.itemId;

            bool purchased = PlayerPrefs.GetInt("item_" + id, 0) == 1;

            if (!purchased)
            {
                int coins = GameSessionManager.Instance.totalCoins;

                if (coins < item.price)
                {
                    Debug.Log(GetLocalizedText("not_enough_coins"));
                    return;
                }

                GameSessionManager.Instance.totalCoins -= item.price;
                GameSessionManager.Instance.SavePlayerData();

                PlayerPrefs.SetInt("item_" + id, 1);
                Debug.Log(GetLocalizedText("purchased") + ": " + id);
            }
            else
            {
                PlayerPrefs.SetString("equipped_item", id);
                Debug.Log(GetLocalizedText("equipped") + ": " + id);
            }

            PlayerPrefs.Save();
            ShowItem();
        }

        private void UpdateCoinsUI()
        {
            coinsText.text = GameSessionManager.Instance.totalCoins.ToString();
        }

        private string GetLocalizedText(string key)
        {
            switch (LanguageManager.Instance.CurrentLanguage)
            {
                case LanguageManager.Language.Ukrainian:
                    return key switch
                    {
                        "buy" => "КУПИТИ",
                        "equip" => "ВДЯГНУТИ",
                        "equipped" => "ВДЯГНЕНО",
                        "not_enough_coins" => "Недостатньо монет!",
                        "purchased" => "КУПЛЕНО",
                        _ => key
                    };

                case LanguageManager.Language.English:
                    return key switch
                    {
                        "buy" => "BUY",
                        "equip" => "EQUIP",
                        "equipped" => "EQUIPPED",
                        "not_enough_coins" => "Not enough coins!",
                        "purchased" => "PURCHASED",
                        _ => key
                    };

                default:
                    return key;
            }
        }

        private string GetLocalizedItemName(ShopItem item)
        {
            return LanguageManager.Instance.CurrentLanguage switch
            {
                LanguageManager.Language.Ukrainian => item.nameUkr,
                LanguageManager.Language.English => item.nameEng,
                _ => item.itemName
            };
        }
    }
}
