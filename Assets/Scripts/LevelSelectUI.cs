using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelSelectUI : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainPanel;
    public GameObject levelSelectPanel;

    public void OpenLevelSelect()
    {
        if (mainPanel == null || levelSelectPanel == null)
        {
            Debug.LogError("Panels not assigned!");
            return;
        }

        mainPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void CloseLevelSelect()
    {
        if (mainPanel == null || levelSelectPanel == null)
        {
            Debug.LogError("Panels not assigned!");
            return;
        }

        levelSelectPanel.SetActive(false);
        mainPanel.SetActive(true);
    }
}