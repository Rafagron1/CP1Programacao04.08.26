
//Nome: Rafael Ugrin Magalhães
//Rm: 570919

using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

public class MonstrosElementais : MonoBehaviour
{
    [SerializeField] private int escolhaJogador;
    [SerializeField] private int escolhaCPU;
    private int placarJogador;
    private int placarCPU;
    private bool jogoRodando = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print("Regras do jogo: Fogo = 1, Água = 2, Pedra = 3. Selecione um valor no inspector clique sobre a tela ou aperte algum botão" +
            " para jogar.");
        escolhaCPU = Random.Range(1, 4);
        placarJogador = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (placarJogador >= 3 && jogoRodando)
        {
            print("Você venceu o jogo! Parabéns. Placar final: Sua pontuação: "+ placarJogador+" Pontos do seu Oponente: "+placarCPU);
            jogoRodando = false;
        }
        if (placarCPU >= 3 && jogoRodando)
        {
            print("Você perdeu o jogo. Placar final: Sua pontuação: " + placarJogador + " Pontos do seu Oponente: " + placarCPU);
            jogoRodando = false;
        }
        if (jogoRodando && Input.anyKeyDown)
        {
            if (escolhaJogador <= 0 || escolhaJogador >= 4)
            {
                print("Escolha inválida, escolha um número válido: Fogo = 1, Água = 2, Pedra = 3.");
            }
            if (escolhaJogador == 1)
            {
                if (escolhaCPU == 1)
                {
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU );
                }
                if (escolhaCPU == 2)
                {
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada.Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
            }
            if (escolhaJogador == 2)
            {
                if (escolhaCPU == 1)
                {
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
                if (escolhaCPU == 2)
                {
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
            }
            if (escolhaJogador == 3)
            {
                if (escolhaCPU == 1)
                {
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 2)
                {
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
            }
        }
        if (!jogoRodando && Input.anyKeyDown)
        {
            print("O jogo acabou.");
        }
    }
    
}
