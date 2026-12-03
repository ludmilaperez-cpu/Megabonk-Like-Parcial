using UnityEngine;

/// <summary>
/// Va en el Player de la Main Scene. Al empezar pone el modelo y la bala del arma del personaje
/// que se eligio en la store (CharacterShop.GetSelected()).
/// Si el Player ya tiene un modelo puesto en la escena (Default Model), el nuevo modelo
/// toma su misma posicion, rotacion y escala, y el de la escena se apaga.
/// </summary>
public class PlayerSkinLoader : MonoBehaviour
{
    [Tooltip("Modelo que ya esta puesto como hijo del Player en la escena")]
    [SerializeField] Transform defaultModel;
    [Tooltip("Personaje al que corresponde ese modelo. Si es el elegido, se deja el de la escena tal cual")]
    [SerializeField] CharacterSO defaultCharacter;

    [Header("Solo si no hay Default Model")]
    [Tooltip("Ajuste del modelo respecto del Player (ej: bajarlo para que pise el piso)")]
    [SerializeField] Vector3 modelOffset;
    [SerializeField] Vector3 modelRotation;
    [SerializeField] float modelScale = 1f;

    [Header("Arma")]
    [Tooltip("Arma del Player en la escena (con GunController). Se le setea la bala del personaje elegido")]
    [SerializeField] GameObject defaultWeapon;

    public CharacterSO Character { get; private set; }
    public GameObject Model { get; private set; }

    private void Awake()
    {
        Character = CharacterShop.GetSelected();
        if (Character == null)
        {
            Debug.LogWarning("[PlayerSkinLoader] No hay CharacterSO en Resources/Characters");
            return;
        }

        LoadModel();
        LoadWeapon();
    }

    private void LoadModel()
    {
        // El personaje elegido es el que ya esta en la escena: no hay nada que cambiar
        if (Character == defaultCharacter && defaultModel != null)
        {
            Model = defaultModel.gameObject;
            return;
        }

        if (Character.skinPrefab == null) return;

        if (defaultModel != null)
        {
            Model = Instantiate(Character.skinPrefab, defaultModel.parent);
            Model.transform.localPosition = defaultModel.localPosition;
            Model.transform.localRotation = defaultModel.localRotation;
            Model.transform.localScale = defaultModel.localScale;

            // Si el .fbx tiene el modelo corrido de su origen, lo ponemos donde estaba el de la escena:
            // mismo centro y los pies a la misma altura
            Bounds target = ModelUtils.GetBounds(defaultModel);
            ModelUtils.PlaceFeetAt(Model.transform, new Vector3(target.center.x, target.min.y, target.center.z));

            defaultModel.gameObject.SetActive(false);
        }
        else
        {
            Model = Instantiate(Character.skinPrefab, transform);
            Model.transform.localPosition = modelOffset;
            Model.transform.localRotation = Quaternion.Euler(modelRotation);
            Model.transform.localScale = Vector3.one * modelScale;
            ModelUtils.PlaceFeetAt(Model.transform, transform.TransformPoint(modelOffset));
        }

        Model.name = Character.skinPrefab.name;

        // El CharacterController del Player ya choca: el modelo es solo visual
        foreach (var col in Model.GetComponentsInChildren<Collider>()) col.enabled = false;
    }

    private void LoadWeapon()
    {
        // El GunController dispara la bala del personaje elegido (Furrita: Bullet, FurritaAlien: LobbingBullet)
        GunController gun = defaultWeapon != null ? defaultWeapon.GetComponentInChildren<GunController>(true) : GetComponentInChildren<GunController>(true);
        if (gun != null) gun.BulletType = Character.bulletType;
        else Debug.LogWarning("[PlayerSkinLoader] No se encontro un GunController en el Player para setear la bala");
    }
}
