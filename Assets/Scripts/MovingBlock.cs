using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingBlock : MonoBehaviour
{
    [Header("Transforms")]
    [SerializeField] private Transform platform;
    [SerializeField] private Transform node1;
    [SerializeField] private Transform node2;

    [SerializeField] private List<GameObject> orderedNodes;

    [Header("Movement Parameters")]
    public EasingType easingType = EasingType.Linear;
    [SerializeField] private float moveDuration;
    // private float currentPlatSpeed = 0f;
    private bool readyToMove = true;
    private bool flipSwitch = true;
    public bool IsActive { get; set; } = false;

    private int activeNodeIndex = 0;

    public enum EasingType
    {
        In,
        Out,
        InOut,
        Linear,
    }


    private void Update()
    {
        TryMoveBetweenPositions();
    }

    private void TryMoveBetweenPositions()
    {
        if (readyToMove)
        {
            if (flipSwitch) StartCoroutine(SlowMovePosition(node1, node2, moveDuration));
            else StartCoroutine(SlowMovePosition(node2, node1, moveDuration));
            activeNodeIndex = activeNodeIndex >= orderedNodes.Count ? activeNodeIndex + 1 : 0;
        }
    }

    private IEnumerator SlowMovePosition(Transform initialT, Transform finalT, float duration)
    {
        readyToMove = false;
        flipSwitch = !flipSwitch;
        float elapsedTime = 0;
        // float totalDistance = Vector3.Distance(initialT.position, finalT.position);
        // float invDuration = 1.0f / duration;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;
            switch (easingType)
            {
                case EasingType.InOut:
                    t = (t < 0.5f) ? (2 * t * t) : (-1 + (4 - 2 * t) * t);
                    break;
                case EasingType.In:
                    t = 2 * t * t;
                    break;
                case EasingType.Out:
                    t = -1 + (4 - 2 * t) * t;
                    break;
                case EasingType.Linear:
                    break;
            }
            // //Find respective derivative
            // float slope = (t < 0.5f) ? (4 * t) : (4 - 4 * t);

            // //Calculate current speed
            // currentPlatSpeed = totalDistance * invDuration * slope;

            platform.position = Vector3.Lerp(initialT.position, finalT.position, t);

            yield return null;
        }
        platform.position = finalT.position;
        readyToMove = true;
    }
}
