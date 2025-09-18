using UnityEngine;
using System.Diagnostics;

//The three in-built levels are categorized enum:GameLevel
public enum GameLevel{ Level1, Level2, Level3 }

public enum Task{ Task1, Task2, Task3 }


/**
GameManager controls the game-logic to ensure correct flow and timing in the game:
- initializes scripts at required timing.
- calls audioclips to describe tasks
- holds the state of players current level and task.
- calls GameLogger to write datacollection to local file 
**/
public class GameManager : MonoBehaviour
{
    //Default value is level 1, otherwise level is set in Unity
    public GameLevel currentLevel = GameLevel.Level1;
    public Task currentTask;                                    //field to communicate to other scripts the current task the player is on
    /*
    Setup scripts for the three tasks.
    Renders and hides gameobjects required on the current level.
    */
    public SetupStackCans setupStackCans; 
    public SetupRecycleTask setupRecycleTask;
    public SetupLegoTask setupTask2Script;
    /*
    Task scripts control the logic for each task.
    */
    public MonoBehaviour task1Script;
    public MonoBehaviour task2Script;
    public MonoBehaviour task3Script;
    /*
    GameLogger writes data collection to file
    */
    public GameLogger gameLogger;
    private Stopwatch stopwatch;                                //Measures time spent on task
    private float priorCheckpointtime=0;                        //Helps tracking time for each task
    /*
    Holds audiosource and clips
    */    
    public AudioSource audioSource;
    public AudioClip introTask1;
    public AudioClip introTask2;
    public AudioClip introTask3;
    public AudioClip finished;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Initialize fields
        audioSource = GetComponent<AudioSource>();
        currentTask = Task.Task1;
        stopwatch = new Stopwatch();
        stopwatch.Start();
        AudioSource.PlayClipAtPoint(introTask1, transform.position);
        // Render first task and wait to start task 2 and 3
        setupStackCans.SetupLevel(); 
        setupTask2Script.enabled = false;
        setupRecycleTask.enabled=false;
        //Starts logic of task 1 and wait with task 2 and 3
        task1Script.enabled=true;
        task2Script.enabled=false;
        task3Script.enabled=false;
        //Creates file for data collection
        gameLogger.CreateLogFile(this.getCurrentTask(), this.getCurrentLevel());
    }



    //Methods communicate level and task to other scripts
    public GameLevel getCurrentLevel(){return this.currentLevel;}
    public Task getCurrentTask(){return this.currentTask;}
    /*
    calls GameLogger to write the task and level at task initialization
    */
    public void writeTaskAndLevel(){
        gameLogger.noteTaskAndLevel(this.getCurrentTask(), this.getCurrentLevel());
    }

    /*
    Calls GameLogger to write collected data to file at task completion
    */
    public void StopTimer(int scoredPoints=0, int mistakesMade=0){
        //store prior checkpoint time to not get time for the next task
        if(priorCheckpointtime==0){
            priorCheckpointtime = (float) stopwatch.Elapsed.TotalSeconds;
        }else{
            priorCheckpointtime = (float) stopwatch.Elapsed.TotalSeconds;
        }
        gameLogger.LogTaskData(this.getCurrentTask(), priorCheckpointtime, scoredPoints, mistakesMade);
        //Not resetting stopwatch to measure total time spent on the game
    }

    /*
    Handles completing task1 and starting task 2 
    */
    public void completeCanTower(){
        this.StopTimer();                                               //Writes data collection to file
        this.currentTask = Task.Task2;                                  //Change task
        setupTask2Script.enabled=true;                                  //Initialize gameobjects for task 2
        task2Script.enabled=true;                                       //Monitors logic of task 2 
        this.writeTaskAndLevel();                                       //Initialize data collection for task 2
        AudioSource.PlayClipAtPoint(introTask2, transform.position);    //Plays description of task 2
    }

    /*
    Handles completing task2 and starting task 3
    */
    public void completeSortingLego(int scoredPoints, int mistakesMade)
    {    
        this.StopTimer(scoredPoints, mistakesMade);                     //Writes datacollection to file
        this.currentTask=Task.Task3;                                    //Change task
        setupTask2Script.removeAllLegosWhenFinished();                  //Removes gameobjects from task 2
        setupRecycleTask.enabled=true;                                  //Initialize gameobjects for task 3
        task3Script.enabled=true;                                       //Monitors logic of task 3
        AudioSource.PlayClipAtPoint(introTask3, transform.position);    //Plays description of task 3
        this.writeTaskAndLevel();                                       //Initialize data collection of task 3
    }   

    /*
    Handles completing task 3 and game
    */
    public void completeRecycling(int scoredPoints, int mistakesMade){
        this.StopTimer(scoredPoints, mistakesMade);                     //Writes datacollection to file
        task3Script.enabled=false;                                      //Deactivate game logic
        AudioSource.PlayClipAtPoint(finished, transform.position);      //Plays game finished clip
    }
}
