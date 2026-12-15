using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public Tower[] towerPrefabs;

    [Header("Prompt")]
    public GameObject interactPrompt;

    private bool isPlayerInside = false;
    private PlayerController player;

    private void Start()
    {
        if (interactPrompt != null)
        {
            interactPrompt.SetActive(false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController p = collision.GetComponent<PlayerController>();
        if (p != null)
        {
            isPlayerInside = true;
            player = p;
            if (interactPrompt != null) interactPrompt.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController p = collision.GetComponent<PlayerController>();
        if (p != null)
        {
            isPlayerInside = false;
            player = null;
            if (interactPrompt != null) interactPrompt.SetActive(false);

            if (BuildMenuUI.Instance != null && BuildMenuUI.Instance.IsOpen)
            {
                BuildMenuUI.Instance.CloseMenu();
            }
        }
    }

    private void Update()
    {
        if (!isPlayerInside || player == null) return;
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        if (Input.GetKeyDown(KeyCode.E))
        {
            if (BuildMenuUI.Instance.IsOpen)
            {
                BuildMenuUI.Instance.CloseMenu();
            }
            else
            {
                BuildMenuUI.Instance.OpenMenu(this, player);
            }
        }
    }

    public void BuildTower(int index, PlayerController buyer)
    {
        if (index < 0 || index >= towerPrefabs.Length || towerPrefabs[index] == null) return;

        Tower selectedTower = towerPrefabs[index];

        if (buyer.coins >= selectedTower.buildCost)
        {
            Instantiate(selectedTower.gameObject, transform.position, Quaternion.identity);
            buyer.AddCoin(-selectedTower.buildCost);
            Destroy(gameObject);
        }
    }
}