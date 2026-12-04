using System.Runtime.CompilerServices;

Console.WriteLine("Jogador 1, escolha entre pedra, papel ou tesoura:");
    string jogador1 = Console.ReadLine()?.Trim().ToLower();

Console.WriteLine("Jogador 2, escolha entre pedra, papel ou tesoura:");
    string jogador2 = Console.ReadLine()?.Trim().ToLower();

if ((jogador1 != "pedra" && jogador1 != "papel" && jogador1 != "tesoura") ||
    (jogador2 != "pedra" && jogador2 != "papel" && jogador2 != "tesoura"))
    {
    Console.WriteLine("Escolha indevida");
    }
    else if (jogador1 == jogador2)
                {
                    Console.WriteLine("Empate");
                }

    else if ((jogador1 == "pedra" && jogador2 == "tesoura") ||
             (jogador1 == "papel" && jogador2 == "pedra") ||
             (jogador1 == "tesoura" && jogador2 == "papel"))
              {
              Console.WriteLine("Vitoria do jogador 1");
              }

    else
        {
        Console.WriteLine("Vitória do jogador 2");
        }


