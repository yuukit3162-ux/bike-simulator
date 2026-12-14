using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Linq;

public class GameMnager : MonoBehaviour
{
    public static GameMnager Insector;
    public static violationType whatSin;//罪の種類

    public Transform PlayerTranform;

    public static int stage;
    public int Countwaypoints = 0;
    
    private float fadeoutTime = 2f;

    public bool Countpls = false;
    public bool PlayerReset = false;

    public string GameStatus = "start";//start,play,finish,restart
    
    
    public CanvasGroup canvas;//uiを非表示に
    public CanvasGroup UIsgroup;//UIs
    public Text title;
    public Text explain;
    public Text explain2;
    public GameObject startbutton;
    public GameObject nextbutton;
    public Text nextbuttonText;
    private int nextint = 3;
    private int nextCount = 0;
    public GameObject penalty;//反則金
    private Text penaltytext;
    private float penaltyfloat = 0;

    public CanvasGroup Danger;//違反時の表示
    public Text DangerText;
    private Dictionary<int, string> DangerDictionary;

    //public CanvasGroup DemoDanger;
    //public Text DemoDengerText;
    //private Dictionary<int, string> DemoDangerDictionary;
    private float combo = 1f;
    public CanvasGroup comboGroup;
    private int comboCount = 0;
    private float crimeInterval = 5f;

    private Dictionary<violationType, int> violatDictionary;
    public int violatcount = 0;

    public GameObject Sun;//明るさ
    private float lightAngle = 50f;//時間 太陽の角度 50:朝 210:夜 0~360

    public CanvasGroup UIcanvas;//アルコール　反則金

    public CanvasGroup Risultgroup;
    public Text violationsNumber;
    public Text resultpenlty;
    public Text ClearTimeText;
    private float ClearTime;
    public Text Rank;//A,B,Cなどのやつ
    public Text RankText;//そのA,B,Cに対する説明
    public Text evaluation;//評価
    public CanvasGroup GameOverCanvas;

    private bool FadeoutB = false;
    private float counttime = 0;
    public bool night = false;
    public GameObject police;

    public static bool ReverseItsfirsttime;

    public arrowMnager arrowMnager;
    //public arrow2Mnager arrow2Mnager; あたまの上に出て次の場所を示すやつ
    public Image[] stars;
    public Sprite blackstar;
    public Sprite yellowstar;

    public Text ComboText;

    private int PoliceCount;
    public Transform PoliceOfficePos;
    private float PoliceTime;
    private BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

    private bool muteki;

    public http2py _LlamaChatManager;
    public Image black;
    public CanvasGroup blcakcanvas;
    public Text EDtext;
    private AudioSource audioSource;
    public AudioClip Rouya;
    public AudioClip Click;
    public AudioClip Keikoku;
    public AudioClip CheckPoint;
    public AudioClip Goal;
    public bool town;
    // UIを表示
    private void ShowUI()
    {
        Debug.Log("showUI");
        counttime = 0;
        Danger.alpha = 1f;
        //DemoDanger.alpha = 1f;
        //Danger.interactable = true;
        //Danger.blocksRaycasts = true;//いるか分からない
    }
    public GameObject[] waypoints;
    private void Awake()
    {
        Insector = this;
    }
    public enum violationType
    {
        none,//無し
        IgnoringTrafficLights,//信号無視
        RunningBackwards,//逆走(右側通行)
        smartphoneUse,//ながらスマホ
        OnTheSidewalk,//歩道走行
        FailStop, //一時不停止
        drunkDriving,//酒気帯び運転
        offLights //夜間無灯火
    }
    // Start is called before the first frame update
    async void Start()
    {
        if(SenceMnager.itisED())
        {
            GameStatus = "ED";
            //ED用です
            Debug.LogWarning("EDが実行されました");
            StartCoroutine(Fadeout(blcakcanvas));
            explain.text = "\n開発中";
            explain2.text = "";
            Risultgroup.alpha = 0;
            nextbutton.SetActive(false);
            UIsgroup.alpha = 0;
            startbutton.SetActive(false);
            return;
        }
        Debug.Log(ReverseItsfirsttime);
        UIsgroup.alpha = 1;
        startbutton.SetActive(false);

        UIcanvas.alpha = 0;
        penaltytext = penalty.GetComponent<Text>();

        Risultgroup.alpha = 0;
        Danger.alpha = 0f;

        audioSource = GetComponent<AudioSource>();

        muteki = false;
        //DemoDanger.alpha = 0f;
        //Danger.interactable = false;
        //Danger.blocksRaycasts = false;//いるか分からない

        DangerDictionary = new Dictionary<int, string>
        {
            {0, "違反なし" },
            {1, "信号無視により\r\n反則金:6000円" },
            {2 ,"逆走により\r\n反則金:6000円" },
            {3 ,"ながらスマホにより\r\n反則金:12000円" },
            {4 ,"歩道走行により\r\n反則金:6000円" },
            {5 ,"一時不停止により\r\n反則金:5000円" },
            {6 ,"酒気帯び運転により\r\n罰金:500000円" },
            {7 ,"夜間無灯火により\r\n反則金:5000円" }
        };
        //DemoDangerDictionary = new Dictionary<int, string>
        //{
        //    {0, "違反なし" },
        //    {1, "信号無視:6000円" },
        //    {2 ,"逆走:6000円" },
        //    {3 ,"ながらスマホ:12000円" },
        //    {4 ,"歩道走行:6000円" },
        //    {5 ,"一時不停止:5000円" },
        //    {6 ,"酒気帯び運転:500000円" },
        //    {7 ,"夜間無灯火:5000円" }
        //};

        violatDictionary = new Dictionary<violationType, int>
        {
            {violationType.none, 0},
            {violationType.IgnoringTrafficLights, 6000},//反則金 できた
            {violationType.RunningBackwards, 6000},//反則金 一応できた
            {violationType.smartphoneUse, 12000},//反則金　できた
            {violationType.OnTheSidewalk, 6000},//反則金　一応できた
            {violationType.FailStop, 5000},//反則金
            {violationType.drunkDriving, 500000},//罰金 できた
            {violationType.offLights, 5000},//反則金　できた

        };
        if (ReverseItsfirsttime)
        {
            nextTo();
        }
        
        //Vector3 pos = new Vector3(124, 102, -54);
        //GameObject obj = Instantiate(police, pos, Quaternion.identity);
        //subCarInfor(obj, pos, "police");
    }

