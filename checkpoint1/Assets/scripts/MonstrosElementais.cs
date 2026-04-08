using UnityEngine;
using UnityEngine.InputSystem;

public class MonstrosElementais : MonoBehaviour
{
    bool jogando;
    int ElementoMonstro;
    [SerializeField] bool Fogo;
    [SerializeField] bool Água;
    [SerializeField] bool Pedra;
    int pontosjogador;
    int pontosmonstro;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pontosjogador = 0;
        pontosmonstro = 0;
        Fogo = false;
        Pedra = false;
        Água = false;
        jogando = true;
        print("Escolha 1 elemento para derrotar o Monstro, mas ele usara um elemento para te derrotar");
        print("Fogo vence Pedra, Pedra vence Água e Água vence Fogo");
        print("O primeiro que conseguir 3 pontos é o vencedor");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.anyKeyDown && jogando == true)
        {
            // 1 = Fogo, 2 = Água, 3 = Pedra
            ElementoMonstro = Random.Range(1, 4);
            if (Fogo == true && Água == true || Fogo == true && Pedra == true || Água == true && Pedra == true)
            {
                print("Escolha apenas 1 Elemento");
            }
            else
            {
                // 1 = Fogo, 2 = Água, 3 = Pedra
                if (Fogo == true && ElementoMonstro == 1)
                {
                    print("O Jogador usou Fogo, mas o inimigo era de Fogo. Empate");
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                }
                else if (Fogo == true && ElementoMonstro == 2)
                {
                    print("O Jogador usou Fogo, mas o inimigo era de Água. Monstro ganhou 1 ponto");
                    pontosmonstro = pontosmonstro + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Fogo == true && ElementoMonstro == 3)
                {
                    print("O Jogador usou Fogo, mas o inimigo era de Pedra. Jogador ganhou 1 ponto");
                    pontosjogador = pontosjogador + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Água == true && ElementoMonstro == 1)
                {
                    print("O Jogador usou Água, mas o inimigo era de Fogo. Jogador ganhou 1 ponto");
                    pontosjogador = pontosjogador + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Água == true && ElementoMonstro == 2)
                {
                    print("O Jogador usou Água, mas o inimigo era de Água. Empate");
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                }
                else if (Água == true && ElementoMonstro == 3)
                {
                    print("O Jogador usou Água, mas o inimigo era de Pedra. Monstro ganhou 1 ponto");
                    pontosmonstro = pontosmonstro + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Pedra == true && ElementoMonstro == 1)
                {
                    print("O Jogador usou Pedra, mas o inimigo era de Fogo. Monstro ganhou 1 ponto");
                    pontosmonstro = pontosmonstro + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Pedra == true && ElementoMonstro == 2)
                {
                    print("O Jogador usou Pedra, mas o inimigo era de Água. Jogador ganhou 1 ponto");
                    pontosjogador = pontosjogador + 1;
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                    if (pontosjogador >= 3)
                    {
                        print("Você venceu");
                        jogando = false;
                    }
                    else if (pontosmonstro >= 3)
                    {
                        print("Você perdeu");
                        jogando = false;
                    }
                }
                else if (Pedra == true && ElementoMonstro == 3)
                {
                    print("O Jogador usou Pedra, mas o inimigo era de Pedra. Empate");
                    print("O Jogador possue: " + pontosjogador + " pontos");
                    print("O Monstro possue: " + pontosmonstro + " pontos");
                }
            }
        }
    }
}
