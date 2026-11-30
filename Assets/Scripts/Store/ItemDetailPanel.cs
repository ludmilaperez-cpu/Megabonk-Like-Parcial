using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemDetailPanel : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI nameText;
    [SerializeField] TextMeshProUGUI descText;
    [SerializeField] Button closeButton;
    [Tooltip("Para traducir el nombre y la descripcion segun el idioma elegido")]
    [SerializeField] Localization localization;

    ItemSO currentItem;

    private void Awake()
    {
        if (closeButton != null) closeButton.onClick.AddListener(Hide);
    }

    private void OnEnable()
    {
        if (localization != null) localization.OnUpdate += Refresh;
    }

    private void OnDisable()
    {
        if (localization != null) localization.OnUpdate -= Refresh;
    }

    public void Show(ItemSO item)
    {
        currentItem = item;
        Refresh();
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    // Es un solo texto compartido: se vuelve a escribir cada vez que se abre un item
    // o cuando cambia el idioma con el panel abierto.
    private void Refresh()
    {
        if (currentItem == null) return;
        nameText.text = Translate(currentItem.nameKey, currentItem.itemName);
        descText.text = Translate(currentItem.descKey, currentItem.desc);
    }

    // Usa la traduccion si existe; si no, el texto que tiene el ScriptableObject
    private string Translate(string key, string fallback)
    {
        if (localization != null && localization.TryGetTranslate(key, out var translated))
            return translated;
        return fallback;
    }
}
