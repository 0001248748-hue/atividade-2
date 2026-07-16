// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
PLAYERCONTROLLER.CS


        // 1. Boas-vindas ao EcoQuest
        string nomeJogador = "Vitor";
        Debug.Log("Bem-vindo ao EcoQuest, " + nomeJogador + "!");




        // 2. Cálculo de Pontuação
        int inimigosDerrotados = 5;
        int pontosPorInimigo = 10;
        int pontuacaoTotal = inimigosDerrotados * pontosPorInimigo;
        Debug.Log("Pontuação Total: " + pontuacaoTotal);



        // 3. Status do Herói
        Debug.Log("Energia: " + energia);
        Debug.Log("Vidas: " + vidas);
        Debug.Log("Tem Máscara de Gás: " + temMascaraDeGas);




        // 4. Dano Inicial
        int vida = 100;
        vida -= 15;
        Debug.Log("Vida restante: " + vida);


        // 5. Divisão de Recursos
        int sementes = 50;
        int canteiros = 3;
        int sementesPorCanteiro = sementes / canteiros;
        int sobra = sementes % canteiros;

        Debug.Log("Sementes por canteiro: " + sementesPorCanteiro);
        Debug.Log("Sementes restantes: " + sobra);


        // 6. Sistema de Game Over
        if (vidaGameOver <= 0)
        {
            Debug.Log("Game Over");
        }
        else
        {
            Debug.Log("Continue a jornada!");
        }



        // 7. Verificador de Acesso
        if (temChaveDoLaboratorio)
        {
            Debug.Log("Porta destrancada");
        }
        else
        {
            Debug.Log("Encontre a chave para prosseguir");
        }

        // 8. Limite de Velocidade
        float velocidade = 8.5f;

        if (velocidade > 10)
        {
            Debug.Log("Correndo muito rápido!");
        }
        else if (velocidade > 5)
        {
            Debug.Log("Velocidade ideal");
        }
        else
        {
            Debug.Log("Andando devagar");
        }

        // 9. Passou de Nível?
        if (xpAtual >= xpNecessario)
        {
            xpAtual -= xpNecessario;
            nivel++;
            Debug.Log("Level Up!");
            Debug.Log("Novo nível: " + nivel);
        }



        // 10. Escudo de Energia
        int danoFinal = danoRecebido;

        if (escudoAtivado)
        {
            danoFinal /= 2;
        }

        vidaGlobal -= danoFinal;
        Debug.Log("Vida final: " + vidaGlobal);
    }



          // 11. Coletor de Lixo Espacial
        if (Input.GetKeyDown(KeyCode.E))
        {
            lixosColetados++;
            Debug.Log("Lixos coletados: " + lixosColetados);
        }

// 12. Gasto de Energia Constante
if (correndo)
{
    energiaCorrida -= 0.1f;
    Debug.Log("Energia atual: " + energiaCorrida);
}


// 13. Mecânica de Pulo Seguro
if (Input.GetKeyDown(KeyCode.Space) && noChao)
{
    Debug.Log("Pulo realizado!");
    noChao = false;
}


// 14. Radar de Inimigos
if (Input.GetKeyDown(KeyCode.R))
{
    if (distanciaInimigo < 5)
    {
        Debug.Log("Perigo iminente!");
    }
    else
    {
        Debug.Log("Área segura");
    }
}




// 15. Sistema de Pausa Simples
if (Input.GetKeyDown(KeyCode.P) ||
    Input.GetKeyDown(KeyCode.Escape))
{
    jogoPausado = !jogoPausado;

    if (jogoPausado)
    {
        Debug.Log("Jogo Pausado");
    }
    else
    {
        Debug.Log("Jogo Retomado");
    }
}
    }
}
