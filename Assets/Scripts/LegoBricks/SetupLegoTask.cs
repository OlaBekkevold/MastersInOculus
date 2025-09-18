using UnityEngine;
using System.Collections.Generic;


/*
Class handles gameobjects
*/
public class SetupLegoTask : MonoBehaviour
{
    public GameManager gameManager;
    public List<GameObject> allLegoBricks; 
    public List<GameObject> legoBuckets;
    public int numberOfBricksToUse;
    public List<GameObject> extraBricks;

    // Start is called once at initialization
    void Start()
    {
        SetupLevel();
        activateBuckets();
    }

    /*
    Gets amount of bricks to render based on player's level
    */
    public void SetupLevel()
    {
        switch (gameManager.getCurrentLevel())
        {
            case GameLevel.Level1:
                numberOfBricksToUse=6;
                break;

            case GameLevel.Level2:
                numberOfBricksToUse=10;
                break;

            case GameLevel.Level3:
                numberOfBricksToUse=15;
                break;
        }

        ActivateBricks();
    }   

    //Renders the bricks
    void ActivateBricks()
    {
        for (int i = 0; i < allLegoBricks.Count; i++)
        {
            if (i < numberOfBricksToUse)
            {
                allLegoBricks[i].SetActive(true);      // Enable the bricks needed for this level
            }
            else
            {
                allLegoBricks[i].SetActive(false);     // Disable extra bricks
            }
        }
    }

    //Activates buckets for task
    void activateBuckets(){
        for(int i=0; i<legoBuckets.Count; i++){
            legoBuckets[i].SetActive(true);
        }
    }

    //Clean up after task completion
    public void removeAllLegosWhenFinished(){
        for (int i = 0; i < extraBricks.Count; i++)
        {
            extraBricks[i].SetActive(false); 
        }
    }
}
