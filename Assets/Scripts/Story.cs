using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Story : MonoBehaviour
{
    public GameObject PagesParent;
    List<GameObject> Pages;
    private int page = 0;
    public Button nextbutton;
    public string nextSceneName = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Pages = GetDirectChildrenTransforms(PagesParent.transform);
        foreach (var pageObject in Pages) {
            pageObject.SetActive(false);
        }

        Pages[0].SetActive(true);

        nextbutton.onClick.AddListener(() => { Next(); });
    }

    public List<GameObject> GetDirectChildrenTransforms(Transform trans)
    {
        List<GameObject> children = new List<GameObject>(trans.childCount);
        for (int i = 0; i < trans.childCount; i++)
        {
            children.Add(trans.GetChild(i).gameObject);
        }
        return children;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Next() {
        page += 1;
        foreach (var pageObject in Pages)
        {
            pageObject.SetActive(false);
        }

        if (page >= Pages.Count) {
            if (nextSceneName != null)
            {
                SceneManager.LoadScene(nextSceneName);
                return;
            }
        }

        Pages[page].SetActive(true);
    }
}
