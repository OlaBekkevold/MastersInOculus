using UnityEngine;


/*
Class to handle sorting of item for each bucket
*/
public class SurfaceController : MonoBehaviour
{
    public string correctTag = "restavfall";    // Tag to identify recyled item, set in inspector
    public AudioClip wrongSound;                // Sound for wrong action, feedback
    public AudioClip correctSound;              //Sound for positive feedback
    private AudioSource audioSource;            // Audio source to play sounds
    public ParticleSystem sparkleEffect;        // Particle system for visual positive feedback 
    public int correctSorted;                   // counts correctly sorted on this bucket
    public int scoredPoints;                    // counts points scored on bucket
    public int mistakes;                        // counts wrongly sorted on bucket

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (sparkleEffect != null)
        {
            sparkleEffect.Stop(); // Make sure the particle system is stopped initially
        }
    }
    // On collision with item
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(correctTag))           // Compares tags to decide if item is correctly sorted
        {
            AudioSource.PlayClipAtPoint(correctSound, transform.position);      // Positive feedback
            Destroy(other.gameObject);                                          // Destroy object
            correctSorted++;                                                    // Count correct sorted to alert the system of progression
            scoredPoints++;                                                     // Count points
            sparkleEffect.Play();                                               // Positive feedback
        }
        else if(other.CompareTag("Hand")){
            //Do nothing, this is to ensure no interaction with the controllers
        }
        else
        {
            //Item was wrongly recycled
            AudioSource.PlayClipAtPoint(wrongSound, transform.position);        // Feedback for wrongly sorted
            MoveWrongItemBack(other.gameObject);                                // Move item back for new attempt
            mistakes++;                                                         // Count mistake
            scoredPoints--;                                                     // Decrement points
        }
    }

    /*
    Moves item back to initial position
    */
    private void MoveWrongItemBack(GameObject brick)
    {
        // Try to get the original position from the item's script
        var itemController = brick.GetComponent<ItemController>();
        if (itemController != null)
        {

            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = brick.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabInteractable != null)
            {
                grabInteractable.enabled = false;               // Disable interactable while moving
            }

            brick.transform.parent = null;                      // Remove parent object 
            brick.transform.position = itemController.originalPosition;     // Set the initial position
            grabInteractable.enabled=true;                      // Enable interactable
        }
    }
}
