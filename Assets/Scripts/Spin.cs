using UnityEngine;

public class FloatAndSpin : MonoBehaviour
{
    public float spinY = 90f;
    public float amplitude = 0.6f;
    public float frequency = 1.2f;

    float startY;

    void Start() => startY = transform.position.y;

    void Update()
    {
        transform.Rotate(0f, spinY * Time.deltaTime, 0f);
        var p = transform.position;
        p.y = startY + Mathf.Sin(Time.time * frequency) * amplitude;
        transform.position = p;
    }
}
