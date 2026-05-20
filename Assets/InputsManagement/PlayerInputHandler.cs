using GameManagement;
using OrderChoice;
using System.Collections;
using Leaderboard;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InputsManagement
{
    public class PlayerInputHandler : MonoBehaviour
    {
        [Header("Game References")]
        [SerializeField] private GameManager gameManager;
        
        [Header("Player References")]
        [SerializeField] private CharacterInputHandler characterInputHandler;
        
        [Header("Input Handlers")]
        [SerializeField] private OrderChoiceManager orderChoiceInputHandler;
        [SerializeField] private StartMenuManager startMenuInputHandler;
        [SerializeField] private EndMenuManager endMenuInputHandler;
        [SerializeField] private NameMenuManager nameMenuInputHandler;
        [SerializeField] private LeaderboardMenuManager leaderboardMenuInputHandler;

        [Header("Assemblers Reference")]
        [SerializeField] private SimonInputManager plasticAssembler;
        [SerializeField] private QTEInputManager metalAssembler;
        [SerializeField] private MillingInputHandler woodAssembler;
        
        [Header("Start Menu")]
        [SerializeField] private bool isStartMenu = false;
        
        private IPlayerInputsControlled currentInputHandler;
        private bool hasChangedInputHandler;

        private void Start()
        {
            if (isStartMenu)
            {
                if (startMenuInputHandler)
                {
                    currentInputHandler = startMenuInputHandler;
                    startMenuInputHandler.OnLeaderboardMenuOpened += ReceiveLeaderboardMenuOpened;
                }
                else Debug.LogError("StartMenuManager is not assigned in the inspector");
                
                if (leaderboardMenuInputHandler) leaderboardMenuInputHandler.OnLeaderboardMenuClosed += ReceiveLeaderboardMenuClosed;
                else Debug.LogError("LeaderboardMenuManager is not assigned in the inspector");

            }
            else
            {
                if (orderChoiceInputHandler)
                {
                    orderChoiceInputHandler.OnOrderSelected += ReceiveOrderSelected;

                    currentInputHandler = orderChoiceInputHandler;
                }
                else Debug.LogError("OrderChoiceManager is not assigned in the inspector");

                if (!characterInputHandler) Debug.LogError("CharacterInputHandler is not assigned in the inspector");
                
                if (endMenuInputHandler) endMenuInputHandler.OnEndMenuPassed += ReceiveEndMenuPassed;
                else Debug.LogError("EndMenuManager is not assigned in the inspector");
                
                 if (!nameMenuInputHandler) Debug.LogError("NameMenuManager is not assigned in the inspector");
                 
                 

                if (gameManager)
                {
                    gameManager.OnGameFinished += ReceiveGameFinished;

                    gameManager.DeliveryPoint.OnItemDelivered += ReceiveItemDelivered;

                    gameManager.WoodAssembler.OnOrderCompleted += ReceiveWoodAssemblerOrderCompleted;
                    gameManager.MetalAssembler.OnOrderCompleted += ReceiveMetalAssemblerOrderCompleted;
                    gameManager.PlasticAssembler.OnOrderCompleted += ReceivePlasticAssemblerOrderCompleted;
                    gameManager.CustomManager.OnEnter += EnterCustom;
                }
                else Debug.LogError("GameManager is not assigned in the inspector");
            }
        }

        public void ReceiveMovementUpInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
            
            hasChangedInputHandler = false;
            currentInputHandler?.ReceiveMovementUpInput(context);
        }
        
        public void ReceiveMovementDownInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
            
            hasChangedInputHandler = false;
            currentInputHandler?.ReceiveMovementDownInput(context);
        }
        
        public void ReceiveMovementLeftInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
            
            hasChangedInputHandler = false;
            currentInputHandler?.ReceiveMovementLeftInput(context);
        }
        
        public void ReceiveMovementRightInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
            
            hasChangedInputHandler = false;
            currentInputHandler?.ReceiveMovementRightInput(context);
        }
        
        public void ReceiveAInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
            
            hasChangedInputHandler = false;
            
            currentInputHandler?.ReceiveAInput(context);
        }
        
        public void ReceiveBInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
                
            hasChangedInputHandler = false;
            
            currentInputHandler?.ReceiveBInput(context);
        }
        
        public void ReceiveStartInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
                
            hasChangedInputHandler = false;

            currentInputHandler?.ReceiveStartInput(context);
        }
        
        public void ReceiveSelectInput(InputAction.CallbackContext context)
        {
            if (!context.started && hasChangedInputHandler) return;
                
            hasChangedInputHandler = false;
            
            currentInputHandler?.ReceiveSelectInput(context);
        }

        private void ReceiveGameFinished(bool _, bool __)
        {
            currentInputHandler?.ResetInputs();
            currentInputHandler = endMenuInputHandler;
            hasChangedInputHandler = true;
        }
        
        private void ReceiveEndMenuPassed()
        {
            currentInputHandler?.ResetInputs();
            currentInputHandler = nameMenuInputHandler;
            hasChangedInputHandler = true;
        }
        
        private void ReceiveLeaderboardMenuOpened()
        {
            currentInputHandler?.ResetInputs();
            currentInputHandler = leaderboardMenuInputHandler;
            hasChangedInputHandler = true;
        }

        private void ReceiveLeaderboardMenuClosed()
        {
            currentInputHandler?.ResetInputs();
            currentInputHandler = startMenuInputHandler;
            hasChangedInputHandler = true;
        }

        private void ReceiveItemDelivered(int _)
        {
            currentInputHandler.ResetInputs();
            currentInputHandler = orderChoiceInputHandler;
            hasChangedInputHandler = true;
        }

        private void ReceiveOrderSelected()
        {
            currentInputHandler = characterInputHandler;
            hasChangedInputHandler = true;
        }

        private void ReceiveWoodAssemblerOrderCompleted()
        {
            currentInputHandler.ResetInputs();
            currentInputHandler = woodAssembler;
            hasChangedInputHandler = true;

            woodAssembler.millingMachine.millingMachineManager.OnAssembleurActivityEnd += ReceiveAssemblerActivityEnd;
        }

        private void ReceiveAssemblerActivityEnd(bool value, Assembler assembler)
        {
            //woodAssembler.SimonManager.OnAssembleurActivityEnd -= ReceiveWoodAssemblerActivityEnd;

            currentInputHandler?.ResetInputs();
            hasChangedInputHandler = true;

            if (value)
            {
                currentInputHandler = null;
                StartCoroutine(WaitForCraft(assembler));
            }
            else
            {
                currentInputHandler = characterInputHandler;
                assembler.OnAssembleurActivityExit(false);
            }

        }

        private IEnumerator WaitForCraft(Assembler assembler)
        {
            yield return new WaitForSeconds(4f);
            currentInputHandler = characterInputHandler;
            currentInputHandler.ResetInputs();
            hasChangedInputHandler = true;
            assembler.OnAssembleurActivityExit(true);
        }

        private void ReceiveMetalAssemblerOrderCompleted()
        {
            metalAssembler.OnActivityEnd += ReceiveAssemblerActivityEnd;
            currentInputHandler.ResetInputs();
            currentInputHandler = metalAssembler;
            hasChangedInputHandler = true;
        }

        private void ReceivePlasticAssemblerOrderCompleted()
        {
            plasticAssembler.SimonManager.OnAssembleurActivityEnd += ReceiveAssemblerActivityEnd;
            currentInputHandler.ResetInputs();
            currentInputHandler = plasticAssembler;
            hasChangedInputHandler = true;
        }

        private void EnterCustom(SO_CollectableItem _)
        {
            gameManager.CustomManager.OnExit += ExitCustom;
            currentInputHandler.ResetInputs();
            currentInputHandler = gameManager.CustomManager.customInput;
            hasChangedInputHandler = true;
        }

        private void ExitCustom()
        {
            currentInputHandler?.ResetInputs();
            hasChangedInputHandler = true;
            currentInputHandler = characterInputHandler;
        }

        private void OnDestroy()
        {
            if (orderChoiceInputHandler)
                orderChoiceInputHandler.OnOrderSelected -= ReceiveOrderSelected;

            if (gameManager)
            {
                gameManager.DeliveryPoint.OnItemDelivered -= ReceiveItemDelivered;

                gameManager.WoodAssembler.OnOrderCompleted -= ReceiveWoodAssemblerOrderCompleted;
                gameManager.MetalAssembler.OnOrderCompleted -= ReceiveMetalAssemblerOrderCompleted;
                gameManager.PlasticAssembler.OnOrderCompleted -= ReceivePlasticAssemblerOrderCompleted;
            }
            
                if (endMenuInputHandler) endMenuInputHandler.OnEndMenuPassed -= ReceiveEndMenuPassed;
        }
    }
}