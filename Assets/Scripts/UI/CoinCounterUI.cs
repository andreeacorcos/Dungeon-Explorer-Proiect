/*
Contorul de coin-uri din HUD: iconita + numarul de monede colectate.
Sta in coltul stanga-sus, sub health bar, si se actualizeaza prin evenimentul
PlayerWallet.CoinsChanged (nu verifica valoarea in fiecare cadru).
La fiecare coin nou textul "sare" putin, ca jucatorul sa observe.
*/
using System.Collections;
using TMPro;
using UnityEngine;

public class CoinCounterUI : MonoBehaviour
{
    [SerializeField] private TMP_Text label;
    [SerializeField] private PlayerWallet wallet; // daca e gol, il luam de pe jucatorul curent

    [Header("Pop animation")]
    [SerializeField] private RectTransform popTarget;
    [SerializeField] private float popScale = 1.3f;
    [SerializeField] private float popDuration = 0.15f;

    private Coroutine popRoutine;

    public string DisplayedText => label != null ? label.text : string.Empty;

    private void Start()
    {
        if (wallet == null && PlayerHealth.Current != null)
            wallet = PlayerHealth.Current.GetComponent<PlayerWallet>();

        if (wallet == null)
        {
            Debug.LogWarning("CoinCounterUI: nu gasesc PlayerWallet pe jucator.", this);
            return;
        }

        wallet.CoinsChanged += OnCoinsChanged;
        Show(wallet.Coins);
    }

    private void OnDestroy()
    {
        if (wallet != null)
            wallet.CoinsChanged -= OnCoinsChanged;
    }

    private void OnCoinsChanged(int coins)
    {
        Show(coins);

        if (popTarget != null && isActiveAndEnabled)
        {
            if (popRoutine != null) StopCoroutine(popRoutine);
            popRoutine = StartCoroutine(Pop());
        }
    }

    private void Show(int coins)
    {
        if (label != null)
            label.text = "x " + coins;
    }

    private IEnumerator Pop()
    {
        // Timp real: animatia merge si in timpul hitstop-ului (Time.timeScale = 0).
        float elapsed = 0f;
        while (elapsed < popDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popDuration);
            float scale = Mathf.Lerp(popScale, 1f, t);
            popTarget.localScale = Vector3.one * scale;
            yield return null;
        }
        popTarget.localScale = Vector3.one;
        popRoutine = null;
    }
}
