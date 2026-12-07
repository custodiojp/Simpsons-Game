
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GateController : MonoBehaviour
{
    [Header("Portão")]
    [SerializeField] private Transform portao;
    [SerializeField] private float alturaAbertura = 3f;
    [SerializeField] private float velocidade = 2f;

    private Vector3 posicaoInicial;
    private bool playerPerto;
    private bool aberto;
    private bool movendo;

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

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !aberto)
        {
            playerPerto = true;

            prompt = other.transform.root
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
