using System;

public static class Menu
{
        public static void ExibirMenuPrincipal()
    {
        string[] valoresLinha = Console.ReadLine()!.Split(' ', StringSplitOptions.RemoveEmptyEntries);      
        int linha = int.Parse(valoresLinha[0]);
        int coluna = int.Parse(valoresLinha[1]);
        int linhaSabre = 0;
        int colunaSabre = 0;
        int[,] matriz = new int [linha, coluna];
        int maiorValor = -100;

        for (int i = 0; i < linha; i++)
        {
            valoresLinha = Console.ReadLine()!.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < coluna; j++)
            {
                matriz[i, j] = int.Parse(valoresLinha[j]);

                if (matriz[i, j] > maiorValor)
                {
                    maiorValor = matriz[i, j];
                }
            }
        }

        int[] dx = { -1, -1, -1, 0, 0, 1, 1, 1 };
        int[] dy = { -1, 0, 1, -1, 1, -1, 0, 1 };
        bool found = false;

        for (int i = 1; i <= linha - 2 && !found; i++)
        {
            for (int j = 1; j <= coluna - 2; j++)
            {
                if (matriz[i, j] != 42) continue;

                bool ok = true;
                for (int k = 0; k < 8; k++)
                {
                    if (matriz[i + dx[k], j + dy[k]] != 7)
                    {
                        ok = false;
                        break;
                    }
                }

                if (ok)
                {
                    linhaSabre = i + 1; 
                    colunaSabre = j + 1;
                    found = true;
                    break;
                }
            }
        }

        Console.WriteLine($"{linhaSabre} {colunaSabre}");
        Console.WriteLine(maiorValor);
    }

}
