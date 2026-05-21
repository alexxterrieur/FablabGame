using System.Collections;
using APIs;
using GameManagement;
using InputsManagement;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class NameMenuManager : MonoBehaviour, IPlayerInputsControlled
{
    [Header("Scene Reference")]
    [SerializeField] private GameManager gameManager;
    [SerializeField] private EndMenuManager endMenuManager;
    [SerializeField] private TMP_InputField firstNameInputField;
    [SerializeField] private TMP_InputField secondNameInputField;
    
    [Header("Settings")]
    [SerializeField] private int mainMenuSceneIndex = 0;
    
    [Header("Api references")]
    [SerializeField] private PlayerApi playerApi;

    private void Awake()
    {
        if (endMenuManager) endMenuManager.OnEndMenuPassed += ReceiveEndMenuPassed;
        else Debug.LogError("EndMenuManager is not assigned in the inspector");
        
        if (!gameManager) Debug.LogError("GameManager is not assigned in the inspector");
    }

    private void Start()
    {
        SetVisibility(false);
    }
    
    private void ReceiveEndMenuPassed()
    {
        SetVisibility(true);
    }
    
    private void SetVisibility(bool isVisible)
    {
        gameObject.SetActive(isVisible);
        
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isVisible;
    }
    
    public void ReceiveAInput(InputAction.CallbackContext context)
    {
        if (!context.started) return;
        
        if (firstNameInputField.isFocused || secondNameInputField.isFocused) return;
        
        string firstName = firstNameInputField.text;
        string secondName = secondNameInputField.text;
        int gameId = gameManager.IdGameReceivedFromServer;
        StartCoroutine(AssignPlayerToGameCoroutine(firstName, secondName, gameId));
    }
    
    private IEnumerator AssignPlayerToGameCoroutine(string firstName, string secondName, int gameId)
    {
        yield return playerApi.AssignPlayerToGameCoroutine(firstName, secondName, gameId);
        
        SceneManager.LoadScene(mainMenuSceneIndex);
    }
    
    private void OnDestroy()
    {
        if (endMenuManager) endMenuManager.OnEndMenuPassed -= ReceiveEndMenuPassed;
    }
    
    public void ReceiveMovementUpInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementDownInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementLeftInput(InputAction.CallbackContext context) { }

    public void ReceiveMovementRightInput(InputAction.CallbackContext context) { }
    
    public void ReceiveBInput(InputAction.CallbackContext context) { }

    public void ReceiveStartInput(InputAction.CallbackContext context) { }

    public void ReceiveSelectInput(InputAction.CallbackContext context) { }

    public void ResetInputs() { }
}