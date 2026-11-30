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
    private readonly Queue<EventCard> normalEventQueue = new Queue<EventCard>();
    private readonly List<EventCard> pastEventList = new List<EventCard>();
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
            if (OnStatsChangeRequested != null)
            {
                OnStatsChangeRequested.Invoke(5, 0, 0, 0);
            }
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (OnStatsChangeRequested != null)
            {
                OnStatsChangeRequested.Invoke(-5, 0, 0, 0);
            }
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
        if (normalEventQueue.Count == 0)
        {
            if (pastEventList.Count == 0)
            {
                return;
            }

            RefillNormalEventQueue(pastEventList);
            pastEventList.Clear();
        }

        currentEvent = normalEventQueue.Dequeue();
        pastEventList.Add(currentEvent);
        if (OnCardChanged != null)
        {
            OnCardChanged.Invoke(currentEvent);
        }
    }

    private void RefillNormalEventQueue(IEnumerable<EventCard> events)
    {
        List<EventCard> shuffledEvents = new List<EventCard>();
        foreach (EventCard eventCard in events)
        {
            if (eventCard != null)
            {
                shuffledEvents.Add(eventCard);
            }
        }

        for (int i = shuffledEvents.Count - 1; i > 0; i--)
        {
            int swapIndex = UnityEngine.Random.Range(0, i + 1);
            EventCard eventCard = shuffledEvents[i];
            shuffledEvents[i] = shuffledEvents[swapIndex];
            shuffledEvents[swapIndex] = eventCard;
        }

        normalEventQueue.Clear();
        foreach (EventCard eventCard in shuffledEvents)
        {
            normalEventQueue.Enqueue(eventCard);
        }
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
        LeaderTalking(true);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.LockButtons();
        }
        isProcessing = true;
        StartCoroutine(ProcessChoice(leftChoiceButton, leftClickedSprite, leftNormalSprite, true));
    }

    public void OnRightButtonAction()
    {
        if (isProcessing || currentState == GameState.ended || currentEvent == null)
        {
            return;
        }
        LeaderTalking(true);
        if (UIManager.Instance != null)
        {
            UIManager.Instance.LockButtons();
        }
        isProcessing = true;
        StartCoroutine(ProcessChoice(rightChoiceButton, rightClickedSprite, rightNormalSprite, false));
    }

    public void LeaderTalking(bool isTalking)
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.LeaderTalking(isTalking);
        }
    }

    private IEnumerator ProcessChoice(Button selectedButton, Sprite clickedSprite, Sprite normalSprite, bool isLeftChoice)
    {
        if (leftChoiceButton != null)
        {
            leftChoiceTransition = leftChoiceButton.transition;
        }
        else
        {
            leftChoiceTransition = Selectable.Transition.None;
        }

        if (rightChoiceButton != null)
        {
            rightChoiceTransition = rightChoiceButton.transition;
        }
        else
        {
            rightChoiceTransition = Selectable.Transition.None;
        }

        if (leftChoiceButton != null)
        {
            leftChoiceButton.transition = Selectable.Transition.None;
            leftChoiceButton.interactable = false;
        }

        if (rightChoiceButton != null)
        {
            rightChoiceButton.transition = Selectable.Transition.None;
            rightChoiceButton.interactable = false;
        }

        if (selectedButton != null)
        {
            selectedButton.transition = Selectable.Transition.None;
            if (clickedSprite != null)
            {
                selectedButton.image.sprite = clickedSprite;
            }
        }

        yield return choiceDelayWait;

        if (selectedButton != null)
        {
            if (normalSprite != null)
            {
                selectedButton.image.sprite = normalSprite;
            }
        }

        if (isLeftChoice)
        {
            if (OnStatsChangeRequested != null)
            {
                OnStatsChangeRequested.Invoke(currentEvent.l_population, currentEvent.l_supply, currentEvent.l_motivation, currentEvent.l_rebellion);
            }
        }
        else
        {
            if (OnStatsChangeRequested != null)
            {
                OnStatsChangeRequested.Invoke(currentEvent.r_population, currentEvent.r_supply, currentEvent.r_motivation, currentEvent.r_rebellion);
            }
        }

        if (currentState != GameState.ended)
        {
            EventCard followUpEvent;
            if (isLeftChoice)
            {
                followUpEvent = currentEvent.l_followUp;
            }
            else
            {
                followUpEvent = currentEvent.r_followUp;
            }

            if (followUpEvent != null)
            {
                currentEvent = followUpEvent;
                if (OnCardChanged != null)
                {
                    OnCardChanged.Invoke(currentEvent);
                }
            }
            else
            {
                SkipNextEvent();
            }
        }
    }

    public void UnlockChoiceButtons()
    {
        if (leftChoiceButton != null)
        {
            leftChoiceButton.transition = leftChoiceTransition;
            leftChoiceButton.interactable = true;
        }

        if (rightChoiceButton != null)
        {
            rightChoiceButton.transition = rightChoiceTransition;
            rightChoiceButton.interactable = true;
        }

        isProcessing = false;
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
        pastEventList.Clear();
        RefillNormalEventQueue(eventList);
        GameReset();
        SkipNextEvent();
    }


    public void GameReset()
    {
        if (OnStatsResetRequested != null)
        {
            OnStatsResetRequested.Invoke();
        }

        currentState = GameState.working;
        if (OnGameReset != null)
        {
            OnGameReset.Invoke();
        }
    }

    public EventCard getCurrentCard()
    {
        return currentEvent;
    }

}
