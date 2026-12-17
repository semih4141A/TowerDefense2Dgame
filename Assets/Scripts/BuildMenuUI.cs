using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class BuildMenuUI : MonoBehaviour
{
    public static BuildMenuUI Instance;

    [Header("Panel & Buttons")]
    public GameObject menuPanel;
    public Button[] towerButtons;
    public TextMeshProUGUI[] buttonLabels;
    public Vector3 screenOffset = new Vector3(140f, 40f, 0f);

    private BuildSpot currentSpot;
    private PlayerController currentPlayer;

    public bool IsOpen => menuPanel.activeSelf;

    private void Awake()
    {
        Instance = this;
        menuPanel.SetActive(false);
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            CloseMenu();
        }
    }

    public void OpenMenu(BuildSpot spot, PlayerController player)
    {
        currentSpot = spot;
        currentPlayer = player;

        Vector3 screenPos = Camera.main.WorldToScreenPoint(spot.transform.position);
        menuPanel.transform.position = screenPos + screenOffset;

        for (int i = 0; i < towerButtons.Length; i++)
        {
            if (i < spot.towerPrefabs.Length)
            {
                Tower t = spot.towerPrefabs[i];
                towerButtons[i].gameObject.SetActive(true);
                buttonLabels[i].text = $"{t.towerName} ({t.buildCost} Gold)";
                towerButtons[i].interactable = player.coins >= t.buildCost;
            }
            else
            {
                towerButtons[i].gameObject.SetActive(false);
            }
        }

        menuPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void CloseMenu()
    {
        menuPanel.SetActive(false);
        currentSpot = null;
        currentPlayer = null;
        Time.timeScale = 1f;
    }

    public void OnSelectTower(int index)
    {
        currentSpot.BuildTower(index, currentPlayer);
        CloseMenu();
    }
}