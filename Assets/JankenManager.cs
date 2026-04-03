using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;


public class JankenManager : MonoBehaviour
{
    [SerializeField] private Button StartBtn;
    [SerializeField] private Button GuuBtn;
    [SerializeField] private Button TyokiBtn;
    [SerializeField] private Button PaBtn;

    //Image
    [SerializeField] private Image HandImage;
    [SerializeField] private Sprite[] handSprites;

    public GameObject Text;
    
    void Start()
    {
        StartBtn.onClick.AddListener(OnStartButtonClicked);
        GuuBtn.onClick.AddListener(OnGuuButtonClicked);
        TyokiBtn.onClick.AddListener(OnTyokiButtonClicked);
        PaBtn.onClick.AddListener(OnPaButtonClicked);
        
    }

    public void OnStartButtonCliced()
    {
        Text.SetActive(true);
    }

    public void Awake()
    {
        GuuBtn.onClick.AddListener(OnButtonClick);
        TyokiBtn.onClick.AddListener(OnButtonClick);
        PaBtn.onClick.AddListener(OnButtonClick);
    }
    
    public void OnButtonClick()
    {
        int randomIndex = UnityEngine.Random.Range(0, handSprites.Length);
        HandImage.sprite = handSprites[randomIndex];
        Debug.Log("表示する画像のインデックス" + randomIndex);

    }
    

    
    void OnStartButtonClicked()
    {
        Debug.Log("Start button clicked");
    }

    void OnGuuButtonClicked()
    {
        Debug.Log("Guu button clicked");
    }

    void OnTyokiButtonClicked()
    {
        Debug.Log("Tyoki button clicked");
    }

    void OnPaButtonClicked()
    {
        Debug.Log("Pa button clicked");
    }
}
