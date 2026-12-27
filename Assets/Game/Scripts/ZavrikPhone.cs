using UnityEngine;

namespace MiniGTA {
    /// <summary>In-game ZAVRIK OS quick phone overlay. Press P to open/close.</summary>
    public class ZavrikPhone : MonoBehaviour {
        public GameEconomy economy;
        public WantedSystem wanted;
        public SurvivalNeeds needs;
        public bool IsOpen { get; private set; }
        GUIStyle titleStyle, bodyStyle;
        void Update() {
            if (ZavrikGameApp.IsPaused) return;
            if (Input.GetKeyDown(KeyCode.P)) {
                IsOpen = !IsOpen;
                Cursor.lockState = IsOpen ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = IsOpen;
            }
        }
        void OnGUI() {
            if (!IsOpen) return;
            if (titleStyle == null) {
                titleStyle = new GUIStyle(GUI.skin.label); titleStyle.fontSize=22; titleStyle.fontStyle=FontStyle.Bold; titleStyle.normal.textColor=Color.white;
                bodyStyle = new GUIStyle(titleStyle); bodyStyle.fontSize=15; bodyStyle.fontStyle=FontStyle.Normal;
            }
            float w=300,h=470,x=(Screen.width-w)*.5f,y=(Screen.height-h)*.5f;
            GUI.color=new Color(.025f,.04f,.09f,.97f); GUI.Box(new Rect(x,y,w,h),GUIContent.none); GUI.color=Color.white;
            GUI.Label(new Rect(x+22,y+18,w-44,34),"ZAVRIK OS",titleStyle);
            GUI.Label(new Rect(x+22,y+60,w-44,28),"CITY SERVICES",bodyStyle);
            GUI.Label(new Rect(x+22,y+100,w-44,25),"Bank balance: $" +(economy?economy.Cash:0),bodyStyle);
            GUI.Label(new Rect(x+22,y+132,w-44,25),"Wanted stars: " +(wanted?wanted.Stars:0)+"/5",bodyStyle);
            GUI.Label(new Rect(x+22,y+164,w-44,25),"Hunger: " +(needs?Mathf.RoundToInt(needs.Hunger):0),bodyStyle);
            GUI.Label(new Rect(x+22,y+192,w-44,25),"Thirst: " +(needs?Mathf.RoundToInt(needs.Thirst):0),bodyStyle);
            GUI.Label(new Rect(x+22,y+220,w-44,25),"Energy: " +(needs?Mathf.RoundToInt(needs.Energy):0),bodyStyle);
            GUI.Label(new Rect(x+22,y+275,w-44,48),"Apps: Bank • Map • Jobs • Garage\nDelivery • News • Contacts",bodyStyle);
            if (GUI.Button(new Rect(x+22,y+h-58,w-44,38),"CLOSE PHONE (P)")) {
                IsOpen=false; Cursor.lockState=CursorLockMode.Locked; Cursor.visible=false;
            }
        }
    }
}