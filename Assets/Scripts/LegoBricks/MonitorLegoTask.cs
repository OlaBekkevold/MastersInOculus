using UnityEngine;


/*
Monitors task 2 for checking for correct sorting and data collection
*/
public class MonitorLegoTask: MonoBehaviour
{
     // Get the buckets
    public GameObject bluebucket;
    public GameObject yellowbucket;
    public GameObject greenbucket;
    // One script per color
    public LegoBucketController legoBucketController1;
    public LegoBucketController legoBucketController2;
    public LegoBucketController legoBucketController3;
    public GameManager gameManager;
    private int amountOfBricksToSort;                   // Different for each level
    private bool completedSortingLegos= false;          // True when task is completed
    private int points=0;                               // Account for points
    private int mistakesMade;                           // Counts amount of mistakes
    private int correctlySorted;                        // Controls correctly sorted, unrelated to points


    private void Start(){
        Setup();                                        // Set up logic unpon initialization     
    }

    /*
    Continuously monitors for completion of task
    */
    private void Update(){
        // Update amount of correctly sorted from buckets
        this.correctlySorted = legoBucketController1.amountOfCorrectSorted + legoBucketController2.amountOfCorrectSorted + legoBucketController3.amountOfCorrectSorted;

        if(this.correctlySorted==this.amountOfBricksToSort && !completedSortingLegos) // Completion of task
        {
            points = legoBucketController1.points+legoBucketController2.points+legoBucketController3.points;            //Stores points for data collection
            mistakesMade = legoBucketController1.mistakes+legoBucketController2.mistakes+legoBucketController3.mistakes;//Stores mistakes for data collection
            completedSortingLegos=true;                                                                                 //Ensures one iteration
            gameManager.completeSortingLego(points, mistakesMade);                                                      //Informs rest of system of completion
            removeBucketsWhenCompleted();                                                                               //Cleanup after task
        }  
    }

    /*
    Sets amount of bricks to sort based on level
    */
    public void Setup()
    {
        switch (gameManager.getCurrentLevel())
        {
            case GameLevel.Level1:
                amountOfBricksToSort=6;
                break;

            case GameLevel.Level2:
                amountOfBricksToSort=9;
                break;

            case GameLevel.Level3:
                amountOfBricksToSort=12;
                break;
        }
        this.correctlySorted=0;
    }

    //Cleanup at completion
    void removeBucketsWhenCompleted()
    {
        Destroy(bluebucket);
        Destroy(yellowbucket);
        Destroy(greenbucket);
    }

}