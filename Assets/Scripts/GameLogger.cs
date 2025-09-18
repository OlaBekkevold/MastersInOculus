using System.IO;
using UnityEngine;

/*
Handles data collection to write to file in a structured format for later analysis
*/
public class GameLogger : MonoBehaviour
{
    public string alias = "TestAlias";       // Set this in the inspector 
    public int testNumber = 1;               // Amount of sessions, set in the inspector 
    private string filePath;                 // File path for the log file
    private float totalTimeSpentOnGame = 0f; // Measures total time spent on the game

    // Method to create the log file
    public void CreateLogFile(Task task, GameLevel gameLevel)
    {
        filePath = $"{alias}_{testNumber}_GameLog.txt";                     //Filename identifies alias and test number
        if (!File.Exists(filePath))
        {
            using (StreamWriter writer = new StreamWriter(filePath, false)) // 'false' overwrite file if it exists
            {
                writer.WriteLine($"Alias: {alias}");
                writer.WriteLine($"Test Number: {testNumber}");
                writer.WriteLine("=====================================");
                writer.Write($"{task}, {gameLevel}");
            }
        }
    }

    /*
    Initializes data collection for task
    */
    public void noteTaskAndLevel(Task task, GameLevel gameLevel)
    {
        Debug.Log("filepath "+filePath);
        using (StreamWriter writer = new StreamWriter(filePath, true)) // 'true' to append to the file
        {
            writer.Write($", {task}, {gameLevel}");
        }
    }

    // Method to log task data after task is completed
    public void LogTaskData(Task task, float timeSpentOnTask, int scoredPoints = 0, int mistakesMade = 0)
    {
        // Open the file in append mode to keep adding to the file
        using (StreamWriter writer = new StreamWriter(filePath, true)) // 'true' to append to the file
        {
            // Write task data
            if (task == Task.Task1)             //Task 1 does not have points
            {
                writer.Write($", {timeSpentOnTask}");
            }
            else
            {
                writer.Write($", {timeSpentOnTask}, {scoredPoints}, {mistakesMade}");
            }
            totalTimeSpentOnGame += timeSpentOnTask;
        }
    }
}
