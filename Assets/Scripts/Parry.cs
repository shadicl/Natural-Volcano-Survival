using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Parry : MonoBehaviour
{

    [SerializeField] private Player player;
    [SerializeField] private float parryDuration = 3f;
    [SerializeField] private float parryCooldown = 5f;

    [SerializeField] private float flashDuration = 0.5f;

    [SerializeField] private AudioSource parryInitiate;
    [SerializeField] private AudioSource parrySuccess;

    [SerializeField] private GameObject cooldownUI;
    [SerializeField] private Image cooldownBar;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;

    private Coroutine parryCoroutine;
    private Animator animator;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
        animator = GetComponent<Animator>();
    }

    public void TryParry()
    {

        if (!player.canParry)
        {
            return;
        }

        animator.SetBool("IsParrying", true);

        parryInitiate.Play();
        parryCoroutine = StartCoroutine(ParryCoroutine());
    }

    public void Flash(Color color)
    {
        StartCoroutine(FlashCoroutine(color));
    }

    private IEnumerator CooldownCoroutine()
    {
        float elaspedTime = 0f;

        cooldownBar.fillAmount = 0f;

        while (elaspedTime < parryCooldown)
        {
            elaspedTime += Time.deltaTime;

            cooldownBar.fillAmount = Mathf.Clamp01(elaspedTime / parryCooldown);

            yield return null;
        }

        cooldownBar.fillAmount = 1f;
        player.canParry = true;
        cooldownUI.SetActive(false);
        parryCoroutine = null;
    }

    private IEnumerator FlashCoroutine(Color c)
    {
        spriteRenderer.color = c;

        float elaspedTime = 0f;

        while (elaspedTime < flashDuration)
        {
            elaspedTime += Time.deltaTime;

            float t = Mathf.Clamp01(elaspedTime / flashDuration);

            spriteRenderer.color = Color.Lerp(Color.white, originalColor, t);

            yield return null;
        }

        spriteRenderer.color = originalColor;
    }

    private IEnumerator ParryCoroutine()
    {
        player.canParry = false;
        player.isParrying = true;

        yield return new WaitForSeconds(parryDuration);

        animator.SetBool("IsParrying", false);

        player.isParrying = false;
        cooldownUI.SetActive(true);

        yield return CooldownCoroutine();
    }

    public void SuccessfulParry()
    {

        if (!player.isParrying)
        {
            return;
        }

        if (parryCoroutine != null)
        {
            StopCoroutine(parryCoroutine);
            parryCoroutine = null;
        }

        animator.SetBool("IsParrying", false);
        // animator.SetTrigger("ParrySuccess");
        animator.Play("PlayerParrySuccess", 0, 0f);

        parrySuccess.Play();

        player.isParrying = false;
        player.canParry = true;

        print("Successful parry!");
    }
}
