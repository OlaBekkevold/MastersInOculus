using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

/*
Class to store start position of item to be recycled
*/
public class ItemController : MonoBehaviour
{
    public Vector3 originalPosition;
    public AudioClip identifyItem;
    public AudioSource audioSource;

    private void Start()
    {
        // Save the original position when the brick is spawned
        originalPosition = transform.position;
        audioSource = GetComponent<AudioSource>();

        // Add listeners for grab and release events
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.AddListener(OnGrab); // Add grab event listener
        }
    }


    //Is called when object is destroyed
    private void OnDestroy()
    {
        // Clean up listeners to avoid memory leaks
        UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
        }
    }

    // Plays descriptive clip to identify item
    private void OnGrab(SelectEnterEventArgs args)
    {
        AudioSource.PlayClipAtPoint(identifyItem, transform.position);
       
    }

}
