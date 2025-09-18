using UnityEngine;
using System.Collections.Generic;

/*
Class renders objects for task 3
*/
public class SetupRecycleTask : MonoBehaviour
{
    public List<GameObject> allItems;
    public List<GameObject> sortingBuckets;
    public GameManager gameManager;
    public int amountOfItemsToSort;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetupLevel();
    }
    //Renders items to recycle based on player's level
    public void SetupLevel()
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

        activateItems(); // Activate items
        activateBuckets(); // Activate scripts on buckets
    }   

   void activateItems()
    {
        for (int i = 0; i < allItems.Count; i++)
        {
            if (i < amountOfItemsToSort)
            {
                allItems[i].SetActive(true); // Activate parent and children
            }
            else
            {
                allItems[i].SetActive(false); // Deactivate parent (children will follow)
            }
        }
    }

    /*
    Activate collision plane and scripts on buckets
    */
     void activateBuckets(){
        for(int i=0; i<sortingBuckets.Count; i++){
            sortingBuckets[i].SetActive(true);
        }
    }
}
