using UnityEngine;


/*
Saves the initial position to rerender brick when wrongly sorted
*/
public class LegoBrickController : MonoBehaviour
{
     public Vector3 originalPosition;

    private void Start()
    {
        // Save the original position when the brick is spawned
        originalPosition = transform.position;
    }
}