    // Update is called once per frame
    void Update()
    {
        if (GameMnager.Insector.GameStatus == "ED")
        {
            return;
        }
        if (Input.GetKeyDown(KeyCode.N))
        {
            StartCoroutine(ED());
        }
        if (_LlamaChatManager == null)
            return;

        string data = string.Join(", ",
            this.GetType()
            .GetFields(flags)
            .Select(f => $"{f.Name}: {f.GetValue(this)}")
        );

        _LlamaChatManager.input(data);
        if (Input.GetKeyDown(KeyCode.A) && Input.GetKeyDown(KeyCode.M))
        {
            finishgame();
        }
        if(GameStatus == "play")
        {
            ClearTime += Time.deltaTime;
        }
        //Debug.Log(Countpls);
        if (Countpls)
        {
            if(waypoints.Length == 1)
            {
                finishgame();
                Countpls = false;
                return;
            }
            Debug.Log(Countwaypoints);
            waypoints[Countwaypoints].SetActive(false);
            Countwaypoints++;

            //waypointの表示
            if (waypoints.Length - 1 < Countwaypoints)
            {
                finishgame();
            }
            else
            {
                audioSource.PlayOneShot(CheckPoint);
                waypoints[Countwaypoints].SetActive(true);
                arrowMnager.Gettarget(waypoints[Countwaypoints].transform);
                //arrow2Mnager.Gettarget2(waypoints[Countwaypoints].transform);
            }
            Countpls = false;
        }
        //if (stage == 1 && Countpls)
        //{
        //    waypoints[Countwaypoints].SetActive(false);
        //    Countwaypoints++;
        //    //waypointの表示
        //    if (waypoints.Length - 1 < Countwaypoints)
        //    {
        //        finishgame();
        //    }
        //    else
        //    {
        //        waypoints[Countwaypoints].SetActive(true);
        //        arrowMnager.Gettarget(waypoints[Countwaypoints].transform);
        //        //arrow2Mnager.Gettarget2(waypoints[Countwaypoints].transform);
        //    }
        //    Countpls = false;
        //}
        crimeInterval += Time.deltaTime;
        if(whatSin != violationType.none)
        {
            combo += 0.1f;
            comboCount++;
            int Dnumber = (int)whatSin;
            int penalty = violatDictionary[whatSin];
            DangerText.text = DangerDictionary[Dnumber];
            //DemoDengerText.text = DemoDangerDictionary[Dnumber] + "*" + combo;
            guilty(penalty * combo);
            crimeInterval = 0;
        }
        if (crimeInterval >= 5f)
        {
            combo = 1f;
            comboCount = 0;
        }

        if (comboCount > 0)
        {
            comboGroup.alpha = 1;
        }
        else if(comboCount <= 0)
        {
            comboGroup.alpha = 0;
        }
        ComboText.text = comboCount.ToString();

        if (Input.GetKeyDown(KeyCode.F))
        {
            if (lightAngle == 50f)
                lightAngle = 310f;
            else
                lightAngle = 50f;
            Sun.transform.rotation = Quaternion.Euler(lightAngle, -30f, 0f);
            DynamicGI.UpdateEnvironment();
            if (lightAngle == 50f)
            {
                night = false;
                //WebSocketClient.webC.morning = true;
            }
            else
            {
                night = true;
                //WebSocketClient.webC.morning = false;
            }
        }
        PoliceTime += Time.deltaTime;
        if(PoliceCount > 0 && PoliceTime > 3)
        {
            Instantiate(police, PoliceOfficePos.position, Quaternion.identity);
            PoliceCount--;
            PoliceTime = 0;
        }
    }
    public void GameOver()
    {
        if (muteki)
            return;
        audioSource.PlayOneShot(Rouya);
        GameOverCanvas.alpha = 1;
        StartCoroutine(Fadeout(GameOverCanvas));
        GameStatus = "Restart";
        nextbuttonText.text = "restart";
        Rank.text = "ー";
        RankText.text = "ランクなし";
        evaluation.text = "現行犯";
        UIofAlpah();
    }
    private void guilty(float value)
    {
        audioSource.PlayOneShot(Keikoku);
        //具体的な罪状
        ShowUI();

        //playerの位置をリセット
        PlayerReset = true;
        //総額を増やす
        penaltyfloat += Mathf.Floor(value); ;
        penaltytext.text = "総額:" + penaltyfloat + "円";
        //WebSocketClient.webC.Countviolations++;
        violatcount++;
        whatSin = violationType.none;
        if(FadeoutB == false)
        {
            StartCoroutine(Fadeout(Danger));
            //StartCoroutine(Fadeout(DemoDanger));
        }
        if (violatcount > 0)
        {
            boolstar(true, stars[0]);
            PoliceCount += 1;
        }
        if (violatcount > 2)//1 2
        {
            boolstar(true, stars[1]);
            PoliceCount += 2;
        }
        if (violatcount > 4)//3 4
        {
            boolstar(true, stars[2]);
            PoliceCount += 3;
        }   
        if (violatcount > 6)//5 6
        {
            boolstar(true, stars[3]);
            PoliceCount += 4;
        }
        if (violatcount > 8)
        {
            boolstar(true, stars[4]);
            PoliceCount += 5;
        }
           
    }
    void boolstar(bool TF,Image S)
    {
        if (TF)
            S.sprite = yellowstar;
        else
            S.sprite = blackstar;

    }
    IEnumerator Fadeout(CanvasGroup canvas)
    {
        FadeoutB = true;
        yield return new WaitForSeconds(5);
        counttime = 0f;
        while (canvas.alpha > 0)
        {
            counttime += Time.deltaTime;
            float percentage = counttime / fadeoutTime;
            canvas.alpha = Mathf.Lerp(1f, 0f, percentage);
            yield return null;
        }
        FadeoutB = false;
        Debug.Log("非表示");
        canvas.alpha = 0f;
        //Danger.interactable = false;
        //Danger.blocksRaycasts = false;//いるか分からない
    }
    public void nextTo()//nextbutton
    {
        Debug.Log(GameStatus);
        audioSource.PlayOneShot(Click);
        if (GameStatus == "Restart")
        {

            explain.text = "違反したら警察が来るよ\n" +
                "ぶつかったら逮捕される";
            //インスタンス化した物体などをsyokihaitiで指定して戻す
            //for(int i = 0;i < Cars.Count; i++)
            //{
            //    Cars[i].transform.position = syokihaiti[i];
            //}
            //Risultgroup.alpha = 0;
            //nextbutton.SetActive(false);
            //UIsgroup.alpha = 1;
            //startbutton.SetActive(true);
            ReverseItsfirsttime = true;
            Debug.Log("イエーイ");
            SenceEx.next(0);
        }
        if(GameStatus == "finish")
        {
            if(stage == 4)
            {
                ReverseItsfirsttime = true;
                StartCoroutine(ED());
            }
            else
            {
                ReverseItsfirsttime = true;
                SenceEx.next();
            }
        }
        if(GameStatus == "start")
        {
            if (!ReverseItsfirsttime)
            {
                if (nextCount == 0)
                {
                    explain.text = "自転車には歩行状態(青)と\n" +
                        "走行状態(緑)がある";
                }
                if (nextCount == 1)
                {
                    explain.text = "自転車の色はspaceキーで変更";
                }
                if (nextCount == 2)
                {
                    title.text = "チュートリアル";
                    explain.text = "みどりのチェックポイントを\n" +
                        "通っていってね\n" +
                        "赤色がゴールだよ\n" +
                        "信号に注意しよう";
                }
                nextCount++;
                if (nextint == nextCount)
                {
                    startbutton.SetActive(true);
                    nextbutton.SetActive(false);

                }

            }
            else
            {
                if(stage == 0 || stage == 1)
                {
                    title.text = "チュートリアル";
                    explain.text = "警察に捕まらないように\n" +
                        "安全運転しよう";
                    startbutton.SetActive(true);
                    nextbutton.SetActive(false);
                }
                else
                {
                    explain.text = "目的地まで商品を運ぶ";
                    explain2.text = "目的地 : あの家";
                    startbutton.SetActive(true);
                    nextbutton.SetActive(false);
                }
                
            }
            
        }
        
    }
    IEnumerator ED()
    {
        counttime = 0f;
        while (blcakcanvas.alpha < 1)
        {
            counttime += Time.deltaTime;
            float percentage = counttime / 2f;
            blcakcanvas.alpha = Mathf.Lerp(0f, 1f, percentage);
            yield return null;
        }
        Debug.Log("ED表示");
        blcakcanvas.alpha = 1f;
        SenceEx.next();
    }

