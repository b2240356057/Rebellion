using System;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    [Header("Choice Button Feedback")]
    [SerializeField] private float clickDelay = 0.25f;
    [SerializeField] private Button leftChoiceButton;
    [SerializeField] private Button rightChoiceButton;
    [SerializeField] private Sprite leftNormalSprite;
    [SerializeField] private Sprite leftClickedSprite;
    [SerializeField] private Sprite rightNormalSprite;
    [SerializeField] private Sprite rightClickedSprite;

    private bool isProcessing;
    private Selectable.Transition leftChoiceTransition;
    private Selectable.Transition rightChoiceTransition;

    public GameState currentState;
    public static GameManager Instance { get; private set;}
    public static event Action<EventCard> OnCardChanged;
    public static event Action OnGameReset;
    public static event Action<int, int, int, float> OnStatsChangeRequested;
    public static event Action OnStatsResetRequested;

    

    public List<EventCard> eventList = new List<EventCard>();
    private readonly HashSet<EventCard> pastEventList = new HashSet<EventCard>();
    private WaitForSeconds choiceDelayWait;
    

    public CharacterAnimController sadFolk;
    public CharacterAnimController angryFolk;

    private void Awake()
    {
        choiceDelayWait = new WaitForSeconds(Mathf.Max(0f, clickDelay));
    }
    
 

    void Start()
    {
        Instance = this;
        StartTheGame();
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            OnStatsChangeRequested?.Invoke(5, 0, 0, 0);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            OnStatsChangeRequested?.Invoke(-5, 0, 0, 0);
        }

        

        

    }

    private void OnEnable()
    {
        ResourceManager.OnGameResult += HandleGameResult;
        UIManager.SpaceKeyPressed +=SpaceKeyAction;
        
    }

    private void OnDisable()
    {
        ResourceManager.OnGameResult -= HandleGameResult;
        UIManager.SpaceKeyPressed -= SpaceKeyAction;
        
    }

    private void SpaceKeyAction(bool isLeftChoice)
    {
        if (isLeftChoice)
        {
            OnLeftButtonAction();
        }
        else
        {
            OnRightButtonAction();
        }
    }

    

    EventCard currentEvent;
    public void DrawRandomCard()
    {
        if (eventList == null || eventList.Count == 0)
        {
            return;
        }

        int startIndex = UnityEngine.Random.Range(0, eventList.Count);
        EventCard selectedCard = null;

        for (int offset = 0; offset < eventList.Count; offset++)
        {
            int candidateIndex = (startIndex + offset) % eventList.Count;
            EventCard candidate = eventList[candidateIndex];

            if (candidate != null && !pastEventList.Contains(candidate))
            {
                selectedCard = candidate;
                break;
            }
        }

        if (selectedCard == null)
        {
            pastEventList.Clear();
            for (int i = 0; i < eventList.Count; i++)
            {
                int candidateIndex = (startIndex + i) % eventList.Count;
                if (eventList[candidateIndex] != null)
                {
                    selectedCard = eventList[candidateIndex];
                    break;
                }
            }
        }

        if (selectedCard == null)
        {
            return;
        }

        currentEvent = selectedCard;
        pastEventList.Add(currentEvent);
        OnCardChanged?.Invoke(currentEvent);
    }

    
    public enum GameState
    {
        choosing,
        working,
        ended,
    }



    public void SkipNextEvent()
    {

        DrawRandomCard();
    }

    
    public void OnLeftButtonAction()
    {
        if (isProcessing || currentState == GameState.ended || currentEvent == null)
        {
            return;
        }

        UIManager.Instance?.LockButtons();
        isProcessing = true;
        StartCoroutine(ProcessChoice(leftChoiceButton, leftClickedSprite, leftNormalSprite, true));
    }

    public void OnRightButtonAction()
    {
        if (isProcessing || currentState == GameState.ended || currentEvent == null)
        {
            return;
        }

        UIManager.Instance?.LockButtons();
        isProcessing = true;
        StartCoroutine(ProcessChoice(rightChoiceButton, rightClickedSprite, rightNormalSprite, false));
    }

    private IEnumerator ProcessChoice(Button selectedButton, Sprite clickedSprite, Sprite normalSprite, bool isLeftChoice)
    {
        leftChoiceTransition = leftChoiceButton != null ? leftChoiceButton.transition : Selectable.Transition.None;
        rightChoiceTransition = rightChoiceButton != null ? rightChoiceButton.transition : Selectable.Transition.None;

        SetButtonLocked(leftChoiceButton);
        SetButtonLocked(rightChoiceButton);

        if (selectedButton != null)
        {
            selectedButton.transition = Selectable.Transition.None;
            selectedButton.image.sprite = clickedSprite != null ? clickedSprite : selectedButton.image.sprite;
        }

        yield return choiceDelayWait;

        if (selectedButton != null)
        {
            selectedButton.image.sprite = normalSprite != null ? normalSprite : selectedButton.image.sprite;
        }

        if (isLeftChoice)
        {
            OnStatsChangeRequested?.Invoke(currentEvent.l_population, currentEvent.l_supply, currentEvent.l_motivation, currentEvent.l_rebellion);
        }
        else
        {
            OnStatsChangeRequested?.Invoke(currentEvent.r_population, currentEvent.r_supply, currentEvent.r_motivation, currentEvent.r_rebellion);
        }

        if (currentState != GameState.ended)
        {
            SkipNextEvent();
        }
    }

    public void UnlockChoiceButtons()
    {
        RestoreButton(leftChoiceButton, leftChoiceTransition);
        RestoreButton(rightChoiceButton, rightChoiceTransition);
        isProcessing = false;
    }

    private void SetButtonLocked(Button button)
    {
        if (button == null)
        {
            return;
        }

        button.transition = Selectable.Transition.None;
        button.interactable = false;
    }

    private void RestoreButton(Button button, Selectable.Transition originalTransition)
    {
        if (button == null)
        {
            return;
        }

        button.transition = originalTransition;
        button.interactable = true;
    }
    
   
    
    public void WinState()
    {
        currentState = GameState.ended;
    }

    public void LoseState()
    {
        currentState = GameState.ended;
    }

    private void HandleGameResult(ResourceManager.GameResult result)
    {
        if (result == ResourceManager.GameResult.Won)
        {
            WinState();
        }
        else if (result == ResourceManager.GameResult.Lost)
        {
            LoseState();
        }
    }

    


    public void StartTheGame()
    {
        GameReset();
        pastEventList.Clear();
        SkipNextEvent();
    }


    public void GameReset()
    {
        OnStatsResetRequested?.Invoke();
        currentState = GameState.working;
        OnGameReset?.Invoke();
    }

    public EventCard getCurrentCard()
    {
        return currentEvent;
    }

}
