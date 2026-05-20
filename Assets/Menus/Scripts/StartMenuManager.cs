using System;
using InputsManagement;
using Leaderboard;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class StartMenuManager : MonoBehaviour, IPlayerInputsControlled
{
    [Header("Scene Reference")]
    [SerializeField] private int gameSceneIndex = 1;
    
    [SerializeField] private LeaderboardMenuManager leaderboardMenuManager;
    
    public event Action OnLeaderboardMenuOpened;

    private void Awake()
    {
        if (!leaderboardMenuManager) Debug.LogError("LeaderboardMenuManager is not assigned in the inspector");
    }

    private void Start()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void StartGame()
    {
        SceneManager.LoadScene(gameSceneIndex);
    }

    public void ReceiveAInput(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        
        StartGame();
    }

    public void ReceiveBInput(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        
        leaderboardMenuManager.SetVisibility(true);
        OnLeaderboardMenuOpened?.Invoke();
    }
    
    public void ReceiveMovementUpInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementDownInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementLeftInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementRightInput(InputAction.CallbackContext context) { }

    public void ReceiveStartInput(InputAction.CallbackContext context) { }

    public void ReceiveSelectInput(InputAction.CallbackContext context) { }

    public void ResetInputs() { }
}