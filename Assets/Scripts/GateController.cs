
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GateController : MonoBehaviour
{
    [Header("Portão")]
    [SerializeField] private Transform portao;
    [SerializeField] private float alturaAbertura = 3f;
    [SerializeField] private float velocidade = 2f;

    [Header("Aparição do Inimigo (Opcional)")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform enemySpawnPoint;
    [SerializeField] private float enemySpawnDelay = 1f;

    [Header("Entrada do Inimigo (Opcional)")]
    [SerializeField] private bool ativarEntrada = true;
    [SerializeField] private Transform enemyEntryTarget;

    private Vector3 posicaoInicial;
    private bool playerPerto;
    private bool aberto;
    private bool movendo;

    private Transform playerTransform;
    private InteractionPrompt prompt;

    private void Start()
    {
        posicaoInicial = portao.position;
    }

    private void Update()
    {
        if (playerPerto && !aberto && !movendo)
        {
            if (Keyboard.current != null &&
                Keyboard.current.eKey.wasPressedThisFrame)
            {
                if (prompt != null)
    prompt.Hide();

// Faz o inimigo aparecer imediatamente.
if (enemyPrefab != null)
    StartCoroutine(SpawnEnemyAfterDelay());

// Começa a abrir o portão.
StartCoroutine(AbrirPortao());
            }
        }
    }

    private IEnumerator AbrirPortao()
    {
        movendo = true;

        Vector3 destino = posicaoInicial +
            Vector3.up * alturaAbertura;

        while (Vector3.Distance(portao.position, destino) > 0.01f)
        {
            portao.position = Vector3.MoveTowards(
                portao.position,
                destino,
                velocidade * Time.deltaTime
            );

            yield return null;
        }

        portao.position = destino;

        aberto = true;
movendo = false;
    }

    private IEnumerator SpawnEnemyAfterDelay()
    {
        yield return new WaitForSeconds(enemySpawnDelay);

        if (enemySpawnPoint == null)
        {
            Debug.LogError("Enemy Spawn Point não foi atribuído!");
            yield break;
        }

        // Cria o inimigo na posição de saída.
        GameObject enemy = Instantiate(
            enemyPrefab,
            enemySpawnPoint.position,
            enemySpawnPoint.rotation
        );

        EnemyAI enemyAI = enemy.GetComponent<EnemyAI>();

        if (enemyAI != null)
        {
            // Define o jogador como alvo.
            if (playerTransform != null)
                enemyAI.SetTarget(playerTransform);

            // Ativa a entrada somente se estiver habilitada.
            if (ativarEntrada && enemyEntryTarget != null)
            {
                enemyAI.SetEntryTarget(enemyEntryTarget);
            }
        }
        else
        {
            Debug.LogError("O Prefab não possui EnemyAI!");
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !aberto)
        {
            playerPerto = true;
            playerTransform = other.transform.root;

            prompt = playerTransform
                .GetComponentInChildren<InteractionPrompt>(true);

            if (prompt != null)
                prompt.Show();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerPerto = false;

            if (prompt != null)
                prompt.Hide();

            prompt = null;
        }
    }
}
