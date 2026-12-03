using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Datos de un personaje (skin) de la store. Se crea desde Assets > Create > Characters > Character.
/// Los assets tienen que estar dentro de una carpeta Resources/Characters para que
/// la Main Scene pueda encontrar el personaje elegido.
/// </summary>
[CreateAssetMenu(fileName = "New Character", menuName = "Characters/Character")]
public class CharacterSO : ScriptableObject
{
    [Tooltip("Identificador unico, se usa para guardar si esta comprado y cual esta seleccionado")]
    public string id;
    public string skinName;
    [TextArea(2, 5)]
    [Tooltip("Descripcion que se muestra en la store al tocar Desc.")]
    public string desc;

    [Tooltip("Modelo del personaje (se muestra en la store y se pone en el Player)")]
    public GameObject skinPrefab;

    [Tooltip("Bala que dispara el GunController del Player con este personaje (Bullet o LobbingBullet)")]
    public BulletType bulletType = BulletType.Bullet;

    [Tooltip("Cuantas monedas cuesta desbloquearlo en la store")]
    public float price = 50f;

    [Tooltip("Si esta marcado, el personaje ya viene desbloqueado (personaje base)")]
    public bool unlockedByDefault;

    [Header("Traduccion (IDs de la hoja de localizacion)")]
    [Tooltip("ID del nombre en la hoja. Si esta vacio o no existe, se usa skinName")]
    public string nameKey;
    [Tooltip("ID de la descripcion en la hoja. Si esta vacio o no existe, se usa desc")]
    public string descKey;

    public bool IsUnlocked
    {
        get
        {
            if (unlockedByDefault) return true;
            var unlocked = SaveManager.LastLoadedGameData.unlockedItems;
            return unlocked != null && unlocked.Contains(id);
        }
    }

    public void Unlock()
    {
        var data = SaveManager.LastLoadedGameData;
        if (data.unlockedItems == null) data.unlockedItems = new List<string>();
        if (data.unlockedItems.Contains(id)) return;

        data.unlockedItems.Add(id);
        SaveManager.Save();
    }
}
