using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
    [Tooltip("O som de clique específico para este botão. Se deixar vazio, usará o som padrão.")]
    public AudioClip somPersonalizado;

    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
    }

    void OnEnable()
    {
        button.onClick.AddListener(PlaySound);
    }

    void OnDisable()
    {
        button.onClick.RemoveListener(PlaySound);
    }

    private void PlaySound()
    {
        if (AudioManager.Instance != null)
        {
            if (somPersonalizado != null)
            {
                AudioManager.Instance.PlaySFX(somPersonalizado);
            }
            else
            {
                AudioManager.Instance.PlaySFX(AudioManager.Instance.defaultClickSound);
            }
        }
    }
}