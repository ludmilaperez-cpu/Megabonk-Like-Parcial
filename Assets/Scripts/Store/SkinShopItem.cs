using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Una tarjeta de personaje en la store. Estados:
/// - No comprado: se ven Buy y Prize.
/// - Comprado sin seleccionar: aparece "Seleccionar" arriba de Buy y Prize.
/// - Seleccionado: aparece "Seleccionado" arriba de todo.
/// </summary>
public class SkinShopItem : MonoBehaviour
{
    [SerializeField] CharacterSO skin;
    [SerializeField] Button buyButton;
    [SerializeField] TextMeshProUGUI priceText;
    [Tooltip("Panel Prize. Si esta vacio se usa el padre de Price Text")]
    [SerializeField] GameObject pricePanel;
    [Tooltip("Opcional: muestra el nombre del personaje")]
    [SerializeField] TextMeshProUGUI nameText;
    [Tooltip("Boton que aparece arriba de Buy y Prize cuando el personaje ya esta comprado")]
    [SerializeField] Button selectButton;
    [Tooltip("Panel que aparece arriba de todo cuando este personaje es el elegido")]
    [SerializeField] GameObject selectedPanel;
    [Tooltip("Boton Desc. de la tarjeta")]
    [SerializeField] Button descButton;
    [Tooltip("Panel unico de detalle que se comparte con los items")]
    [SerializeField] ItemDetailPanel detailPanel;
    [Tooltip("Vista del modelo 3D en el centro de la tarjeta")]
    [SerializeField] SkinPreview preview;

    private void Awake()
    {
        if (buyButton != null) buyButton.onClick.AddListener(Buy);
        if (selectButton != null) selectButton.onClick.AddListener(Select);
        if (descButton != null) descButton.onClick.AddListener(ShowDetail);
        if (pricePanel == null && priceText != null) pricePanel = priceText.transform.parent.gameObject;
    }

    private void Start()
    {
        if (preview != null && skin != null) preview.Show(skin.skinPrefab);
    }

    private void OnEnable()
    {
        EventManager.OnCoinsChanged += OnCoinsChanged;
        CharacterShop.OnCharactersChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        EventManager.OnCoinsChanged -= OnCoinsChanged;
        CharacterShop.OnCharactersChanged -= Refresh;
    }

    private void OnCoinsChanged(float _) => Refresh();

    public void Buy()
    {
        if (skin == null) return;
        CharacterShop.TryBuy(skin);
    }

    public void Select()
    {
        if (skin == null) return;
        CharacterShop.Select(skin);
    }

    public void ShowDetail()
    {
        if (skin == null || detailPanel == null) return;
        detailPanel.Show(skin.nameKey, skin.skinName, skin.descKey, skin.desc);
    }

    private void Refresh()
    {
        if (skin == null) return;

        bool owned = skin.IsUnlocked;
        bool selected = CharacterShop.IsSelected(skin);

        if (nameText != null) nameText.text = skin.skinName;
        if (priceText != null) priceText.text = Mathf.RoundToInt(skin.price).ToString();
        if (buyButton != null)
        {
            buyButton.gameObject.SetActive(!owned); // ya comprado: Buy y Prize desaparecen
            buyButton.interactable = CharacterShop.CanAfford(skin);
        }
        if (pricePanel != null) pricePanel.SetActive(!owned);
        if (selectButton != null) selectButton.gameObject.SetActive(owned && !selected);
        if (selectedPanel != null) selectedPanel.SetActive(selected);
    }
}
