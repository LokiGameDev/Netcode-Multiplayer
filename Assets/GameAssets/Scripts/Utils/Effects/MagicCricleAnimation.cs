
using System.Collections;
using UnityEngine;

public class MagicCircleAnimation : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform circleMesh;
    [SerializeField] private Renderer circleRenderer;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 90f;

    [Header("Movement")]
    [SerializeField] private float riseHeight = 2f;
    [SerializeField] private float riseDuration = 2f;

    private Vector3 startPosition;
    private float timer;

    private Color startColor;
    private Material circleMaterial;

    private void Awake()
    {
        circleMaterial = circleRenderer.material;
        startColor = circleMaterial.color;
    }

    private void OnEnable()
    {
        startPosition = transform.position;
        timer = 0f;
        StartCoroutine(StartLiftingEffect());
    }

    private IEnumerator StartLiftingEffect()
    {
        timer = 0f;

        while (timer < riseDuration)
        {
            // Rotate the circle
            circleMesh.Rotate(
                Vector3.forward * rotationSpeed * Time.deltaTime,
                Space.Self
            );

            // Rise upwards
            timer += Time.deltaTime;

            float t = Mathf.Clamp01(timer / riseDuration);
            float easedT = Mathf.SmoothStep(0f, 1f, t);

            transform.position = startPosition +
                                Vector3.up * (riseHeight * easedT);

            // Fade out material
            Color currentColor = Color.Lerp(
                startColor,
                new Color(startColor.r, startColor.g, startColor.b, 0f),
                easedT
            );

            circleMaterial.color = currentColor;

            yield return null;
        }

        gameObject.SetActive(false);
    }
}
