using System;
using System.Collections;
using System.Collections.Generic;
using APIs;
using InputsManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Leaderboard
{
    public class LeaderboardMenuManager : MonoBehaviour, IPlayerInputsControlled
    {
        [SerializeField] private LeaderboardApi leaderboardApi;
        [SerializeField] private List<DisplayLeaderboard> displayLeaderboards;
        
        
        private bool hasAlreadyBeenDisplayed = false;

        public event Action OnLeaderboardMenuClosed;

        private void Awake()
        {
            if (!leaderboardApi) Debug.LogError("LeaderboardApi is not assigned in the inspector");
        }

        public void Start()
        {
            if (displayLeaderboards.Count == 0) Debug.LogError("No DisplayLeaderboard assigned in the inspector");
            
            SetVisibility(false);
        }

        public void SetVisibility(bool isVisible)
        {
            gameObject.SetActive(isVisible);

            if (hasAlreadyBeenDisplayed || !gameObject.activeSelf) return;
            
            hasAlreadyBeenDisplayed = true;

            StartCoroutine(GetAndDisplayLeaderboardsCoroutine());
        }

        private IEnumerator GetAndDisplayLeaderboardsCoroutine()
        {
            yield return leaderboardApi.GetLeaderboard(displayLeaderboards.Count, leaderboardDto =>
            {
                for (int i = 0; i < leaderboardDto.games.Count; i++)
                {
                    displayLeaderboards[i].Display(leaderboardDto.games[i]);
                }
                
                if (leaderboardDto.games.Count < displayLeaderboards.Count)
                {
                    for (int i = leaderboardDto.games.Count; i < displayLeaderboards.Count; i++)
                    {
                        displayLeaderboards[i].Display(null);
                    }
                }
            });
        }









        public void ReceiveBInput(InputAction.CallbackContext context)
        {
            SetVisibility(false);
            OnLeaderboardMenuClosed?.Invoke();
        }
    
        public void ReceiveMovementUpInput(InputAction.CallbackContext context) { }

        public void ReceiveMovementDownInput(InputAction.CallbackContext context) { }

        public void ReceiveMovementLeftInput(InputAction.CallbackContext context) { }

        public void ReceiveMovementRightInput(InputAction.CallbackContext context) { }

        public void ReceiveAInput(InputAction.CallbackContext context) { }

        public void ReceiveStartInput(InputAction.CallbackContext context) { }

        public void ReceiveSelectInput(InputAction.CallbackContext context) { }

        public void ResetInputs() { }
    }
}