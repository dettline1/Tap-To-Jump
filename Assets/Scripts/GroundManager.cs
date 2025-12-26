using UnityEngine;

public class GroundManager : MonoBehaviour
{
    public Transform[] groundSegments;
    public float segmentLength = 50f;
    public float speed = 5f;

    void Update()
    {
        for (int i = 0; i < groundSegments.Length; i++)
        {
            groundSegments[i].Translate(Vector3.left * speed * Time.deltaTime);
        }

        Transform firstSegment = groundSegments[0];
        if (firstSegment.position.x < -segmentLength)
        {
            float maxX = firstSegment.position.x;
            foreach (Transform segment in groundSegments)
            {
                if (segment.position.x > maxX)
                {
                    maxX = segment.position.x;
                }
            }
            firstSegment.position = new Vector3(maxX + segmentLength, firstSegment.position.y, firstSegment.position.z);
        }
    }
}