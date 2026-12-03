using System;
using UnityEngine;

/// <summary>
/// Reglas de compra y seleccion de personajes (mismo sistema que ItemShop).
/// Lo comprado va a SaveData.unlockedItems y el personaje elegido a SaveData.selectedCharacter.
/// </summary>
public static class CharacterShop
{
    // Carpeta dentro de Resources donde estan los CharacterSO
    const string RESOURCES_PATH = "Characters";

    public static event Action OnCharactersChanged;

    static CharacterSO[] all;
    public static CharacterSO[] All
    {
        get
        {
            if (all == null) all = Resources.LoadAll<CharacterSO>(RESOURCES_PATH);
            return all;
        }
    }

    public static bool CanAfford(CharacterSO character) => SaveManager.LastLoadedGameData.coins >= character.price;

    public static bool TryBuy(CharacterSO character)
    {
        if (character.IsUnlocked) return false;

        var data = SaveManager.LastLoadedGameData;
        if (data.coins < character.price) return false;

        character.Unlock();
        EventManager.RaiseCoinsChanged(data.coins - character.price);
        OnCharactersChanged?.Invoke();
        return true;
    }

    /// <summary>
    /// Personaje elegido. Si no hay ninguno guardado (partida nueva) o el guardado ya no es valido,
    /// devuelve el personaje base (unlockedByDefault).
    /// </summary>
    public static CharacterSO GetSelected()
    {
        string selectedId = SaveManager.LastLoadedGameData.selectedCharacter;
        CharacterSO fallback = null;

        foreach (var character in All)
        {
            if (character == null) continue;
            if (character.id == selectedId && character.IsUnlocked) return character;
            if (fallback == null && character.unlockedByDefault) fallback = character;
        }

        if (fallback == null && All.Length > 0) fallback = All[0];
        return fallback;
    }

    public static bool IsSelected(CharacterSO character) => character != null && GetSelected() == character;

    public static void Select(CharacterSO character)
    {
        if (character == null || !character.IsUnlocked) return;

        SaveManager.LastLoadedGameData.selectedCharacter = character.id;
        SaveManager.Save();
        OnCharactersChanged?.Invoke();
    }

    public static void NotifyChanged() => OnCharactersChanged?.Invoke();
}
