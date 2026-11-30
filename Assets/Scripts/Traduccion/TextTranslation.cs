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

    void ChangeLang() 
    {
        _myText.text = _localization.GetTranslate(_id);
    }
    private void OnDestroy()
    {
        _localization.OnUpdate -= ChangeLang;
    }
}
