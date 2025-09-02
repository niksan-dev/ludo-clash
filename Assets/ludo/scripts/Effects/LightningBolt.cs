using UnityEngine;

public class LightningBolt : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public int zigzagSegments = 10;
    public float offsetAmount = 0.3f;

    public void Init(Vector3 start, Vector3 end)
    {
        Vector3[] positions = new Vector3[zigzagSegments];
        for (int i = 0; i < zigzagSegments; i++)
        {
            float t = (float)i / (zigzagSegments - 1);
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos += (Vector3)(Random.insideUnitCircle * offsetAmount);
            positions[i] = pos;
        }
        lineRenderer.positionCount = positions.Length;
        lineRenderer.SetPositions(positions);

        // Optional: destroy after a short time
        Destroy(gameObject, 0.2f);
    }
}