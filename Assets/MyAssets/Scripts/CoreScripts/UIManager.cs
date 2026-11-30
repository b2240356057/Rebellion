using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    public CharacterAnimController leader;
    
    public CharacterAnimController tenet;
    public CharacterAnimController angryFolk;

    public CharacterAnimController sadFolk;

    public EventCard emptyEvent;

    public Image chatBubbleBG;

    public static event Action UIManagerEvent;

    private int currentPopulation;
    private int currentSupply;
    private int currentMotivation;
    private float currentRebellion;
    private EventCard currentEvent;
    private Coroutine cardCoroutine;
    private Coroutine resultCoroutine;
    private Button leftButton;
    private Button rightButton;
    private WaitForSeconds normalTextWait;
    private WaitForSeconds fastTextWait;
    private WaitForSeconds walkWait;
    private WaitForSeconds textWait;

    private bool leftButtonPressed = false;
    private bool rightButtonPressed = false;

    public static event Action<bool> SpaceKeyPressed;

    private void Awake()
    {
        Instance = this;
        if (left_button != null)
        {
            leftButton = left_button.GetComponent<Button>();
        }
        else
        {
            leftButton = null;
        }

        if (right_button != null)
        {
            rightButton = right_button.GetComponent<Button>();
        }
        else
        {
            rightButton = null;
        }

        normalTextWait = new WaitForSeconds(0.05f);
        fastTextWait = new WaitForSeconds(0.000005f);
        textWait = normalTextWait;
        walkWait = new WaitForSeconds(walkDelay);
        if (UIManagerEvent != null)
        {
            UIManagerEvent.Invoke();
        }
    }

    void Start()
    {
        ClearPreviewStats();
    }

    public void Update(){
        if (Input.GetKeyDown(KeyCode.W))
        {
           textWait = fastTextWait;
        }

        if (Input.GetKeyUp(KeyCode.W))
        {
           textWait = normalTextWait;
        }


        if(Input.GetKeyDown(KeyCode.LeftArrow))
        {
            leftButtonPressed = true;
            rightButtonPressed = false;
            OnHoverL();
        }

        if(Input.GetKeyDown(KeyCode.RightArrow))
        {
            leftButtonPressed = false;
            rightButtonPressed = true;
            OnHoverR();
        }
        
        if(Input.GetKeyDown(KeyCode.Space))
        {
            HidePreviewStats();
            if (leftButtonPressed)
            {
                leftButtonPressed = false;
                rightButtonPressed = false;
                if (SpaceKeyPressed != null)
                {
                    SpaceKeyPressed.Invoke(true);
                }
            }
            else if (rightButtonPressed)
            {
                leftButtonPressed = false;
                rightButtonPressed = false;
                if (SpaceKeyPressed != null)
                {
                    SpaceKeyPressed.Invoke(false);
                }
            }
        }
    }


    [SerializeField] private GameObject left_button;
    [SerializeField] private GameObject right_button;

    [SerializeField] private TextMeshProUGUI population_label;
    [SerializeField] private TextMeshProUGUI population_preview_label;
    [SerializeField] private TextMeshProUGUI supply_label;
    [SerializeField] private TextMeshProUGUI supply_preview_label;
    [SerializeField] private TextMeshProUGUI motivation_label;
    [SerializeField] private TextMeshProUGUI motivation_preview_label;
    [SerializeField] private Slider rebellion_bar;
    [SerializeField] private TextMeshProUGUI rebellion_preview_label;


    [SerializeField] private TextMeshProUGUI chatBubble;

    [SerializeField] private TextMeshProUGUI lButtonText;
    [SerializeField] private TextMeshProUGUI rButtonText;

    [SerializeField] private GameObject restart_button;



    public void OnEnable()
    {
        ResourceManager.OnResourceChanged += UpdateUIStats;
        GameManager.OnCardChanged += SetCardFromEvent;
        GameManager.OnGameReset += UIReset;
        ResourceManager.OnGameResult += HandleGameResult;
    }

    public void OnDisable()
    {
        ResourceManager.OnResourceChanged -= UpdateUIStats;
        GameManager.OnCardChanged -= SetCardFromEvent;
        GameManager.OnGameReset -= UIReset;
        ResourceManager.OnGameResult -= HandleGameResult;
       
    }
  

    


    public void UpdateUIStats(int population,int supply,int motivation,float rebellion)
    {
        currentPopulation = population;
        currentSupply = supply;
        currentMotivation = motivation;
        currentRebellion = rebellion;
        population_label.text = "Nüfus: " + population.ToString();
        motivation_label.text = "Moral: " + motivation.ToString();
        supply_label.text = "Erzak: " + supply.ToString();
        rebellion_bar.value = rebellion;
        if (population_preview_label != null)
        {
            population_preview_label.text = "";
        }

        if (supply_preview_label != null)
        {
            supply_preview_label.text = "";
        }

        if (motivation_preview_label != null)
        {
            motivation_preview_label.text = "";
        }

        if (rebellion_preview_label != null)
        {
            rebellion_preview_label.text = "";
        }
    }

    private void SetCardFromEvent(EventCard card)
    {   
        currentEvent = card;
        if (cardCoroutine != null)
        {
            StopCoroutine(cardCoroutine);
        }
        if (resultCoroutine != null)
        {
            StopCoroutine(resultCoroutine);
            resultCoroutine = null;
        }
        HidePreviewStats();
        LockButtons();
        //disableButtons(); Karakter ekrandan çıkmadan önce butonları devre dışı bırakmak, butonun basıldığı an gitmesine sebep oluyor. Bu yüzden bu satırı yorum satırı yaptım.
        cardCoroutine = StartCoroutine(SetCard(card));
    }

    

    private void HandleGameResult(ResourceManager.GameResult result)
    {
        if (result == ResourceManager.GameResult.Won)
        {
            if (cardCoroutine != null)
            {
                StopCoroutine(cardCoroutine);
                cardCoroutine = null;
            }
            if (resultCoroutine != null)
            {
                StopCoroutine(resultCoroutine);
            }
            resultCoroutine = StartCoroutine(WinMessage());
            restart_button.SetActive(true);
        }
        else if (result == ResourceManager.GameResult.Lost)
        {
            if (cardCoroutine != null)
            {
                StopCoroutine(cardCoroutine);
                cardCoroutine = null;
            }
            if (resultCoroutine != null)
            {
                StopCoroutine(resultCoroutine);
            }
            resultCoroutine = StartCoroutine(LoseMessage());
            restart_button.SetActive(true);
        }
    }



    public void LockButtons()
    {
        if (leftButton != null)
        {
            leftButton.interactable = false;
        }

        if (rightButton != null)
        {
            rightButton.interactable = false;
        }
    }

    public void UnlockButtons()
    {
        if (leftButton != null)
        {
            leftButton.interactable = true;
        }

        if (rightButton != null)
        {
            rightButton.interactable = true;
        }
    }

    public void disableButtons()
    {
        left_button.SetActive(false);
        right_button.SetActive(false);
    }

    public void activateButtons()
    {
        left_button.SetActive(true);
        right_button.SetActive(true);
    }

    public void SetButtons(string lbuttonText,string rbuttonText)
    {
        lButtonText.text = lbuttonText;
        rButtonText.text = rbuttonText;
    }

    public void SetStory(string _story)
    {
        chatBubble.text = _story;
    }

    public IEnumerator SetCard(EventCard currentEvent)
    {
        LockButtons();

        if (sadFolk.transform.localPosition.x != 10f)
        {
            yield return StartCoroutine(sadFolkWalk(10f));
        }

        if (angryFolk.transform.localPosition.x != 10f)
        {
            yield return StartCoroutine(angryFolkWalk(10f));
        }

        ResetCharacterPositions();
        chatBubble.text = "";
        LeaderTalking(false);
        disableButtons();
        HidePreviewStats();
        
        tenet.StopTalking();

        if (currentEvent.messenger == EventCard.messageSource.tenet)
        {
            chatBubbleBG.rectTransform.localScale = new Vector3(1, 1, 1); // Flip the chat bubble background for tenet
            tenet.StartTalking();
        }
        else if (currentEvent.messenger == EventCard.messageSource.folk)
        {
            chatBubbleBG.rectTransform.localScale = new Vector3(-1, 1, 1);
            if (currentEvent.emotion == EventCard.messageEmotion.angry)
            {
                yield return StartCoroutine(angryFolkWalk(7f));
                angryFolk.StartTalking();
            }
            else if (currentEvent.emotion == EventCard.messageEmotion.sad)
            {
                yield return StartCoroutine(sadFolkWalk(7f));
                sadFolk.StartTalking();
            }
        }

        StringBuilder storyBuilder = new StringBuilder(currentEvent.story.Length);
        foreach (char c in currentEvent.story)
        {
            storyBuilder.Append(c);
            chatBubble.text = storyBuilder.ToString();
            yield return textWait;
        }

        if (currentEvent.messenger == EventCard.messageSource.tenet)
        {
            tenet.StopTalking();
        }
        else if (currentEvent.messenger == EventCard.messageSource.folk)
        {
            if (currentEvent.emotion == EventCard.messageEmotion.angry)
            {
                angryFolk.StopTalking();
            }
            else
            {
                sadFolk.StopTalking();
            }
        }
        lButtonText.text = currentEvent.lButtonText;
        rButtonText.text = currentEvent.rButtonText;
        activateButtons();
        UnlockButtons();
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UnlockChoiceButtons();
        }
        cardCoroutine = null;
    }

    public void ResetCharacterPositions()
    {
        angryFolk.transform.localPosition = new Vector3(10f, angryFolk.transform.localPosition.y, angryFolk.transform.localPosition.z);
        sadFolk.transform.localPosition = new Vector3(10f, sadFolk.transform.localPosition.y, sadFolk.transform.localPosition.z);
    }




    float walkDelay=0.1f;
    

     public IEnumerator angryFolkWalk(float targetX)
        {
    angryFolk.StartWalking();
    
    // Karakterin yönünü çevir
    if(targetX < angryFolk.transform.localPosition.x)
    {
        angryFolk.transform.localScale = new Vector3(0.263f, angryFolk.transform.localScale.y, 0.263f); 
    }
    else
    {
        angryFolk.transform.localScale = new Vector3(-0.263f, angryFolk.transform.localScale.y, 0.263f); 
    }


    
    
    // Karakterin mevcut X pozisyonu ile hedef X arasındaki fark 0.01'den büyük olduğu sürece yürü
    while (Mathf.Abs(targetX - angryFolk.transform.localPosition.x) > 0.01f)
    {
        // MoveTowards: Mevcut konumdan hedefe doğru belirlediğin hızda (0.2f) pürüzsüzce ilerler
        // Hedefi asla ıskalamaz, tam hedefe geldiğinde durur.

        float yeniX = Mathf.MoveTowards(angryFolk.transform.localPosition.x, targetX, 0.2f);
        
        angryFolk.transform.localPosition = new Vector3(yeniX, angryFolk.transform.localPosition.y, angryFolk.transform.localPosition.z);
        
        yield return walkWait;
    }
    
    angryFolk.StopWalking();
}

    public IEnumerator sadFolkWalk(float targetX)
{
    sadFolk.StartWalking();
    
    // Karakterin yönünü çevir
    if(targetX < sadFolk.transform.localPosition.x)
    {
        sadFolk.transform.localScale = new Vector3(0.263f, sadFolk.transform.localScale.y, 0.263f); 
    }
    else
    {
        sadFolk.transform.localScale = new Vector3(-0.263f, sadFolk.transform.localScale.y, 0.263f); 
    }
    
    // Karakterin mevcut X pozisyonu ile hedef X arasındaki fark 0.01'den büyük olduğu sürece yürü
    while (Mathf.Abs(targetX - sadFolk.transform.localPosition.x) > 0.01f)
    {
        // MoveTowards: Mevcut konumdan hedefe doğru belirlediğin hızda (0.2f) pürüzsüzce ilerler
        // Hedefi asla ıskalamaz, tam hedefe geldiğinde durur.

        float yeniX = Mathf.MoveTowards(sadFolk.transform.localPosition.x, targetX, 0.2f);
        
        sadFolk.transform.localPosition = new Vector3(yeniX, sadFolk.transform.localPosition.y, sadFolk.transform.localPosition.z);
        
        yield return walkWait;
    }
    
    sadFolk.StopWalking();
}

    public void LeaderTalking(bool isTalking)
    {
        if (isTalking)
        {
            leader.StartTalking();
        }
        else
        {
            leader.StopTalking();
        }
    }

    public IEnumerator WinMessage()
    {
        chatBubbleBG.rectTransform.localScale = new Vector3(1, 1, 1);
        string winMessage = "EFENDİM ARTIK KOCAMAN BİR ORDUMUZ VAR!!!!";
        chatBubble.text = "";
        disableButtons();
        StringBuilder messageBuilder = new StringBuilder(winMessage.Length);
        foreach(char C in winMessage)
        {
            messageBuilder.Append(C);
            chatBubble.text = messageBuilder.ToString();
            yield return normalTextWait;
        }
        resultCoroutine = null;
    }


    public IEnumerator LoseMessage()
    {
        chatBubbleBG.rectTransform.localScale = new Vector3(1, 1, 1);
        string winMessage = "efendim üzgünüm ama bütün birlikler toplandı ve üstümüze doğru geliyorlar...";
        chatBubble.text = "";
        disableButtons();
        StringBuilder messageBuilder = new StringBuilder(winMessage.Length);
        foreach (char C in winMessage)
        {
            messageBuilder.Append(C);
            chatBubble.text = messageBuilder.ToString();
            yield return normalTextWait;
        }
        resultCoroutine = null;
    }


    public void UIReset()
    {
        if (cardCoroutine != null)
        {
            StopCoroutine(cardCoroutine);
            cardCoroutine = null;
        }
        if (resultCoroutine != null)
        {
            StopCoroutine(resultCoroutine);
            resultCoroutine = null;
        }
        chatBubble.text = "";
        disableButtons();
        HidePreviewStats();
        ResetCharacterPositions();
        tenet.StopTalking();
        angryFolk.StopTalking();
        sadFolk.StopTalking();
        LeaderTalking(false);
        restart_button.SetActive(false);
    }


    public void OnHoverL()
    {
        if (currentEvent == null)
        {
            return;
        }

        ShowPreviewStats(currentEvent.l_population, currentEvent.l_supply, currentEvent.l_motivation, currentEvent.l_rebellion);
    }

    public void OnHoverR()
    {
        if (currentEvent == null)
        {
            return;
        }

        ShowPreviewStats(currentEvent.r_population, currentEvent.r_supply, currentEvent.r_motivation, currentEvent.r_rebellion);
    }




    public void ShowPreviewStats(int prePopulation,int preSupply,int preMotivation,int preRebellion)
    {
        population_label.text = "Nüfus: " + currentPopulation.ToString();
        supply_label.text = "Erzak: " + currentSupply.ToString();
        motivation_label.text = "Moral: " + currentMotivation.ToString();

        SetPreviewStat(population_preview_label, prePopulation);
        SetPreviewStat(supply_preview_label, preSupply);
        SetPreviewStat(motivation_preview_label, preMotivation);
        SetPreviewStat(rebellion_preview_label, preRebellion);
        rebellion_bar.value = currentRebellion;
    }

    private void SetPreviewStat(TextMeshProUGUI previewLabel, int change)
    {
        if (previewLabel != null)
        {
            if (change != 0)
            {
                previewLabel.text = "*";
            }
            else
            {
                previewLabel.text = "";
            }
        }
    }

    private void ClearPreviewStats()
    {
        if (population_preview_label != null)
        {
            population_preview_label.text = "";
        }

        if (supply_preview_label != null)
        {
            supply_preview_label.text = "";
        }

        if (motivation_preview_label != null)
        {
            motivation_preview_label.text = "";
        }

        if (rebellion_preview_label != null)
        {
            rebellion_preview_label.text = "";
        }
    }

    public void HidePreviewStats()
    {
        population_label.text = "Nüfus: " + currentPopulation.ToString();
        motivation_label.text = "Moral: " + currentMotivation.ToString();
        supply_label.text = "Erzak: " + currentSupply.ToString();
        ClearPreviewStats();
        rebellion_bar.value = currentRebellion;
    }

}
