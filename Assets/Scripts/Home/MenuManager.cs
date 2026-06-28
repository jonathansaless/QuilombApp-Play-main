using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using Firebase.Auth; 
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    [Header("UI da NavBar")]
    public CanvasGroup menuCanvasGroup;
    public TextMeshProUGUI textoMoedas;
    public TextMeshProUGUI textoVidas;
    public TextMeshProUGUI textoApelido; 
    public Image iconeAvatarJogador;

    [Header("Dados dos Avatares")]
    public AvatarDatabase avatarDatabase;

    [Header("Dados dos Modos de Jogo")]
    public ModoDeJogoData modoQuizData;
    public ModoDeJogoData modoPuzzleData;
    public ModoDeJogoData modoWordGameData;

    void Start()
    {
        if (menuCanvasGroup != null)
        {
            menuCanvasGroup.alpha = 0;
            menuCanvasGroup.interactable = false;
        }

        if (PlayerDataManager.Instance == null || PlayerDataManager.Instance.Dados == null)
        {
            SceneManager.LoadScene("CenaLogin");
            return;
        }

        AtualizarNavBar();

        if (menuCanvasGroup != null)
        {
            menuCanvasGroup.alpha = 1;
            menuCanvasGroup.interactable = true;
        }
    }


    public void AtualizarNavBar()
    {
        var dados = PlayerDataManager.Instance.Dados;
        textoMoedas.text = dados.Moedas.ToString();
        textoVidas.text = dados.Vidas.ToString();
        textoApelido.text = dados.Apelido;

        // --- LÓGICA PARA EXIBIR O AVATAR EQUIPADO ---
        int idEquipado = PlayerDataManager.Instance.Dados.AvatarEquipadoID;
        Sprite spriteEquipado = avatarDatabase.EncontrarSpriteDoAvatarPeloID(idEquipado);
        if (spriteEquipado != null)
        {
            iconeAvatarJogador.sprite = spriteEquipado;
        }
    }

    public void IniciarQuiz()
    {
        if (modoQuizData == null) 
        {
            Debug.LogError("ModoDeJogoData para o Quiz não foi definido no MenuManager!");
            return;
        }
        GameDataHolder.ModoDeJogoParaCarregar = modoQuizData;
        SceneManager.LoadScene("CenaNiveis");
    }

    public void IniciarQuebraCabeca()
    {
        if (modoPuzzleData == null) 
        {
            Debug.LogError("ModoDeJogoData para o Puzzle não foi definido no MenuManager!");
            return;
        }
        GameDataHolder.ModoDeJogoParaCarregar = modoPuzzleData;
        SceneManager.LoadScene("CenaNiveis");
    }

    public void IniciarJogoDePalavras()
    {
        if (modoWordGameData == null)
        {
            Debug.LogError("ModoDeJogoData para o Jogo de Palavras não foi definido no MenuManager!");
            return;
        }
        GameDataHolder.ModoDeJogoParaCarregar = modoWordGameData;
        SceneManager.LoadScene("CenaNiveis");
    }

    public void AbrirLoja()
    {
        SceneManager.LoadScene("CenaLoja");
    }

    public void AbrirRanking()
    {
        RankingState.TabParaAbrir = RankingTab.Quiz;
        SceneManager.LoadScene("CenaRanking");
    }
    
    public void AbrirPerfil()
    {
        SceneManager.LoadScene("CenaPerfil");
    }

    public void AbrirConfiguracoes()
    {
        SceneManager.LoadScene("CenaConfiguracoes");
    }
    
}