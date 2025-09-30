using System;

namespace AC1
{
    /// <summary>
    /// Classe com exemplos práticos das rotações SPLAY
    /// Demonstra quando e como cada tipo de rotação é aplicada
    /// </summary>
    public static class ExemplosSplayRotacoes
    {
        public static void ExecutarExemplos()
        {
            Console.WriteLine("=== EXEMPLOS DE ROTAÇÕES SPLAY ===\n");
            
            ExemploZigZig();
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            
            ExemploZagZag();
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            
            ExemploZigZag();
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            
            ExemploZagZig();
            Console.WriteLine("\n" + new string('=', 50) + "\n");
            
            ComparacaoCompleta();
        }

        /// <summary>
        /// Exemplo de SPLAYRotacaoZigZig
        /// Usado quando o nó alvo está na subárvore esquerda da subárvore esquerda
        /// </summary>
        private static void ExemploZigZig()
        {
            Console.WriteLine("1. EXEMPLO: SPLAYRotacaoZigZig");
            Console.WriteLine("Situação: Nó alvo está em ESQUERDA-ESQUERDA");
            Console.WriteLine("Sequência: Zig + Zig (duas rotações à direita)");
            
            // Criar árvore para demonstrar ZigZig
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("\nCriando árvore inicial:");
            Console.WriteLine("     30");
            Console.WriteLine("    /");
            Console.WriteLine("   20");
            Console.WriteLine("  /");
            Console.WriteLine(" 10");
            
            // Inserir valores em ordem que force ZigZig
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYInserirBusca(20);
            arvore.SPLAYInserirBusca(10);
            
            Console.WriteLine("\nApós inserção de 30, 20, 10:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\nBuscando 10 (irá aplicar ZigZig):");
            Console.WriteLine("- 10 está em ESQUERDA-ESQUERDA em relação à raiz 30");
            Console.WriteLine("- Aplica duas rotações Zig consecutivas");
            Console.WriteLine("- Resultado: 10 vira raiz");
            
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYMostraEstrutura();
        }

        /// <summary>
        /// Exemplo de SPLAYRotacaoZagZag
        /// Usado quando o nó alvo está na subárvore direita da subárvore direita
        /// </summary>
        private static void ExemploZagZag()
        {
            Console.WriteLine("2. EXEMPLO: SPLAYRotacaoZagZag");
            Console.WriteLine("Situação: Nó alvo está em DIREITA-DIREITA");
            Console.WriteLine("Sequência: Zag + Zag (duas rotações à esquerda)");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("\nCriando árvore inicial:");
            Console.WriteLine(" 10");
            Console.WriteLine("   \\");
            Console.WriteLine("    20");
            Console.WriteLine("     \\");
            Console.WriteLine("      30");
            
            // Inserir valores em ordem que force ZagZag
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYInserirBusca(20);
            arvore.SPLAYInserirBusca(30);
            
            Console.WriteLine("\nApós inserção de 10, 20, 30:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\nBuscando 30 (irá aplicar ZagZag):");
            Console.WriteLine("- 30 está em DIREITA-DIREITA em relação à raiz 10");
            Console.WriteLine("- Aplica duas rotações Zag consecutivas");
            Console.WriteLine("- Resultado: 30 vira raiz");
            
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYMostraEstrutura();
        }

        /// <summary>
        /// Exemplo de SPLAYRotacaoZigZag
        /// Usado quando o nó alvo está na subárvore direita da subárvore esquerda
        /// </summary>
        private static void ExemploZigZag()
        {
            Console.WriteLine("3. EXEMPLO: SPLAYRotacaoZigZag");
            Console.WriteLine("Situação: Nó alvo está em ESQUERDA-DIREITA");
            Console.WriteLine("Sequência: Zag no filho esquerdo + Zig na raiz");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("\nCriando árvore inicial:");
            Console.WriteLine("   30");
            Console.WriteLine("   /");
            Console.WriteLine("  10");
            Console.WriteLine("    \\");
            Console.WriteLine("     20");
            
            // Criar estrutura específica para ZigZag
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYInserirBusca(20);
            
            Console.WriteLine("\nApós inserção de 30, 10, 20:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\nBuscando 20 (irá aplicar ZigZag):");
            Console.WriteLine("- 20 está em ESQUERDA-DIREITA em relação à raiz 30");
            Console.WriteLine("- Primeiro: Zag no filho esquerdo (10)");
            Console.WriteLine("- Segundo: Zig na raiz (30)");
            Console.WriteLine("- Resultado: 20 vira raiz");
            
            arvore.SPLAYInserirBusca(20);
            arvore.SPLAYMostraEstrutura();
        }

