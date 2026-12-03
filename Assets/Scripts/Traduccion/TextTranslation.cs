using UnityEngine;
using TMPro;

public class TextTranslation : MonoBehaviour
{
    [SerializeField] Localization _localization;
    [SerializeField] string _id;
    [SerializeField] TMP_Text _myText;
    private void Awake()
    {
        _localization.OnUpdate += ChangeLang;
    }

    // Si el objeto estaba apagado cuando se descargo la hoja (ej: el panel "Seleccionado"),
    // se perdio el aviso de OnUpdate: al prenderse se traduce con el idioma actual
    private void OnEnable()
    {
        ChangeLang();
    }

    void ChangeLang()
    {
        // Si la clave todavia no esta en la hoja, deja el texto que ya tiene el objeto
        if (_localization.TryGetTranslate(_id, out var translated)) _myText.text = translated;
    }
    private void OnDestroy()
    {
        _localization.OnUpdate -= ChangeLang;
    }
}
