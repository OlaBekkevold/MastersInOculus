using System.Collections.Generic;
using UnityEngine;

/*
Class handling initialization of gameobjects in task 1
*/
public class SetupStackCans : MonoBehaviour
{
    public GameManager gameManager;                 
    public List<GameObject> allCans;                 // All cans in the scene
    public List<GameObject> firstRowGreenCircles;   // Green cylinders for placement indication
    public List<GameObject> secondRowGreenCircles;
    public List<GameObject> thirdRowGreenCircles;
    public List<GameObject> fourthRowGreenCircles;
    private int rowNumber;
    private int numberOfCansToUse;                    // Number of cans to be used in the current level
    private int startNumberForGreenCircles;
    private int decrementGreenCircles;
    public bool topCanEnabled=false;

    void Start()
    {
        rowNumber=1;
        decrementGreenCircles=0;
    }

    // Sets amount of objects based on player's level
    public void SetupLevel()
    {
        switch (gameManager.getCurrentLevel())
        {
            case GameLevel.Level1:
                numberOfCansToUse = 3; // Use 3 cans for level 1
                startNumberForGreenCircles=2;
                break;

            case GameLevel.Level2:
                numberOfCansToUse = 6; // Use 6 cans for level 2
                startNumberForGreenCircles=3;
                break;

            case GameLevel.Level3:
                numberOfCansToUse = 10; // Use 10 cans for level 3
                startNumberForGreenCircles=4;
                break;
        }

        ActivateCans();
    }

    // Activate only the required number of cans for current level
    void ActivateCans()
    {
      for (int i = 0; i < allCans.Count; i++)
        {
            if (i < numberOfCansToUse)
            {
                allCans[i].SetActive(true);      // Enable the cans needed for this level
            }
            else
            {
                allCans[i].SetActive(false);     // Disable extra cans
            }
        }
        //Setup the first row of green cylinders to 
        for(int i=0; i<startNumberForGreenCircles; i++)
        {
            firstRowGreenCircles[i].SetActive(true);
        }
    }

    /*
    Called when a row of cans is completed to reveal next placement of cans
    */
    public void acitvateNextRowOfCircles()
    {
        rowNumber++;
        decrementGreenCircles++;            //each row has 1 can less than the prior
        switch(rowNumber)                   //activates cans for the next row the player has to build
        {
            case 2:
                for(int i=0; i<(startNumberForGreenCircles-decrementGreenCircles);i++)
                {
                    secondRowGreenCircles[i].SetActive(true);
                }
                break;
            case 3:
                for(int i=0; i<(startNumberForGreenCircles-decrementGreenCircles);i++)
                {
                    thirdRowGreenCircles[i].SetActive(true);
                }
                break;
            case 4:
                for(int i=0; i<(startNumberForGreenCircles-decrementGreenCircles);i++)
                {
                    fourthRowGreenCircles[i].SetActive(true);
                }
                break;
            
        }
        
        //Extra logic for level 1, as there is merely 2 rows
        if(1==(startNumberForGreenCircles-decrementGreenCircles))
        {
            topCanEnabled=true;
        }
    }
}