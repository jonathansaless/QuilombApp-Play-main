using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using Firebase.Auth;
using Firebase.Firestore;
using System.Linq;

public class RankingManager : MonoBehaviour
{
    [Header("Referências da UI (Geral)")]
    public Image iconeAvatarJogador;
    public GameObject painelCarregando;
    public GameObject itemRankingPrefab;

    [Header("Banco de Dados")]
    public AvatarDatabase avatarDatabase;

    [Header("Abas e Botões")]
    public Button botaoQuiz;
    public Button botaoPuzzle;
    public Button botaoWordGame;

    [Header("Painéis de Ranking")]
    public GameObject painelRankingQuiz;
    public GameObject painelRankingPuzzle;
    public GameObject painelRankingWordGame;

    [Header("Conteúdo dos ScrollViews")]
    public Transform conteudoScrollQuiz;
    public Transform conteudoScrollPuzzle;
    public Transform conteudoScrollWordGame;

    private int rankingsCarregados = 0;
    private FirebaseFirestore db;

    void Start()
    {
        if (PlayerDataManager.Instance == null || PlayerDataManager.Instance.Dados == null)
        {
            SceneManager.LoadScene("CenaLogin");
            return;
        }

        db = FirebaseFirestore.DefaultInstance;
        rankingsCarregados = 0;
        if (painelCarregando != null) painelCarregando.SetActive(true);

        AtualizarNavBar();

        botaoQuiz.onClick.AddListener(() => AbrirTab(RankingTab.Quiz));
        botaoPuzzle.onClick.AddListener(() => AbrirTab(RankingTab.Puzzle));
        botaoWordGame.onClick.AddListener(() => AbrirTab(RankingTab.WordGame));

        CarregarRanking(RankingTab.Quiz);
        CarregarRanking(RankingTab.Puzzle);
        CarregarRanking(RankingTab.WordGame);

        AbrirTab(RankingState.TabParaAbrir);
        
        RankingState.TabParaAbrir = RankingTab.Quiz;
    }

    void AtualizarNavBar()
    {
        int idEquipado = PlayerDataManager.Instance.Dados.AvatarEquipadoID;
        Sprite spriteEquipado = avatarDatabase.EncontrarSpriteDoAvatarPeloID(idEquipado);
        if (spriteEquipado != null)
        {
            iconeAvatarJogador.sprite = spriteEquipado;
        }
    }

    /// <summary>
    /// Controla qual painel de ranking é exibido e atualiza a aparência dos botões.
    /// </summary>
    public void AbrirTab(RankingTab tab)
    {
        painelRankingQuiz.SetActive(false);
        painelRankingPuzzle.SetActive(false);
        painelRankingWordGame.SetActive(false);

        float inactiveAlpha = 100f / 255f;
        SetButtonAlpha(botaoQuiz, inactiveAlpha);
        SetButtonAlpha(botaoPuzzle, inactiveAlpha);
        SetButtonAlpha(botaoWordGame, inactiveAlpha);

        float activeAlpha = 1.0f; // 255f / 255f
        switch (tab)
        {
            case RankingTab.Quiz:
                painelRankingQuiz.SetActive(true);
                SetButtonAlpha(botaoQuiz, activeAlpha);
                break;
            case RankingTab.Puzzle:
                painelRankingPuzzle.SetActive(true);
                SetButtonAlpha(botaoPuzzle, activeAlpha);
                break;
            case RankingTab.WordGame:
                painelRankingWordGame.SetActive(true);
                SetButtonAlpha(botaoWordGame, activeAlpha);
                break;
        }
    }

    /// <summary>
    /// Carrega o ranking específico para um modo de jogo.
    /// </summary>
    async void CarregarRanking(RankingTab tab)
    {
        string campoOrderBy = "";
        Transform conteudoScroll = null;

        switch (tab)
        {
            case RankingTab.Quiz:
                campoOrderBy = "PontuacaoTotalQuiz";
                conteudoScroll = conteudoScrollQuiz;
                break;
            case RankingTab.Puzzle:
                campoOrderBy = "PontuacaoTotalPuzzle";
                conteudoScroll = conteudoScrollPuzzle;
                break;
            case RankingTab.WordGame:
                campoOrderBy = "PontuacaoTotalWordGame";
                conteudoScroll = conteudoScrollWordGame;
                break;
        }

        foreach (Transform child in conteudoScroll)
        {
            Destroy(child.gameObject);
        }

        Query query = db.Collection("jogadores").OrderByDescending(campoOrderBy).Limit(50);
        var querySnapshot = await query.GetSnapshotAsync();

        int posicao = 1;
        foreach (DocumentSnapshot documentSnapshot in querySnapshot.Documents)
        {
            PlayerData jogador = documentSnapshot.ConvertTo<PlayerData>();

            long pontuacaoDoModo = 0;
            switch (tab)
            {
                case RankingTab.Quiz: pontuacaoDoModo = jogador.PontuacaoTotalQuiz; break;
                case RankingTab.Puzzle: pontuacaoDoModo = jogador.PontuacaoTotalPuzzle; break;
                case RankingTab.WordGame: pontuacaoDoModo = jogador.PontuacaoTotalWordGame; break;
            }

            if (pontuacaoDoModo <= 0) continue; // Pula para o próximo jogador

            GameObject itemObj = Instantiate(itemRankingPrefab, conteudoScroll);

            TextMeshProUGUI textoPosicao = itemObj.transform.Find("TextoPosicao").GetComponent<TextMeshProUGUI>();
            GameObject mask = itemObj.transform.Find("Mask").gameObject;
            Image iconeAvatar = mask.transform.Find("IconeAvatar").GetComponent<Image>();
            TextMeshProUGUI textoNome = itemObj.transform.Find("TextoNome").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI textoPontos = itemObj.transform.Find("TextoPontos").GetComponent<TextMeshProUGUI>();

            textoPosicao.text = posicao.ToString();
            textoNome.text = jogador.Apelido;
            textoPontos.text = pontuacaoDoModo.ToString(); // Exibe a pontuação correta do modo

            Sprite spriteAvatar = avatarDatabase.EncontrarSpriteDoAvatarPeloID(jogador.AvatarEquipadoID);
            if (spriteAvatar != null)
            {
                iconeAvatar.sprite = spriteAvatar;
            }

            posicao++;
        }

        rankingsCarregados++;

        if (rankingsCarregados == 3 && painelCarregando != null)
        {
            painelCarregando.SetActive(false);
        }
    }

    
    void SetButtonAlpha(Button button, float alpha)
    {
        Image image = button.GetComponent<Image>();
        if (image != null)
        {
            Color tempColor = image.color;
            tempColor.a = alpha;
            image.color = tempColor;
        }
    }

    public void AbrirMenu()
    {
        SceneManager.LoadScene("CenaMenu");
    }

    public void AbrirPerfil()
    {
        SceneManager.LoadScene("CenaPerfil");
    }

    public void AbrirLoja()
    {
        SceneManager.LoadScene("CenaLoja");
    }

    public void AbrirConfiguracoes()
    {
        SceneManager.LoadScene("CenaConfiguracoes");
    }
}