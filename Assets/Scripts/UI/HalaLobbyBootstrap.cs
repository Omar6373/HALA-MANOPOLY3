using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using HalaManopoly.Foundation;
using HalaManopoly.Accounts;
using HalaManopoly.Social;
using HalaManopoly.Rooms;
using HalaManopoly.UI;

namespace HalaManopoly
{
    /// <summary>Portrait lobby layout aligned to the supplied Figma game-selection screen.</summary>
    public sealed class HalaLobbyBootstrap : MonoBehaviour
    {
        private GameObject canvasRoot;
        private RectTransform gamesView;
        private Text statusText;
        private HalaCurvedGameCarousel carousel;
        private Text sectionTitle;
        private Text selectedGameTitle;
        private Text selectedGameSubtitle;
        private HalaAccountScreen accountScreen;
        private HalaAccountProfile activeGuest;
        private readonly Color panel = HalaDesignTokens.SmokyBlack;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateLobby()
        {
            if (FindObjectOfType<HalaLobbyBootstrap>() != null) return;
            GameObject root = new GameObject("HALA_MANOPOLY_RUNTIME");
            DontDestroyOnLoad(root); root.AddComponent<HalaLobbyBootstrap>();
        }
        private void Start(){EnsureEventSystem();BuildLobby();}
        private static void EnsureEventSystem()
        {
            if(FindObjectOfType<EventSystem>()!=null)return;
            GameObject es=new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));DontDestroyOnLoad(es);
        }
        private void BuildLobby()
        {
            canvasRoot=new GameObject("HALA Lobby Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvasRoot.transform.SetParent(transform,false);
            Canvas canvas=canvasRoot.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler=canvasRoot.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution=new Vector2(HalaDesignTokens.ReferenceWidth,HalaDesignTokens.ReferenceHeight);scaler.matchWidthOrHeight=.5f;
            RectTransform bg=MakePanel("Background",canvasRoot.transform,HalaDesignTokens.DeepCharcoal);Stretch(bg);
            BuildTopBar(bg);BuildGamesView(bg);BuildBottomNavigation(bg);BuildStatus(bg);
        }
        private void BuildTopBar(Transform parent)
        {
            RectTransform top=MakePanel("TopHUD",parent,new Color32(22,21,20,255));SetRect(top,.025f,.925f,.975f,.99f);
            CreateHudButton(top,"⚙",0f,.13f,()=>ShowStatus("الإعدادات"));
            CreateHudButton(top,"المتجر",.13f,.29f,()=>ShowStatus("المتجر"));
            CreateHudButton(top,"💎  +",.29f,.49f,()=>ShowStatus("رصيد الجواهر"));
            CreateHudButton(top,"ذهب  +",.49f,.69f,()=>ShowStatus("رصيد الذهب"));
            CreateHudButton(top,"●",.69f,.84f,OpenProfileOrAccount);
            CreateHudButton(top,"⋮",.84f,1f,()=>ShowStatus("المزيد"));
        }
        private void BuildInfoCards(Transform parent)
        {
            CreateInfoCard(parent,"الدوري","الموسم الحالي",.025f,.485f);
            CreateInfoCard(parent,"الترتيب","ترتيب اللاعبين",.515f,.975f);
        }
        private void CreateInfoCard(Transform parent,string title,string subtitle,float x0,float x1)
        {
            RectTransform card=MakePanel("Card_"+title,parent,new Color32(37,31,27,255));
            SetRect(card,x0,.835f,x1,.91f);
            Image image=card.GetComponent<Image>();image.color=new Color32(44,35,29,255);
            Text head=CreateText(card,title,25,HalaDesignTokens.MetallicGold,TextAnchor.MiddleCenter,true);
            SetRect(head.rectTransform,.04f,.43f,.96f,.92f);
            Text sub=CreateText(card,subtitle,16,HalaDesignTokens.SecondaryText,TextAnchor.MiddleCenter,false);
            SetRect(sub.rectTransform,.04f,.06f,.96f,.48f);
            Outline outline=card.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.67f,.43f,.2f,.55f);outline.effectDistance=new Vector2(1.5f,-1.5f);
        }
        private void CreateHudButton(Transform parent,string label,float x0,float x1,UnityEngine.Events.UnityAction action)
        {
            GameObject go=new GameObject("HUD_"+label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);
            SetRect(go.GetComponent<RectTransform>(),x0,.08f,x1,.92f);
            go.GetComponent<Image>().color=new Color32(47,39,32,255);
            Button b=go.GetComponent<Button>();b.targetGraphic=go.GetComponent<Image>();b.onClick.AddListener(action);
            Text t=CreateText(go.transform,label,18,HalaDesignTokens.WarmWhite,TextAnchor.MiddleCenter,true);Stretch(t.rectTransform);
        }
        private void BuildGamesView(Transform parent)
        {
            gamesView=MakePanel("GamesView",parent,HalaDesignTokens.DeepCharcoal);SetRect(gamesView,.02f,.145f,.98f,.92f);
            BuildInfoCards(gamesView);
            Text heading=CreateText(gamesView,"اختر لعبتك",36,HalaDesignTokens.WarmWhite,TextAnchor.MiddleCenter,true);
            SetRect(heading.rectTransform,.05f,.735f,.95f,.815f);
            Text hint=CreateText(gamesView,"اسحب لاختيار اللعبة",18,HalaDesignTokens.SecondaryText,TextAnchor.MiddleCenter,false);
            SetRect(hint.rectTransform,.05f,.69f,.95f,.74f);
            RectTransform area=MakePanel("CircularGameCarousel",gamesView,new Color(0,0,0,0));
            SetRect(area,.015f,.30f,.985f,.69f);area.GetComponent<Image>().color=Color.clear;
            carousel=area.gameObject.AddComponent<HalaCurvedGameCarousel>();
            carousel.OnGameSelected=OnGameSelected;carousel.OnGameConfirmed=OnGameConfirmed;carousel.Build(area);
            selectedGameTitle=CreateText(gamesView,"مانوبولي",34,HalaDesignTokens.MetallicGold,TextAnchor.MiddleCenter,true);
            SetRect(selectedGameTitle.rectTransform,.05f,.235f,.95f,.30f);
            selectedGameSubtitle=CreateText(gamesView,"MANOPOLY",17,HalaDesignTokens.SecondaryText,TextAnchor.MiddleCenter,false);
            SetRect(selectedGameSubtitle.rectTransform,.05f,.205f,.95f,.245f);
            Button start=CreateActionButton(gamesView,"ابدأ اللعب",.17f,.83f,()=>{if(carousel!=null)carousel.ConfirmSelection();});
            SetRect(start.GetComponent<RectTransform>(),.17f,.075f,.83f,.18f);
            sectionTitle=heading;
        }
        private void BuildBottomNavigation(Transform parent)
        {
            RectTransform bottom=MakePanel("BottomNavigation",parent,new Color32(22,21,20,255));SetRect(bottom,0f,0f,1f,.105f);
            string[] labels={"الألعاب","الغرف","الأصدقاء","الأحداث"};for(int i=0;i<labels.Length;i++){int n=i;CreateHudButton(bottom,labels[i],i*.25f,(i+1)*.25f,()=>{if(n==1)OpenRoomHub();else if(n==2)OpenSocialHub(true);else OpenSection(n);});}
        }
        private void BuildStatus(Transform parent)
        {
            statusText=CreateText(parent,"ASHURIAN STUDIO",14,HalaDesignTokens.SecondaryText,TextAnchor.MiddleCenter,false);
            SetRect(statusText.rectTransform,.04f,.105f,.96f,.14f);
        }
        private void OpenAccountScreen()
        {
            accountScreen=HalaAccountScreen.Open(canvasRoot.transform);
            accountScreen.OnGuestEntered=profile=>{activeGuest=profile;ShowStatus("دخلت كضيف — "+profile.PlayerId+" — جلسة مؤقتة");};
        }
        private void OpenProfileOrAccount(){if(activeGuest!=null)OpenSocialHub(false);else OpenAccountScreen();}
        private void OpenSocialHub(bool friendsTab){HalaSocialHubScreen.Open(canvasRoot.transform,activeGuest,friendsTab);}
        private void OpenRoomHub(){HalaRoomHubScreen.Open(canvasRoot.transform,activeGuest);}
        private void OnGameSelected(HalaGameDefinition game)
        {
            if(game==null)return;
            if(selectedGameTitle!=null)selectedGameTitle.text=game.ArabicName;
            if(selectedGameSubtitle!=null)selectedGameSubtitle.text=game.EnglishName;
            ShowStatus("تم اختيار "+game.ArabicName);
        }
        private void OnGameConfirmed(HalaGameDefinition game)
        {
            if(game==null)return;
            if(game.Id==HalaGameId.Manopoly){if(canvasRoot!=null)canvasRoot.SetActive(false);ManopolyGamePrototype.Open();return;}
            ShowStatus("تم اختيار "+game.ArabicName+". واجهة اللعبة قيد التطوير.");
        }
        private void OpenSection(int index)
        {
            if(index==0){Transform old=canvasRoot.transform.Find("SectionPlaceholder");if(old!=null)Destroy(old.gameObject);gamesView.gameObject.SetActive(true);sectionTitle.text="اختر لعبتك";ShowStatus("قسم الألعاب");return;}
            gamesView.gameObject.SetActive(false);string[] names={"الألعاب","الغرف","الأصدقاء","الأحداث"};
            ShowStatus("قسم "+names[index]+" — لم يكتمل ربط الخدمات.");if(sectionTitle!=null)sectionTitle.text=names[index];ShowSectionPlaceholder(names[index]);
        }
        private void ShowSectionPlaceholder(string title)
        {
            Transform old=canvasRoot.transform.Find("SectionPlaceholder");if(old!=null)Destroy(old.gameObject);
            RectTransform view=MakePanel("SectionPlaceholder",canvasRoot.transform,HalaDesignTokens.DeepCharcoal);SetRect(view,.05f,.18f,.95f,.86f);
            Text heading=CreateText(view,title,40,HalaDesignTokens.MetallicGold,TextAnchor.MiddleCenter,true);SetRect(heading.rectTransform,.05f,.58f,.95f,.82f);
            Text detail=CreateText(view,"هذه الصفحة لم تُنفذ بعد. لن نعرض بيانات وهمية.",25,HalaDesignTokens.WarmWhite,TextAnchor.MiddleCenter,false);SetRect(detail.rectTransform,.08f,.30f,.92f,.60f);
            Button back=CreateActionButton(view,"العودة إلى الألعاب",.18f,.82f,()=>OpenSection(0));SetRect(back.GetComponent<RectTransform>(),.18f,.12f,.82f,.27f);
        }
        private Button CreateActionButton(Transform parent,string label,float xMin,float xMax,UnityEngine.Events.UnityAction action)
        {
            GameObject go=new GameObject("Action_"+label,typeof(RectTransform),typeof(Image),typeof(Button));go.transform.SetParent(parent,false);
            SetRect(go.GetComponent<RectTransform>(),xMin,.08f,xMax,.92f);
            Image img=go.GetComponent<Image>();img.color=new Color32(88,55,32,255);
            Button b=go.GetComponent<Button>();b.targetGraphic=img;b.onClick.AddListener(action);
            Text t=CreateText(go.transform,label,23,HalaDesignTokens.WarmWhite,TextAnchor.MiddleCenter,true);Stretch(t.rectTransform);return b;
        }
        private void ShowStatus(string value){if(statusText!=null)statusText.text=value;}
        public void ShowLobby(){if(canvasRoot!=null)canvasRoot.SetActive(true);}
        private static RectTransform MakePanel(string name,Transform parent,Color color)
        {
            GameObject go=new GameObject(name,typeof(RectTransform),typeof(Image));go.transform.SetParent(parent,false);go.GetComponent<Image>().color=color;return go.GetComponent<RectTransform>();
        }
        private static Text CreateText(Transform parent,string value,int size,Color color,TextAnchor alignment,bool bold)
        {
            GameObject go=new GameObject("Text_"+value,typeof(RectTransform),typeof(Text));go.transform.SetParent(parent,false);
            Text t=go.GetComponent<Text>();t.font=Resources.GetBuiltinResource<Font>("Arial.ttf");t.text=value;t.fontSize=size;t.color=color;t.alignment=alignment;
            t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;t.horizontalOverflow=HorizontalWrapMode.Wrap;t.verticalOverflow=VerticalWrapMode.Truncate;return t;
        }
        private static void Stretch(RectTransform rt){rt.anchorMin=Vector2.zero;rt.anchorMax=Vector2.one;rt.offsetMin=Vector2.zero;rt.offsetMax=Vector2.zero;}
        private static void SetRect(RectTransform rt,float x0,float y0,float x1,float y1){rt.anchorMin=new Vector2(x0,y0);rt.anchorMax=new Vector2(x1,y1);rt.offsetMin=Vector2.zero;rt.offsetMax=Vector2.zero;}
    }
}