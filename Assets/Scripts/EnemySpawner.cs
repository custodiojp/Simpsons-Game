
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Spawn Points")]
    [SerializeField] private Transform spawnPointLeft;
    [SerializeField] private Transform spawnPointRight;

    private bool hasSpawned;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasSpawned)
            return;

        if (other.CompareTag("Player"))
        {
            player = other.transform;

            SpawnPair();

            hasSpawned = true;
        }
    }

    private void SpawnPair()
    {
        CreateEnemy(spawnPointLeft);
        CreateEnemy(spawnPointRight);
    }

    private void CreateEnemy(Transform spawnPoint)
{
    // Calcula a distância entre o Spawner e o ponto de entrada
    float distance = Mathf.Abs(
        spawnPoint.position.x - transform.position.x
    );

    // Define se o inimigo entra pela esquerda ou direita
    float direction = spawnPoint == spawnPointLeft ? -1f : 1f;

    // Usa a posição atual do Player como referência
    Vector3 spawnPosition = new Vector3(
        player.position.x + (distance * direction),
        spawnPoint.position.y,
        spawnPoint.position.z
    );

    GameObject newEnemy = Instantiate(
        enemyPrefab,
        spawnPosition,
        spawnPoint.rotation
    );

    EnemyAI enemyAI = newEnemy.GetComponent<EnemyAI>();

    if (enemyAI != null)
    {
        enemyAI.SetTarget(player);
    }
    else
    {
        Debug.LogError("O Prefab não possui EnemyAI!");
    }
}
}