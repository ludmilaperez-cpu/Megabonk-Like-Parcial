using System;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using static System.Net.WebRequestMethods;


public enum Language 
{
    Spanish,
    English
}
public class Localization : MonoBehaviour
{
    [SerializeField] string _WebUrl = "https://docs.google.com/spreadsheets/d/e/2PACX-1vTC7HYDiBcFuixFIYAKAWhBnSyaLLcexeS2xL-dA27zQDHFEf9_sD93ITudsxJy6wJoMzThPIfqtxAU/pub?output=csv";

    [SerializeField] Language _CurrentLanguage;

    Dictionary<Language, Dictionary<string, string>> _languageCodex;

    public event Action OnUpdate = delegate { };


    // Clave donde se guarda el idioma elegido, asi se mantiene entre escenas y entre partidas
    const string LANGUAGE_KEY = "idioma";

    public Language CurrentLanguage => _CurrentLanguage;

    private void Awake()
    {
        // Si el jugador ya eligio un idioma (en esta u otra escena) se usa ese;
        // si no, queda el que esta puesto en el inspector.
        if (PlayerPrefs.HasKey(LANGUAGE_KEY))
        {
            int saved = PlayerPrefs.GetInt(LANGUAGE_KEY);
            if (Enum.IsDefined(typeof(Language), saved)) _CurrentLanguage = (Language)saved;
        }

        StartCoroutine(DownloadCSV(_WebUrl));
    }

    IEnumerator DownloadCSV(string url) 
    {
        var www = new UnityWebRequest(url);

        www.downloadHandler = new DownloadHandlerBuffer();
        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.Success)
        {
            Debug.LogWarning("Descarga por web");
            var result = www.downloadHandler.text;

            _languageCodex = LanguageSplit.LoadCSV(result, "web");
        }
        else 
        {
            Debug.LogWarning("Descarga por disco");

        }

        OnUpdate();
    }

    // Se llama cuando cambias el campo en el inspector (tambien durante el Play)
    private void OnValidate()
    {
        if (Application.isPlaying && _languageCodex != null) OnUpdate();
    }

    // Para cambiar el idioma desde codigo (por ejemplo desde un boton de opciones)
    public void SetLanguage(Language language)
    {
        _CurrentLanguage = language;
        PlayerPrefs.SetInt(LANGUAGE_KEY, (int)language);
        PlayerPrefs.Save();
        OnUpdate();
    }

    // Devuelve true solo si la clave existe en el idioma actual (sirve para tener un texto de respaldo)
    public bool TryGetTranslate(string ID, out string result)
    {
        result = null;
        if (string.IsNullOrEmpty(ID) || _languageCodex == null) return false;
        if (!_languageCodex.TryGetValue(_CurrentLanguage, out var idsDictionary)) return false;
        return idsDictionary.TryGetValue(ID, out result) && !string.IsNullOrEmpty(result);
    }

    public string GetTranslate(string ID)
    {
        if (_languageCodex == null) return ID;

        if (!_languageCodex.TryGetValue(_CurrentLanguage, out var idsDictionary)) return ID;

        idsDictionary.TryGetValue(ID, out var result);

        return result ?? ID;
    }
}
