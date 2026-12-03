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

    // Lo que se esta mostrando (claves de traduccion + texto de respaldo)
    string nameKey, nameFallback, descKey, descFallback;
    bool hasContent;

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
        Show(item.nameKey, item.itemName, item.descKey, item.desc);
    }

    // Sirve para cualquier cosa con nombre y descripcion (items, personajes...)
    public void Show(string nameKey, string name, string descKey, string desc)
    {
        this.nameKey = nameKey;
        nameFallback = name;
        this.descKey = descKey;
        descFallback = desc;
        hasContent = true;
        Refresh();
        gameObject.SetActive(true);
    }

    public void Hide() => gameObject.SetActive(false);

    // Es un solo texto compartido: se vuelve a escribir cada vez que se abre un item
    // o cuando cambia el idioma con el panel abierto.
    private void Refresh()
    {
        if (!hasContent) return;
        nameText.text = Translate(nameKey, nameFallback);
        descText.text = Translate(descKey, descFallback);
    }

    // Usa la traduccion si existe; si no, el texto que tiene el ScriptableObject
    private string Translate(string key, string fallback)
    {
        if (localization != null && localization.TryGetTranslate(key, out var translated))
            return translated;
        return fallback;
    }
}
