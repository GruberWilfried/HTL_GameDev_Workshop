using UnityEngine;

public sealed class WorkshopSketchObstacle : MonoBehaviour
{
    public void Break(int statId) => gameObject.SetActive(false);
}
