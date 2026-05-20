using System;
using System.Collections;
using System.Collections.Generic;
using APIs;
using APIs.DTOs;
using DeliveryPoint;
using Player.Script;
using PlayerPrefsManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GameManagement
{
    public class GameManager : MonoBehaviour
    {
        [Header("Game Management References")]
        [SerializeField] private DeliveryPointManagement deliveryPointManagement;
        [SerializeField] private CountdownTimer countdownTimer;
        [SerializeField] private PlayerScore playerScore;
        [SerializeField] private OrderManager orderManager;
        [SerializeField] private List<AssemblerInteraction> assemblers = new();
        [SerializeField] private AssemblerInteraction woodAssembler;
        [SerializeField] private AssemblerInteraction metalAssembler;
        [SerializeField] private AssemblerInteraction plasticAssembler;
        [SerializeField] private CustomManager customManager;
        [SerializeField] private MillingMachine millingMachine;
        
        [SerializeField] private int sceneToLoadIndex = 0;
        
        [Header("Api references")]
        [SerializeField] private GameApi gameApi;
        
        public event Action<bool, bool> OnGameFinished;
        public event Action<bool> OnGamePaused;
        
        private int idGameReceivedFromServer = -1;

        private void Awake()
        {
            if (countdownTimer) countdownTimer.onTimerFinished.AddListener(ReceiveTimerFinished);
            else Debug.LogError("CountdownTimer is not assign in the inspector");
            
            if (deliveryPointManagement) deliveryPointManagement.OnItemDelivered += ReceiveItemDelivered;
            else Debug.LogError("DeliveryPointManagement is not assigned in the inspector");
            
            if (orderManager) orderManager.OnOrderChanged += ReceiveOrderChanged;
            else Debug.LogError("OrderManager is not assigned in the inspector");

            if (!woodAssembler)    Debug.LogError("woodAssembler is not assigned in the inspector");
            if (!metalAssembler)   Debug.LogError("metalAssembler is not assigned in the inspector");
            if (!plasticAssembler) Debug.LogError("plasticAssembler is not assigned in the inspector");
            if (!customManager) Debug.LogError("custom interaction is not assigned in the inspector");
            if (!millingMachine) Debug.LogError("Milling Machine is not assigned in the inspector");
            
            if (!gameApi) Debug.LogError("GameApi is not assigned in the inspector");
        }

        public void PauseGame()
        {
            Time.timeScale = 0;
            OnGamePaused?.Invoke(true);
        }
        
        public void ResumeGame()
        {
            Time.timeScale = 1;
            OnGamePaused?.Invoke(false);
        }
        
        public bool IsGamePaused()
        {
            return Time.timeScale == 0;
        }
        
        public void RestartGame()
        {
            Time.timeScale = 1;
            SceneManager.LoadScene(sceneToLoadIndex);
        }

        private void ReceiveTimerFinished()
        {
            if (deliveryPointManagement.IsDelivering)
                deliveryPointManagement.ForceDeliverItem();
            
            StartCoroutine(ReceiveTimerFinishedCoroutine());
        }

        private IEnumerator ReceiveTimerFinishedCoroutine()
        {
            yield return new WaitForEndOfFrame();

            gameApi.SendGame(deliveryPointManagement.OrdersDelivered, dto => StartCoroutine(ReceiveGameSentCoroutine(dto)));
        }
        
        private IEnumerator ReceiveGameSentCoroutine(GameResponseDto response)
        {
            yield return new WaitForEndOfFrame();
            
            Debug.Log("Game sent successfully: " + response);
         
            idGameReceivedFromServer = response.gameId;
            
            if (response.totalScore != playerScore.Score)
            {
                Debug.LogError($"The score computed by the server is different from the score computed by the client. Server score: {response.totalScore} Client score: {playerScore.Score}");
                playerScore.Score = response.totalScore;
            }
            
            int highScore = PlayerPrefs.GetInt(PlayerPrefsKeys.HighScoreKey);
            int dailyScore = PlayerPrefs.GetInt(PlayerPrefsKeys.DailyScoreKey);
            int currentScore = playerScore.Score;
            bool betterScore = currentScore > highScore;
            bool betterDailyScore = currentScore > dailyScore;

            if (betterScore)
                PlayerPrefs.SetInt(PlayerPrefsKeys.HighScoreKey, currentScore);
            if(betterDailyScore)
                PlayerPrefs.SetInt(PlayerPrefsKeys.DailyScoreKey, currentScore);


            OnGameFinished?.Invoke(betterScore, betterDailyScore);
        }

        private void ReceiveItemDelivered(int orderPoints)
        {
            playerScore.IncreaseScore(orderPoints);
            countdownTimer.SetRunning(false);
        }
        
        private void ReceiveOrderChanged(SO_Order order)
        {
            foreach (var assembler in assemblers)
            {
                assembler.SetCurrentOrder(order);
            }

            woodAssembler.SetCurrentOrder(order);
            metalAssembler.SetCurrentOrder(order);
            plasticAssembler.SetCurrentOrder(order);
            deliveryPointManagement.SetCurrentOrder(order);
            
            countdownTimer.SetRunning(true);
            
            millingMachine.SetCurrentOrder(order);
        }
        
        public PlayerScore PlayerScore => playerScore;
        public DeliveryPointManagement DeliveryPoint => deliveryPointManagement;
        public AssemblerInteraction WoodAssembler => woodAssembler;
        public AssemblerInteraction MetalAssembler => metalAssembler;
        public AssemblerInteraction PlasticAssembler => plasticAssembler;
        public CustomManager CustomManager => customManager;
        
        public int IdGameReceivedFromServer => idGameReceivedFromServer;

        private void OnDestroy()
        {
            if (countdownTimer)
                countdownTimer.onTimerFinished.RemoveListener(ReceiveTimerFinished);

            if (deliveryPointManagement)
                deliveryPointManagement.OnItemDelivered -= ReceiveItemDelivered;
            
            if (orderManager)
                orderManager.OnOrderChanged -= ReceiveOrderChanged;
        }
    }
}