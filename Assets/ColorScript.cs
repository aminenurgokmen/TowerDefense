using System.Collections.Generic;
using UnityEngine;

public class ShaderParamController : MonoBehaviour
{
    public List<Material> targetMaterials = new List<Material>();
    [Range(0f, 1f)] public float botToUp = 0f;

    void Update()
    {
        if (targetMaterials == null || targetMaterials.Count == 0)
            return;

        foreach (Material mat in targetMaterials)
        {
            if (mat != null)
                mat.SetFloat("_Bot_to_Up", botToUp);
        }
    }
}
