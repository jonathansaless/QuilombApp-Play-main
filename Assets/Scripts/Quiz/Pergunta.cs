using UnityEngine;

[CreateAssetMenu(fileName = "Nova Pergunta", menuName = "Quiz/Pergunta")]
public class Pergunta : ScriptableObject
{
    [TextArea(3, 10)]
    public string textoDaPergunta;
    public string[] respostas;
    public int indiceRespostaCorreta;
    [TextArea(2,5)]
    public string dica;

    public Sprite imagemDaPergunta;
}