        /// <summary>
        /// Exemplo de SPLAYRotacaoZagZig
        /// Usado quando o nó alvo está na subárvore esquerda da subárvore direita
        /// </summary>
        private static void ExemploZagZig()
        {
            Console.WriteLine("4. EXEMPLO: SPLAYRotacaoZagZig");
            Console.WriteLine("Situação: Nó alvo está em DIREITA-ESQUERDA");
            Console.WriteLine("Sequência: Zig no filho direito + Zag na raiz");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("\nCriando árvore inicial:");
            Console.WriteLine(" 10");
            Console.WriteLine("   \\");
            Console.WriteLine("    30");
            Console.WriteLine("   /");
            Console.WriteLine("  20");
            
            // Criar estrutura específica para ZagZig
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYInserirBusca(20);
            
            Console.WriteLine("\nApós inserção de 10, 30, 20:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\nBuscando 20 (irá aplicar ZagZig):");
            Console.WriteLine("- 20 está em DIREITA-ESQUERDA em relação à raiz 10");
            Console.WriteLine("- Primeiro: Zig no filho direito (30)");
            Console.WriteLine("- Segundo: Zag na raiz (10)");
            Console.WriteLine("- Resultado: 20 vira raiz");
            
            arvore.SPLAYInserirBusca(20);
            arvore.SPLAYMostraEstrutura();
        }

        /// <summary>
        /// Comparação completa mostrando todos os tipos de rotação
        /// </summary>
        private static void ComparacaoCompleta()
        {
            Console.WriteLine("5. COMPARAÇÃO COMPLETA DAS ROTAÇÕES");
            Console.WriteLine("\nTipo de Rotação | Posição do Alvo | Operações");
            Console.WriteLine("----------------|-----------------|----------");
            Console.WriteLine("ZigZig          | ESQ-ESQ        | Zig + Zig");
            Console.WriteLine("ZagZag          | DIR-DIR        | Zag + Zag");
            Console.WriteLine("ZigZag          | ESQ-DIR        | Zag(filho) + Zig(raiz)");
            Console.WriteLine("ZagZig          | DIR-ESQ        | Zig(filho) + Zag(raiz)");
            
            Console.WriteLine("\nCRITÉRIOS DE SELEÇÃO:");
            Console.WriteLine("1. ZigZig: Use quando o caminho para o nó é 'esquerda-esquerda'");
            Console.WriteLine("2. ZagZag: Use quando o caminho para o nó é 'direita-direita'");
            Console.WriteLine("3. ZigZag: Use quando o caminho é 'esquerda-direita'");
            Console.WriteLine("4. ZagZig: Use quando o caminho é 'direita-esquerda'");
            
            Console.WriteLine("\nEXEMPLO PRÁTICO COMPLETO:");
            DemonstracaoSequencial();
        }

        /// <summary>
        /// Demonstração sequencial de todas as rotações
        /// </summary>
        private static void DemonstracaoSequencial()
        {
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("\nInserindo valores: 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45");
            int[] valores = { 50, 30, 70, 20, 40, 60, 80, 10, 25, 35, 45 };
            
            foreach (int valor in valores)
            {
                arvore.SPLAYInserirBusca(valor);
            }
            
            Console.WriteLine("\nÁrvore final:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\nTestando diferentes tipos de acesso:");
            
            // Teste ZigZig
            Console.WriteLine("\n→ Acessando 10 (esperado: ZigZig se estiver em ESQ-ESQ)");
            arvore.SPLAYInserirBusca(10);
            Console.WriteLine($"Nova raiz: {arvore.ObterRaizSplay()}");
            
            // Teste ZagZag
            Console.WriteLine("\n→ Acessando 80 (esperado: ZagZag se estiver em DIR-DIR)");
            arvore.SPLAYInserirBusca(80);
            Console.WriteLine($"Nova raiz: {arvore.ObterRaizSplay()}");
            
            // Teste ZigZag
            Console.WriteLine("\n→ Acessando 35 (pode usar ZigZag dependendo da estrutura)");
            arvore.SPLAYInserirBusca(35);
            Console.WriteLine($"Nova raiz: {arvore.ObterRaizSplay()}");
            
            // Teste ZagZig
            Console.WriteLine("\n→ Acessando 60 (pode usar ZagZig dependendo da estrutura)");
            arvore.SPLAYInserirBusca(60);
            Console.WriteLine($"Nova raiz: {arvore.ObterRaizSplay()}");
            
            Console.WriteLine("\nEstrutura final:");
            arvore.SPLAYMostraEstrutura();
        }
    }
}