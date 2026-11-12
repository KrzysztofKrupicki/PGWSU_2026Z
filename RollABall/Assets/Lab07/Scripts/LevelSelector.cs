using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Buduje widok wyboru poziomu: po jednym przycisku dla każdej sceny z Build Settings
// (File > Build Profiles / Build Settings). Tylko te sceny da się załadować w buildzie.
public class LevelSelector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private UIManager uiManager;
    [SerializeField] private GameObject mainMenuPanel;
    [Tooltip("Przycisk używany jako wzór wyglądu (np. StartButton). Jego onClick jest czyszczony w kopii.")]
    [SerializeField] private Button buttonTemplate;

    [Header("Settings")]
    [SerializeField] private string title = "Select level";
    [SerializeField] private bool hideActiveScene = true;
    [SerializeField] private float spacing = 10f;

    private bool built = false;

    private void Awake()
    {
        Build();
    }

    private void Build()
    {
        if (built) return;
        built = true;

        if (GetComponent<Image>() == null)
        {
            Image background = gameObject.AddComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.6f);
        }

        VerticalLayoutGroup layout = GetComponent<VerticalLayoutGroup>();
        if (layout == null)
            layout = gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(40, 40, 20, 20);
        layout.spacing = spacing;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        CreateTitle();

        int activeIndex = SceneManager.GetActiveScene().buildIndex;
        for (int i = 0; i < SceneManager.sceneCountInBuildSettings; i++)
        {
            if (hideActiveScene && i == activeIndex) continue;

            int sceneIndex = i; // kopia dla domknięcia lambdy
            string sceneName = Path.GetFileNameWithoutExtension(SceneUtility.GetScenePathByBuildIndex(i));
            CreateButton(sceneName, () => uiManager.LoadSceneByIndex(sceneIndex));
        }

        CreateButton("Back to menu", () => uiManager.ShowPanel(mainMenuPanel));
    }

    private void CreateTitle()
    {
        GameObject titleObject = new GameObject("Title", typeof(RectTransform));
        titleObject.transform.SetParent(transform, false);

        TextMeshProUGUI text = titleObject.AddComponent<TextMeshProUGUI>();
        text.text = title;
        text.fontSize = 36;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;

        titleObject.AddComponent<LayoutElement>().preferredHeight = 60f;
    }

    private void CreateButton(string label, UnityEngine.Events.UnityAction onClick)
    {
        Button button;
        float height = 50f;

        if (buttonTemplate != null)
        {
            button = Instantiate(buttonTemplate, transform);
            button.gameObject.SetActive(true);
            // Nowy event zamiast RemoveAllListeners - ten nie usuwa wywołań ustawionych w Inspectorze
            button.onClick = new Button.ButtonClickedEvent();
            height = ((RectTransform)buttonTemplate.transform).sizeDelta.y;
        }
        else
        {
            GameObject buttonObject = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources());
            buttonObject.transform.SetParent(transform, false);
            button = buttonObject.GetComponent<Button>();
        }

        button.name = "LevelButton_" + label;
        button.onClick.AddListener(onClick);

        TMP_Text text = button.GetComponentInChildren<TMP_Text>();
        if (text != null)
            text.text = label;

        LayoutElement layoutElement = button.GetComponent<LayoutElement>();
        if (layoutElement == null)
            layoutElement = button.gameObject.AddComponent<LayoutElement>();
        layoutElement.preferredHeight = height;
    }
}
