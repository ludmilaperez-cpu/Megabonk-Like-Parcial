using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Muestra un modelo 3D dentro de un RawImage de la UI. Crea una copia del modelo lejos de la escena,
/// una camara que solo lo mira a el y una RenderTexture que se dibuja en el RawImage.
/// Manteniendo apretado el mouse (o el dedo) y arrastrando, el modelo gira.
/// </summary>
[RequireComponent(typeof(RawImage))]
public class SkinPreview : MonoBehaviour, IDragHandler
{
    [SerializeField] float rotateSpeed = 0.5f;
    [SerializeField] int textureSize = 512;
    [Tooltip("Grados que gira el modelo al aparecer (180 = mirando a la camara)")]
    [SerializeField] float startRotation = 180f;
    [Tooltip("Cuanto espacio deja alrededor del modelo (1 = justo)")]
    [SerializeField] float padding = 1.15f;
    [SerializeField] float fieldOfView = 30f;
    [SerializeField] Color background = new Color(0f, 0f, 0f, 0f);

    // Cada preview usa su propio "escenario" lejos de todo, separado de los demas
    static readonly Vector3 StageOrigin = new Vector3(0f, -1000f, 0f);
    static int stageCount;

    RawImage rawImage;
    GameObject stage;
    Transform pivot;
    Transform model;
    Camera previewCamera;
    RenderTexture renderTexture;
    Canvas[] parentCanvases;

    private void Awake()
    {
        rawImage = GetComponent<RawImage>();
        parentCanvases = GetComponentsInParent<Canvas>(true);
    }

    public void Show(GameObject prefab)
    {
        Clear();
        if (prefab == null)
        {
            rawImage.enabled = false;
            return;
        }

        stage = new GameObject($"SkinPreviewStage_{name}");
        stage.transform.position = StageOrigin + Vector3.right * 50f * stageCount++;

        // El modelo va dentro de un "pivot" que esta en su centro: se gira el pivot,
        // asi el modelo gira sobre si mismo aunque su origen en el .fbx este corrido
        pivot = new GameObject("Pivot").transform;
        pivot.SetParent(stage.transform, false);

        model = Instantiate(prefab, pivot).transform;
        model.localPosition = Vector3.zero;
        model.localRotation = Quaternion.identity;
        foreach (var behaviour in model.GetComponentsInChildren<MonoBehaviour>()) behaviour.enabled = false;
        foreach (var col in model.GetComponentsInChildren<Collider>()) col.enabled = false;

        ModelUtils.PlaceFeetAt(model, pivot.position);
        pivot.localRotation = Quaternion.Euler(0f, startRotation, 0f);

        renderTexture = new RenderTexture(textureSize, textureSize, 16, RenderTextureFormat.ARGB32);
        renderTexture.Create();

        previewCamera = new GameObject("SkinPreviewCamera").AddComponent<Camera>();
        previewCamera.transform.SetParent(stage.transform, false);
        previewCamera.clearFlags = CameraClearFlags.SolidColor;
        previewCamera.backgroundColor = background;
        previewCamera.fieldOfView = fieldOfView;
        previewCamera.targetTexture = renderTexture;
        FrameModel();

        rawImage.texture = renderTexture;
        rawImage.enabled = true;
    }

    // Pone la camara de frente al modelo, a la distancia justa para que entre entero
    private void FrameModel()
    {
        Bounds bounds = ModelUtils.GetBounds(model);

        float radius = bounds.extents.magnitude * padding;
        float distance = radius / Mathf.Sin(fieldOfView * 0.5f * Mathf.Deg2Rad);

        previewCamera.transform.position = bounds.center + Vector3.back * distance;
        previewCamera.transform.LookAt(bounds.center);
        previewCamera.nearClipPlane = Mathf.Max(0.01f, distance - radius * 2f);
        previewCamera.farClipPlane = distance + radius * 2f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (pivot == null) return;
        pivot.Rotate(0f, -eventData.delta.x * rotateSpeed, 0f, Space.World);
    }

    private void LateUpdate()
    {
        // Solo renderiza mientras la store esta visible (las pantallas se ocultan apagando su Canvas)
        if (previewCamera == null) return;
        bool visible = isActiveAndEnabled;
        foreach (var c in parentCanvases)
        {
            if (c != null && !c.enabled) { visible = false; break; }
        }
        previewCamera.enabled = visible;
    }

    private void Clear()
    {
        if (stage != null) Destroy(stage);
        if (renderTexture != null)
        {
            renderTexture.Release();
            Destroy(renderTexture);
        }
        stage = null;
        pivot = null;
        model = null;
        previewCamera = null;
        renderTexture = null;
    }

    private void OnDestroy() => Clear();
}
