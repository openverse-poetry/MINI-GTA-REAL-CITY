using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MiniGTA {
    /// <summary>Desktop application shell: main menu, continue, pause, settings and clean exit.</summary>
    public class ZavrikGameApp : MonoBehaviour {
        enum AppMode { MainMenu, Playing, Paused }
        static ZavrikGameApp instance;
        AppMode mode = AppMode.MainMenu;
        GUIStyle titleStyle, subtitleStyle, buttonStyle, hintStyle;
        int ignoreEscapeFrame = -1;
        bool showSettings;
        int qualityIndex;
        readonly string[] qualityNames = { "Low", "Medium", "High" };

        public static bool IsPaused { get { return instance && instance.mode == AppMode.Paused; } }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void CreateApplicationShell() {
            if (FindObjectOfType<ZavrikGameApp>()) return;
            new GameObject("ZAVRIK CITY Application").AddComponent<ZavrikGameApp>();
        }

        void Awake() {
            if (instance && instance != this) { Destroy(gameObject); return; }
            instance = this;
            DontDestroyOnLoad(gameObject);
            Application.targetFrameRate = 60;
            QualitySettings.vSyncCount = 1;
            qualityIndex = Mathf.Clamp(QualitySettings.GetQualityLevel(), 0, QualitySettings.names.Length - 1);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void Update() {
            if (!Input.GetKeyDown(KeyCode.Escape) || ignoreEscapeFrame == Time.frameCount) return;
            if (mode == AppMode.Paused) { ResumeGame(); return; }
            if (mode != AppMode.Playing) return;
            CitySystemsPanel systems = FindObjectOfType<CitySystemsPanel>();
            ZavrikPhone phone = FindObjectOfType<ZavrikPhone>();
            if ((systems && systems.IsOpen) || (phone && phone.IsOpen)) return;
            PauseGame();
        }

        public void StartNewGame() {
            PlayerPrefs.DeleteKey("MINI_GTA_REAL_CITY_SAVE_V2");
            PlayerPrefs.Save();
            LaunchSession(false);
        }

        public void ContinueGame() {
            LaunchSession(true);
        }

        void LaunchSession(bool loadExistingSave) {
            Time.timeScale = 1f;
            mode = AppMode.Playing;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            CityBootstrap.Launch();
            if (loadExistingSave && PlayerPrefs.HasKey("MINI_GTA_REAL_CITY_SAVE_V2"))
                StartCoroutine(LoadSaveAfterBootstrap());
        }

        IEnumerator LoadSaveAfterBootstrap() {
            for (int i = 0; i < 10; i++) {
                yield return null;
                SaveGameSystem save = FindObjectOfType<SaveGameSystem>();
                if (save) { save.Load(); yield break; }
            }
        }

        public static void SuppressPauseForFrame() { if (instance) instance.ignoreEscapeFrame = Time.frameCount; }

        void PauseGame() {
            mode = AppMode.Paused;
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        void ResumeGame() {
            Time.timeScale = 1f;
            mode = AppMode.Playing;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void SaveAndReturnToMenu() {
            SaveGameSystem save = FindObjectOfType<SaveGameSystem>();
            if (save) save.Save();
            Time.timeScale = 1f;
            mode = AppMode.MainMenu;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        void ExitApplication() {
            SaveGameSystem save = FindObjectOfType<SaveGameSystem>();
            if (save) save.Save();
            Time.timeScale = 1f;
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        void EnsureStyles() {
            if (titleStyle != null) return;
            titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 42, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            titleStyle.normal.textColor = Color.white;
            subtitleStyle = new GUIStyle(GUI.skin.label) { fontSize = 16, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            subtitleStyle.normal.textColor = new Color(.78f, .84f, .9f);
            buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = 18, fontStyle = FontStyle.Bold, fixedHeight = 48 };
            hintStyle = new GUIStyle(GUI.skin.label) { fontSize = 13, alignment = TextAnchor.MiddleCenter, wordWrap = true };
            hintStyle.normal.textColor = new Color(.7f, .76f, .82f);
        }

        void OnGUI() {
            EnsureStyles();
            if (mode == AppMode.Playing) return;
            float width = Mathf.Min(620f, Screen.width - 30f);
            float height = mode == AppMode.MainMenu ? (showSettings ? 500f : 565f) : 440f;
            float x = (Screen.width - width) * .5f;
            float y = (Screen.height - height) * .5f;
            GUI.color = new Color(.025f, .045f, .075f, .96f);
            GUI.Box(new Rect(x, y, width, height), GUIContent.none);
            GUI.color = Color.white;
            GUI.Label(new Rect(x + 24, y + 28, width - 48, 68), "ZAVRIK CITY", titleStyle);
            GUI.Label(new Rect(x + 35, y + 100, width - 70, 42),
                mode == AppMode.MainMenu ? "REAL CITY  •  OPEN-WORLD LIFE SIMULATOR" : "PAUSED", subtitleStyle);

            if (mode == AppMode.MainMenu) DrawMainMenu(x, y, width);
            else DrawPauseMenu(x, y, width);
        }

        void DrawMainMenu(float x, float y, float width) {
            if (showSettings) {
                GUI.Label(new Rect(x + 55, y + 170, width - 110, 30), "SETTINGS", subtitleStyle);
                GUI.Label(new Rect(x + 70, y + 218, 180, 28), "Display mode", subtitleStyle);
                if (GUI.Button(new Rect(x + 290, y + 214, 240, 38), Screen.fullScreen ? "Fullscreen: ON" : "Fullscreen: OFF"))
                    Screen.fullScreen = !Screen.fullScreen;
                GUI.Label(new Rect(x + 70, y + 274, 180, 28), "Graphics quality", subtitleStyle);
                if (GUI.Button(new Rect(x + 290, y + 270, 240, 38), QualitySettings.names[qualityIndex])) {
                    qualityIndex = (qualityIndex + 1) % QualitySettings.names.Length;
                    QualitySettings.SetQualityLevel(qualityIndex, true);
                }
                if (GUI.Button(new Rect(x + 160, y + 355, width - 320, 48), "BACK")) showSettings = false;
                return;
            }

            float buttonX = x + 150f;
            float buttonW = width - 300f;
            float buttonY = y + 174f;
            if (GUI.Button(new Rect(buttonX, buttonY, buttonW, 52), "NEW GAME", buttonStyle)) StartNewGame();
            if (PlayerPrefs.HasKey("MINI_GTA_REAL_CITY_SAVE_V2")) {
                if (GUI.Button(new Rect(buttonX, buttonY + 64, buttonW, 48), "CONTINUE", buttonStyle)) ContinueGame();
            }
            if (GUI.Button(new Rect(buttonX, buttonY + 122, buttonW, 46), "SETTINGS", buttonStyle)) showSettings = true;
            if (GUI.Button(new Rect(buttonX, buttonY + 178, buttonW, 46), "EXIT", buttonStyle)) ExitApplication();
            GUI.Label(new Rect(x + 40, y + height - 90, width - 80, 56),
                "WASD move  •  E vehicle  •  T talk  •  R feed  •  B properties  •  V dealership\nESC pause  •  F5 save  •  F9 load",
                hintStyle);
            GUI.Label(new Rect(x + 40, y + height - 31, width - 80, 22), "FIRST PLAYABLE BUILD  •  v1.0.0", hintStyle);
        }

        void DrawPauseMenu(float x, float y, float width) {
            float buttonX = x + 145f;
            float buttonW = width - 290f;
            float buttonY = y + 175f;
            if (GUI.Button(new Rect(buttonX, buttonY, buttonW, 50), "RESUME", buttonStyle)) ResumeGame();
            if (GUI.Button(new Rect(buttonX, buttonY + 62, buttonW, 48), "SAVE & MAIN MENU", buttonStyle)) SaveAndReturnToMenu();
            if (GUI.Button(new Rect(buttonX, buttonY + 122, buttonW, 48), "EXIT TO DESKTOP", buttonStyle)) ExitApplication();
            GUI.Label(new Rect(x + 45, y + height - 54, width - 90, 28), "Press ESC to resume", hintStyle);
        }
    }
}