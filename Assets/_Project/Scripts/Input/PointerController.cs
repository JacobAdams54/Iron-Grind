using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
 
public class PointerController : MonoBehaviour
{
    //Point A and B are like a checkpoints for the pointer so that it knows when to go back and not off screen.
    public Transform pointA; // Reference to the starting point
    public Transform pointB; // Reference to the ending point
    //The safe zone is where the pointer needs to be to score points.
    public RectTransform safeZone; 
    //This is the movement speed of the pointer
    public float moveSpeed = 500f; // Speed of the pointer movement
    private float direction = 1f; // 1 for moving towards B, -1 for moving towards A
    private RectTransform pointerTransform;
    private Vector3 targetPosition;
    private float safeZoneRandomLocationX; // for a random location of the safe zone on the x axis
    private float workoutScore = 0f; // Score for the workout
    public float workoutDuration = 15f; // Duration of the workout in seconds
    private float timeLeft; // Time left for the workout
    [SerializeField] private TMP_Text workoutTimerText; //The text for the timer
    [SerializeField] private GameObject minigameCanvas; //The canvas for the  minigame
    [SerializeField] private GameObject resultsPanel; // The panel for displaying results
    [SerializeField] private TMP_Text resultsText; // The text for displaying results
    private bool workoutActive = false; //To see if the workout is active or not
    void Start()
    {
        workoutActive = true; // Start the workout when the treadmill button is pressed
        timeLeft = workoutDuration;
        pointerTransform = GetComponent<RectTransform>();
        targetPosition = pointB.position;
    }
 
    void Update()
    {
        //These will check if the workout is active and if it is, it will run the minigame and check for input.
        if (!workoutActive)
            return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            endWorkout();
            return;
        }
        workoutTimerText.text = Mathf.CeilToInt(timeLeft).ToString();
    
        workoutMinigame();

        // Check for input
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            CheckSuccess();
        }
    }
 
    // This function is called when the workout ends and displays the results panel with the score.
    void endWorkout()
    {
        workoutActive = false;
        resultsPanel.SetActive(true);
        minigameCanvas.SetActive(false);
        resultsText.text = "Score: " + workoutScore.ToString();
    }

    // This function handles the movement of the pointer between point A and point B.
    void workoutMinigame()
    {
        // Move the pointer towards the target position
        pointerTransform.position = Vector3.MoveTowards(pointerTransform.position, targetPosition, moveSpeed * Time.deltaTime);
 
        // Change direction if the pointer reaches one of the points
        if (Vector3.Distance(pointerTransform.position, pointA.position) < 0.1f)
        {
            targetPosition = pointB.position;
            direction = 1f;
        }
        else if (Vector3.Distance(pointerTransform.position, pointB.position) < 0.1f)
        {
            targetPosition = pointA.position;
            direction = -1f;
        }
    }

    // This function checks if the pointer is within the safe zone when the space key is pressed and awards points if it is.
    void CheckSuccess()
    {
        // Check if the pointer is within the safe zone
        if (RectTransformUtility.RectangleContainsScreenPoint(safeZone, pointerTransform.position, null))
        {
            Debug.Log("Success!");
            workoutScore += 1f;
            safeZoneRandomLocationX = Random.Range(-439f, 439f);
            Vector2 newSafeZonePosition = safeZone.anchoredPosition;
            newSafeZonePosition.x = safeZoneRandomLocationX;
            safeZone.anchoredPosition = newSafeZonePosition;
        }
        else
        {
            Debug.Log("Fail!");
        }
    }
}
 