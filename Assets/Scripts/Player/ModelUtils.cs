using UnityEngine;

/// <summary>
/// Ayudas para modelos 3D cuyo punto de origen (pivot) no esta en el centro del modelo,
/// como pasa cuando se exporta desde Blender con el modelo corrido.
/// </summary>
public static class ModelUtils
{
    /// <summary>Caja que encierra todo lo visible del modelo, en coordenadas del mundo.</summary>
    public static Bounds GetBounds(Transform model)
    {
        var renderers = model.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return new Bounds(model.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        return bounds;
    }

    /// <summary>
    /// Mueve el modelo para que su centro (en X y Z) quede sobre "point" y sus pies a la altura de "point".
    /// </summary>
    public static void PlaceFeetAt(Transform model, Vector3 point)
    {
        Bounds b = GetBounds(model);
        model.position += new Vector3(point.x - b.center.x, point.y - b.min.y, point.z - b.center.z);
    }
}