    public void startgame()//startbutton
    {
        audioSource.PlayOneShot(Click);
        if (stage == 0)
        {
            CountplsSetup();
            //arrow2Mnager.Gettarget2(waypoints[Countwaypoints].transform);
        }
        if (stage == 1)
        {
            CountplsSetup();
            explain.text = "車に注意";
            Risultgroup.alpha = 0;
            nextbutton.SetActive(false);
            UIsgroup.alpha = 1;
            startbutton.SetActive(true);
        }
        if (stage == 2)
        {
            CountplsSetup();
            explain.text = "目的地まで商品を運ぶ";
            explain2.text = "目的地 : あの家";
            Risultgroup.alpha = 0;
            nextbutton.SetActive(false);
            UIsgroup.alpha = 1;
            startbutton.SetActive(true);
        }
        if (stage == 3)
        {
           
           
        }
        //if (stage == 3)何秒までゴールタイムアタック的な
        //if (stage == 4)ものを配達する
        Debug.Log(ReverseItsfirsttime);
        if (GameStatus == "Restart")
        {
           
        }
        if(GameStatus == "finish")
        {

        }
        //canvas.enabled = false;
        UIsgroup.alpha = 0;
        startbutton.SetActive(false);
        GameStatus = "play";
        Debug.Log(GameStatus);
        UIcanvas.alpha = 1;
        penaltytext.text = "総額:0円";
        Debug.Log("総額リセット");
        penaltyfloat = 0;
        Risultgroup.alpha = 0;
    }
    void CountplsSetup()
    {
        Countwaypoints = 0;
        waypoints[Countwaypoints].SetActive(true);
        arrowMnager.Gettarget(waypoints[Countwaypoints].transform);
    }
    void UIofAlpah()
    {
        UIcanvas.alpha = 0;
        violationsNumber.text = "違反回数:" + violatcount;
        //WebSocketClient.webC.Countviolations = 0;
        violatcount = 0;
        resultpenlty.text = "総額:" + penaltyfloat + "円";
        ClearTimeText.text = "時間:" + ClearTime;
        ClearTime = 0;
        Risultgroup.alpha = 1;
        nextbutton.SetActive(true);
    }
    void finishgame()
    {
        audioSource.PlayOneShot(Goal);
        //playerを無敵に
        muteki = true;
        //できたリスト
        //player位置変更
        PoliceCount = 0;
        //やることリスト
        //stageの変化、地形や物体の移動
        //NPCの配置
        GameStatus = "finish";
        stage++;
        Debug.Log("finish");
        title.text = "stage" + stage;
        //int V = WebSocketClient.webC.Countviolations;
        nextbuttonText.text = "next";
        if (violatcount == 0)
        {
            Rank.text = "A";
            RankText.text = "最高ランク";
            evaluation.text = "清廉潔白";
        }
        else if (violatcount < 3)//1 2
        {
            Rank.text = "B";
            RankText.text = "ランク";
            evaluation.text = "微犯罪者";
        }
        else if (violatcount < 5)//3 4
        {
            Rank.text = "C";
            RankText.text = "ランク";
            evaluation.text = "犯罪者予備軍";
        }
        else if (violatcount < 7)//5 6
        {
            Rank.text = "D";
            RankText.text = "ランク";
            evaluation.text = "犯罪者";
        }
        else
        {
            Rank.text = "E";
            RankText.text = "最低ランク";
            evaluation.text = "重罪人";
        }
        UIofAlpah();
    }
}
