using UnityEngine;
using TMPro; // For text-based feedback


/*
Class handles sorting bricks, logic for each of the buckets
*/
public class LegoBucketController : MonoBehaviour
{
    public string legoTag="LegoBrick";              // Looks for tagged bricks, set in inspector to corresponding color
    public int points;                              // Count score on this bucket
    public int mistakes;                            // Count mistakes on this bucket
    public int amountOfCorrectSorted;               // Field to control completion of task, unrelated to score
    public AudioClip wrongSound;                    // Sound for wrong action
    public AudioClip correctSound;                  // Sound for positive feedback
    private AudioSource audioSource;                // Audio source to play sounds
    public ParticleSystem sparkleEffect;            // Particle system for visual positive feedback

    // Set initial values
    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        this.points=0;
        this.mistakes=0;
        this.amountOfCorrectSorted=0;
        if (sparkleEffect != null)
        {
            sparkleEffect.Stop(); // Make sure the particle system is stopped initially
        }
    }

    /*
    Handles collision, reacts for correctly sorted brick
    */
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(legoTag))                                      // Checks for correct tag
        {
            points++;                                                       // If tag is correct increment points
            AudioSource.PlayClipAtPoint(correctSound, transform.position);  // Play positive feedback
            Destroy(other.gameObject);                                      // Destroy brick, no longer needed
            amountOfCorrectSorted++;                                        // Account for task completion logic
            sparkleEffect.Play();                                           // Play visual feedback
        }
        else if(other.CompareTag("Hand")){
            // Do nothing to ensure buckets do not interact with the controllers
        }
        else
        {
            points--;                                                       // Wrong brick is sorted, reduce points
            mistakes++;                                                     // Store wrongly sorted brick
            AudioSource.PlayClipAtPoint(wrongSound, transform.position);    // Play feedback to inform player of wrong sorting
            MoveWrongBrickBack(other.gameObject);                           // Move brick back to initial position 
        }
    }

    /*
    Handles moving brick to position stored on the gameobject
    */
    private void MoveWrongBrickBack(GameObject brick)
    {
        var brickController = brick.GetComponent<LegoBrickController>();    // Get script with stored postition
        if (brickController != null)                                        // Check that it is not null
        {
            UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable grabInteractable = brick.GetComponent<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
            if (grabInteractable != null)
            {
                grabInteractable.enabled = false;                           // Disable interactable while moving the brick
            }

            brick.transform.parent = null;                                  // Remove parent object to not affect more of the ve
            brick.transform.position = brickController.originalPosition;    // Change the position
            grabInteractable.enabled=true;                                  // Enable interactable
            
        }
    }
}
