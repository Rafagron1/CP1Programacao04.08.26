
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
        escolhaJogador = 0;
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
                print("Você escolheu fogo.");
                if (escolhaCPU == 1)
                {
                    print("Seu Oponente escolheu fogo");
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU );
                }
                if (escolhaCPU == 2)
                {
                    print("Seu Oponente escolheu água");
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada.Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    print("Seu Oponente escolheu pedra");
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                print("====================");
            }
            if (escolhaJogador == 2)
            {
                print("Você escolheu água.");
                if (escolhaCPU == 1)
                {
                    print("Seu Oponente escolheu fogo");
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
                if (escolhaCPU == 2)
                {
                    print("Seu Oponente escolheu água");
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    print("Seu Oponente escolheu pedra");
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                print("====================");
            }
            if (escolhaJogador == 3)
            {
                print("Você escolheu pedra.");
                if (escolhaCPU == 1)
                {
                    print("Seu Oponente escolheu fogo");
                    placarCPU += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você perdeu a rodada. Seu placar atual: " + placarJogador + " Placar do seu Oponente: " + placarCPU);
                }
                if (escolhaCPU == 2)
                {
                    print("Seu Oponente escolheu água");
                    placarJogador += 1;
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Você venceu a rodada! Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
                if (escolhaCPU == 3)
                {
                    print("Seu Oponente escolheu pedra");
                    escolhaJogador = 0;
                    escolhaCPU = Random.Range(1, 4);
                    print("Empatou. Seu placar atual: "+ placarJogador+" Placar do seu Oponente: "+placarCPU);
                }
                print("====================");
            }
        }
        if (!jogoRodando && Input.anyKeyDown)
        {
            print("O jogo acabou.");
        }
    }
    
}
