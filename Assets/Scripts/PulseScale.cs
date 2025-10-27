using UnityEngine;

public class PulseScale : MonoBehaviour
{
    public float amount = 0.15f;
    public float speed = 2f;

    Vector3 baseScale;

    void Start() => baseScale = transform.localScale;

    void Update()
    {
        float s = 1f + Mathf.Sin(Time.time * speed) * amount;
        transform.localScale = baseScale * s;
    }

    void OnDisable() => transform.localScale = baseScale;
}
