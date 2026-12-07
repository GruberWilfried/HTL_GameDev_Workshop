
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor;

#if UNITY_EDITOR

public class ChildColorApplier : MonoBehaviour
{
    [Header("Color Settings")]
    [SerializeField]
    private Color targetColor = Color.white;

    
    [ContextMenu("Apply Color To Children")]
    public void ApplyColorToChildren()
    {
        Undo.RecordObjects(
            GetComponentsInChildren<Graphic>(true),
            "Apply Color To UI Elements"
        );

        // Apply color to UI Images and legacy UI Text
        Graphic[] graphics = GetComponentsInChildren<Graphic>(true);

        foreach (Graphic graphic in graphics)
        {
            graphic.color = targetColor;
        }

        // Apply color to TextMeshPro components
        TMP_Text[] tmpTexts = GetComponentsInChildren<TMP_Text>(true);

        foreach (TMP_Text tmpText in tmpTexts)
        {
            Undo.RecordObject(tmpText, "Apply Color To TextMeshPro");
            tmpText.color = targetColor;
            EditorUtility.SetDirty(tmpText);
        }

        Debug.Log($"Applied color {targetColor} to {graphics.Length} UI Graphics and {tmpTexts.Length} TMP components.", this);
    }
}
#endif