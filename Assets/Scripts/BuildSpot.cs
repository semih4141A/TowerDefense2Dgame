using UnityEngine;
using UnityEngine.InputSystem;

public class BuildSpot : MonoBehaviour
{
    [Header("Tower Prefabs")]
    public Tower[] towerPrefabs;

    [Header("Prompt")]
    public GameObject interactPrompt;
    public Vector3 promptOffset = new Vector3(0f, 0.8f, 0f);

    private bool isPlayerInside = false;
    private PlayerController player;

    private void Start()
    {
        interactPrompt.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = true;
            player = collision.GetComponent<PlayerController>();

            interactPrompt.SetActive(true);
            interactPrompt.transform.position = transform.position + promptOffset;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInside = false;
            player = null;

            interactPrompt.SetActive(false);

            if (BuildMenuUI.Instance.IsOpen)
            {
                BuildMenuUI.Instance.CloseMenu();
            }
        }
    }

    private void Update()
    {
        if (!isPlayerInside || GameManager.Instance.IsGameOver) return;

        if (Keyboard.current.eKey.wasPressedThisFrame)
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
        Tower selectedTower = towerPrefabs[index];

        if (buyer.coins >= selectedTower.buildCost)
        {
            Instantiate(selectedTower.gameObject, transform.position, Quaternion.identity);
            buyer.AddCoin(-selectedTower.buildCost);
            interactPrompt.SetActive(false);
            Destroy(gameObject);
        }
    }
}