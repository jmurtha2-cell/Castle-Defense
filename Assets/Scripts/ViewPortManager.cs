using UnityEngine;

public class ViewPortManager : MonoBehaviour
{
    void Update() {
    float ratio = ((float)Screen.width / Screen.height) / (16f / 9f);
    GetComponent<Camera>().rect = ratio < 1f
        ? new Rect(0f, (1f - ratio) * 0.5f, 1f, ratio)
        : new Rect((1f - 1f / ratio) * 0.5f, 0f, 1f / ratio, 1f);
}
}
