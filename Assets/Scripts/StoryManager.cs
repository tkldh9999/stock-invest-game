using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

[System.Serializable]
public class StoryBlock
{
    public Sprite backgroundSprite;

    public bool isDialogue = true;

    public string speakerName;

    [TextArea(2, 5)]
    public string dialogue;
}

public class StoryManager : MonoBehaviour
{
    public string nextScene;
    [Header("UI 연결")]
    [SerializeField] private Image backgroundImage;
    [SerializeField] private GameObject speakerTextPanel;
    [SerializeField] private GameObject dialogueTextPanel;
    [SerializeField] private TMP_Text speakerText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("타이핑 설정")]
    [SerializeField] private float wordDelay = 0.12f;

    [Header("스토리 데이터")]
    [SerializeField] private List<StoryBlock> storyBlocks = new List<StoryBlock>();

    private int currentIndex = 0;
    private Coroutine typingCoroutine;
    private bool isTyping = false;
    private string currentFullDialogue = "";

    private void Start()
    {
        if (storyBlocks.Count > 0)
        {
            ShowStory(currentIndex);
        }
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            NextStory();
        }
    }

    public void ShowStory(int index)
    {
        StoryBlock block = storyBlocks[index];

        if (block.backgroundSprite != null)
        {
            backgroundImage.sprite = block.backgroundSprite;
        }

        if (block.isDialogue)
        {
            speakerTextPanel.gameObject.SetActive(true);
            dialogueTextPanel.gameObject.SetActive(true); 
            speakerText.text = block.speakerName;
            currentFullDialogue = block.dialogue;

            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
            }

            typingCoroutine = StartCoroutine(TypeDialogueByWord(currentFullDialogue));
        }
        else
        {
            speakerTextPanel.gameObject.SetActive(false);
            dialogueTextPanel.gameObject.SetActive(false);
        }
    }

    private IEnumerator TypeDialogueByWord(string fullText)
    {
        isTyping = true;
        dialogueText.text = "";

        // 줄바꿈을 보존하면서 단어 단위로 분리
        char[] chars = fullText.ToCharArray();
        WaitForSeconds wait = new WaitForSeconds(wordDelay);

        for (int i = 0; i < chars.Length; i++)
        {

            dialogueText.text += chars[i];
            yield return wait;
        }

        isTyping = false;
        typingCoroutine = null;
    }

    // 배경을 클릭할 때마다 호출할 메서드
    public void NextStory()
    {
        // 출력 중이면 즉시 전체 대사 표시 (바로 넘기지 않음)
        if (isTyping)
        {
            CompleteCurrentDialogue();
            return;
        }

        if (currentIndex < storyBlocks.Count - 1)
        {
            currentIndex++;
            ShowStory(currentIndex);
        }
        else
        {
            OnStoryEnd();
        }
    }

    private void CompleteCurrentDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        dialogueText.text = currentFullDialogue;
        isTyping = false;
    }

    private void OnStoryEnd()
    {
        SceneManager.LoadScene(nextScene);
    }
}
