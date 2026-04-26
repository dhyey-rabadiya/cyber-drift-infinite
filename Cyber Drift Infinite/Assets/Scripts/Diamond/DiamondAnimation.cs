using UnityEngine;

public class DiamondAnimation : MonoBehaviour
{
    [Header("Spin Settings")]
    public float spinSpeed = 90f;

    [Header("Bounce Settings")]
    [Tooltip("The maximum height the diamond will reach above its start position.")]
    public float bounceHeight = 0.2f;
    [Tooltip("How fast the diamond oscillates up and down.")]
    public float bounceSpeed = 2.0f;

    private Vector3 startPos;

    void OnEnable()
    {
        startPos = transform.position;
    }

    void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);

        float bounceValue = Mathf.Abs(Mathf.Sin(Time.time * bounceSpeed));
        float newY = startPos.y + (bounceValue * bounceHeight);

        transform.position = new Vector3(startPos.x, newY, startPos.z);
    }
}