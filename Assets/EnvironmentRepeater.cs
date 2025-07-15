using UnityEngine;

public class EnvironmentRepeater : MonoBehaviour
{
    [SerializeField] private GameObject firstSegment;
    [SerializeField] private Transform witchTransform;
    [SerializeField] private Transform roadChild; // Child with Renderer
    public float moveSpeed = 10f;
    [SerializeField] private float earlyMoveThreshold = 30f;

    private GameObject[] segments = new GameObject[3];
    private float segmentLength;

    private void Start()
    {
        // Use the given segment as the first
        segments[0] = firstSegment;

        // Get segment length from the actual road
        segmentLength = roadChild.GetComponent<Renderer>().bounds.size.z;

        // Create segment 2 and 3 ahead of the first one
        for (int i = 1; i < 3; i++)
        {
            Vector3 nextPos = segments[i - 1].transform.position + new Vector3(0, 0, segmentLength - 0.2f);
            segments[i] = Instantiate(firstSegment, nextPos, Quaternion.identity);
        }
    }

    private void Update()
    {
        float triggerDistance = segmentLength - earlyMoveThreshold;

        for (int i = 0; i < segments.Length; i++)
        {
            // Move each segment backward
            segments[i].transform.Translate(Vector3.back * moveSpeed * Time.deltaTime);

            // If a segment goes behind the witch beyond threshold, reposition it ahead
            if (segments[i].transform.position.z < witchTransform.position.z - triggerDistance)
            {
                // Find the front-most segment
                float maxZ = float.MinValue;
                foreach (var seg in segments)
                {
                    if (seg.transform.position.z > maxZ)
                        maxZ = seg.transform.position.z;
                }

                // Move current segment to the front
                segments[i].transform.position = new Vector3(0, -4.51f, maxZ + segmentLength - 0.2f);
            }
        }
    }
}
