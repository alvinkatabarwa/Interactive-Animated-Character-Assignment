using UnityEngine;

public class MyCharacterController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private KeyCode cycleKey = KeyCode.Space;

    // Predefined animation state names
    private readonly string[] animationStates = { "Dance 1", "Dance 2", "Dance 3" };

    private int currentAnimationIndex = -1; // Start at -1 so first press = 0
    private bool isDancing = false;
    private bool isActive = false; // Controls whether this character receives input

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    private void Update()
    {
        // Only respond to input if this character is the active one
        if (!isActive) return;

        // Toggle dancing on/off with D key
        if (Input.GetKeyDown(KeyCode.D))
        {
            isDancing = !isDancing;

            if (!isDancing)
            {
                animator.Play("Idle"); // Return to Idle when dancing stops
                currentAnimationIndex = -1;
            }

            Debug.Log("Toggled Dancing: " + isDancing);
        }

        // Cycle through animations only if dancing
        if (isDancing && Input.GetKeyDown(cycleKey))
        {
            CycleAnimation();
        }
    }

    private void CycleAnimation()
    {
        if (animationStates.Length == 0)
        {
            Debug.LogWarning("No animation states defined!");
            return;
        }

        currentAnimationIndex = (currentAnimationIndex + 1) % animationStates.Length;
        string stateToPlay = animationStates[currentAnimationIndex];

        animator.CrossFade(stateToPlay, 0.2f); // Use CrossFade for smooth transitions
        Debug.Log("Playing animation: " + stateToPlay);
    }

    // 🔧 Called by CharacterManager to activate or deactivate this character's input
    public void SetActiveControl(bool isNowActive)
    {
        isActive = isNowActive;
    }
}
