using AC1;

// Programa principal com menu interativo
while (true)
{
    Console.Clear();
    Console.WriteLine("=== DEMONSTRAÇÕES DE ESTRUTURAS DE DADOS ===");
    Console.WriteLine("Algoritmos e Estruturas de Dados II - AC1");
    Console.WriteLine();
    
    Console.WriteLine("=== MENU DE DEMONSTRAÇÕES ===");
    Console.WriteLine("1. Árvore AVL - Operações e rotações");
    Console.WriteLine("2. Árvore SPLAY - Rotações completas");
    Console.WriteLine("3. Exemplos de rotações Splay");
    Console.WriteLine("4. Demonstração de todas as rotações Splay");
    Console.WriteLine("5. Árvore Binária Ótima - Questão 8 e 9");
    Console.WriteLine("6. Método Greedy - O(n log n)");
    Console.WriteLine("7. Método Balanceado por Peso - O(n)");
    Console.WriteLine("0. Sair");
    Console.WriteLine();
    Console.Write("Escolha uma opção: ");
    
    string? escolha = Console.ReadLine();
    Console.Clear();
    
    switch (escolha)
    {
        case "1":
            Console.WriteLine("=== DEMONSTRAÇÃO DA ÁRVORE AVL ===\n");
            AVL.ExemploAVL();
            break;
        case "2":
            Console.WriteLine("=== DEMONSTRAÇÃO DA ÁRVORE SPLAY ===\n");
            ExemplosSplayRotacoes.ExecutarExemplos();
            break;
        case "3":
            Console.WriteLine("=== EXEMPLOS DE ROTAÇÕES SPLAY ===\n");
            DemonstracaoRotacoesSplay.ExecutarDemo();
            break;
        case "4":
            Console.WriteLine("=== TODAS AS ROTAÇÕES SPLAY ===\n");
            DemonstracaoRotacoesSplay.ExecutarTodasDemonstracoes();
            break;
        case "5":
            Console.WriteLine("=== ÁRVORE BINÁRIA ÓTIMA ===\n");
            ExemplosArvoreOtima.ExecutarExemplos();
            break;
        case "6":
            Console.WriteLine("=== MÉTODO GREEDY - O(n log n) ===\n");
            ArvoreGreedy.ExecutarExemplo();
            break;
        case "7":
            Console.WriteLine("=== MÉTODO BALANCEADO POR PESO - O(n) ===\n");
            ArvoreBalanceadaPorPeso.ExecutarExemplo();
            break;
        case "0":
            Console.WriteLine("Encerrando programa...");
            return;
        default:
            Console.WriteLine("Opção inválida! Pressione qualquer tecla para continuar...");
            Console.ReadKey();
            continue;
    }
    
    Console.WriteLine("\n\nPressione qualquer tecla para voltar ao menu...");
    Console.ReadKey();
}
