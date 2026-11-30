using TMPro;
using UnityEngine;

/// <summary>
/// Dropdown de idioma para el menu de opciones. Las opciones del dropdown van en el mismo
/// orden que el enum Language (0 = Spanish, 1 = English). Al elegir una se guarda y se
/// aplica en toda la UI, y como queda guardada, la siguiente escena arranca con ese idioma.
/// </summary>
[RequireComponent(typeof(TMP_Dropdown))]
public class LanguageDropdown : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown _dropdown;
    [SerializeField] private Localization _localization;

    private void Awake()
    {
        if (_dropdown == null) _dropdown = GetComponent<TMP_Dropdown>();
        if (_localization == null) _localization = FindFirstObjectByType<Localization>();
    }

    private void OnEnable()
    {
        if (_localization == null) return;
        _dropdown.onValueChanged.AddListener(OnValueChanged);
        _localization.OnUpdate += Refresh;
        Refresh();
    }

    private void Start()
    {
        // Localization.Awake puede correr despues de nuestro OnEnable: volvemos a leer el idioma
        Refresh();
    }

    private void OnDisable()
    {
        if (_dropdown != null) _dropdown.onValueChanged.RemoveListener(OnValueChanged);
        if (_localization != null) _localization.OnUpdate -= Refresh;
    }

    private void OnValueChanged(int index)
    {
        _localization.SetLanguage((Language)index);
    }

    // Muestra el idioma actual en el dropdown sin volver a disparar el cambio
    private void Refresh()
    {
        if (_localization == null) return;
        _dropdown.SetValueWithoutNotify((int)_localization.CurrentLanguage);
    }
}
