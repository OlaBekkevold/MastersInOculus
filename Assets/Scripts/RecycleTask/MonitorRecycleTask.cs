using UnityEngine;


/*
Class that monitors task 3
*/
public class MonitorRecycleTask : MonoBehaviour
{
    public GameManager gameManager;
    private int sortedItems = 0;
    //Surfacecontrollers to manage the recycling of each item for each bucket
    public SurfaceController surfaceControllerBattery;
    public SurfaceController surfacecontrollerPapp;
    public SurfaceController surfaceControllerRestavfall;
    public SurfaceController surfaceControllerMat;
    public SurfaceController surfaceControllerWindow;
    private int amountOfItemsToSort;
    private bool finished = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Setup();
    }

    // Update is called once per frame and continuously checks for completion of task
    void Update()
    {
        if(!finished){
            // Gets amount of items sorted correctly
            this.sortedItems = surfaceControllerBattery.correctSorted + surfaceControllerMat.correctSorted + surfacecontrollerPapp.correctSorted + surfaceControllerRestavfall.correctSorted + surfaceControllerWindow.correctSorted;
            if(amountOfItemsToSort==sortedItems){ //Checks for completion of task
                int scoredPoints = surfaceControllerBattery.scoredPoints + surfaceControllerMat.scoredPoints + surfacecontrollerPapp.scoredPoints + surfaceControllerRestavfall.scoredPoints + surfaceControllerWindow.scoredPoints;
                int mistakes = surfaceControllerBattery.mistakes + surfaceControllerMat.mistakes + surfacecontrollerPapp.mistakes + surfaceControllerRestavfall.mistakes + surfaceControllerWindow.mistakes;
                // alert system of task completion and sends collected data
                gameManager.completeRecycling(scoredPoints, mistakes);
                finished=true;
            }
        }
    }

      // Renders items based on player's level
    public void Setup()
    {
        switch (gameManager.getCurrentLevel())
        {
             case GameLevel.Level1:
                amountOfItemsToSort=2;
                break;

            case GameLevel.Level2:
                amountOfItemsToSort=5;
                break;

            case GameLevel.Level3:
                amountOfItemsToSort=9;
                break;
        }
    }
}
