using UnityEngine;

public class BuildSpot : MonoBehaviour
{
    [Header("Tower Prefabs (1: Archer, 2: Ballista, 3: Cannoneer, 4: IceWizard)")]
    public Tower[] towerPrefabs;

    private bool isPlayerInside = false;
    private PlayerController player;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController p = collision.GetComponent<PlayerController>();
        if (p != null)
        {
            isPlayerInside = true;
            player = p;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController p = collision.GetComponent<PlayerController>();
        if (p != null)
        {
            isPlayerInside = false;
            player = null;
        }
    }

    private void Update()
    {
        if (!isPlayerInside || player == null) return;

        if (Input.GetKeyDown(KeyCode.Alpha1)) TryBuildTower(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2)) TryBuildTower(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3)) TryBuildTower(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4)) TryBuildTower(3);
    }

    private void TryBuildTower(int index)
    {
        if (index < 0 || index >= towerPrefabs.Length || towerPrefabs[index] == null) return;

        Tower selectedTower = towerPrefabs[index];

        if (player.coins >= selectedTower.buildCost)
        {
            Instantiate(selectedTower.gameObject, transform.position, Quaternion.identity);
            player.AddCoin(-selectedTower.buildCost);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log(selectedTower.towerName + " için yeterli altın yok! Gereken: " + selectedTower.buildCost);
        }
    }
}