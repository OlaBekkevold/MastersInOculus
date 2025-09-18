using UnityEngine;
using System.Collections;
using System.Collections.Generic;


/*
Class monitors completion of task 1: stacking cola cans
*/
public class MonitorStackCans : MonoBehaviour
{
    public bool taskCompleted = false;          // Track if the task is completed
    public SetupStackCans setupStackCans;       // Calls to initialize next row
    public GameManager gameManager;             // Alert game manager when task is completed
    private int correctCans = 0;                    // Track how many cans are placed correctly
    private int cansInRow;                      // Different amount for each level

    void Start()
    {
        // initialize amount of cans for the first row based on player's level
        switch (gameManager.getCurrentLevel())
        {
            case GameLevel.Level1:
                this.cansInRow = 2;
                break;
            case GameLevel.Level2:
                this.cansInRow = 3;
                break;
            case GameLevel.Level3:
                this.cansInRow = 4;
                break;
        }
    }

    /*
    Continuously account for cans correctly placed in each row until task completion
    */
    void Update()
    {
        // Monitor if bottom cans are correctly placed
        if(!setupStackCans.topCanEnabled){                  // Check if final row of pyramid is initialized
            if (this.correctCans == cansInRow)
            {
                setupStackCans.acitvateNextRowOfCircles();  // Activate green cylinders for the current row
                correctCans=0;                              // Reset for next row
                this.cansInRow=this.cansInRow-1;            // Reset for next row
            }
        }else if(setupStackCans.topCanEnabled && this.correctCans==this.cansInRow && !taskCompleted){
            taskCompleted=true;
            gameManager.completeCanTower();
        }
    }

    // Called by green cylinders on collision and lock positin of can
    public void correctCanPosition()
    {
        this.correctCans ++;
    }
}
