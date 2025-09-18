using UnityEngine;


/*
Locks cola can to provided position for pedagogical error handling
*/
public class GreenCircleController : MonoBehaviour
{
    public string canTag = "Can";                   // Tag to only interact with cans
    public MonitorStackCans monitorStackCans;       // Script monitors task logic    
    public Transform lockPosition;                  // Used to freeze the can on the correct position, in case user misses a bit
    public AudioClip correctSound;                  //Sound for positive feedback
    public AudioSource audioSource;                 // Audio source to play sounds

    //Initialize audiocomponent
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    /*

    */
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(canTag))                                       // Checks tag of object avoids grabbing hands
        {
            gameObject.SetActive(false);                                    // Disable the green cylinder (hides it)
            AudioSource.PlayClipAtPoint(correctSound, transform.position);  //Positive feedback for correct behavior

            // Logic ensures correct positioning of can
            float canHeight = 0f;
            Collider canCollider = other.GetComponent<Collider>();
            if (canCollider != null)
            {
                canHeight = canCollider.bounds.size.y-(float)0.02;
            }

            // Snap the can to the lock position
            other.transform.position = lockPosition.position + new Vector3(0, canHeight / 2, 0);
            other.transform.rotation = lockPosition.rotation;
            // Freeze Rigidbody movement
            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null)
            {
            rb.constraints = RigidbodyConstraints.FreezeAll;                // Completely lock the object
            }

            // Disable the XRGrabInteractable to make it non-grabbable
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = other.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabInteractable != null)
            {
                grabInteractable.enabled = false;
            }
            //Alert monitior of correct completion of a can
            monitorStackCans.correctCanPosition();
        }
    }
}