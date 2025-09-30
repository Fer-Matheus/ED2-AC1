using System;

namespace AC1
{
    /// <summary>
    /// Demonstrações práticas isoladas de cada tipo de rotação SPLAY
    /// Cada método cria uma situação específica que força o uso de uma rotação particular
    /// </summary>
    public static class DemonstracaoRotacoesSplay
    {
        /// <summary>
        /// Força e demonstra uma rotação ZigZig
        /// </summary>
        public static void DemonstrarZigZig()
        {
            Console.WriteLine("=== DEMONSTRAÇÃO: SPLAYRotacaoZigZig ===");
            Console.WriteLine("Criando situação ESQUERDA-ESQUERDA...\n");
            
            SPLAY arvore = new SPLAY();
            
            // Construir árvore forçando estrutura específica
            Console.WriteLine("1. Inserindo 100 (vira raiz)");
            arvore.SPLAYInserirBusca(100);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n2. Inserindo 50 (vira raiz, 100 vai para direita)");
            arvore.SPLAYInserirBusca(50);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n3. Inserindo 75 (vai para direita de 50)");
            arvore.SPLAYInserirBusca(75);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n4. Inserindo 25 (vira raiz, criando estrutura linear à esquerda)");
            arvore.SPLAYInserirBusca(25);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n5. Inserindo 10 (vai para esquerda de 25)");
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n6. Agora buscando 10 novamente (força ZigZig):");
            Console.WriteLine("   - 10 está em posição ESQUERDA-ESQUERDA em relação à raiz");
            Console.WriteLine("   - Aplicará SPLAYRotacaoZigZig");
            
            arvore.SPLAYInserirBusca(10);
            Console.WriteLine("\nEstrutura após ZigZig:");
            arvore.SPLAYMostraEstrutura();
        }
        
        /// <summary>
        /// Força e demonstra uma rotação ZagZag
        /// </summary>
        public static void DemonstrarZagZag()
        {
            Console.WriteLine("\n=== DEMONSTRAÇÃO: SPLAYRotacaoZagZag ===");
            Console.WriteLine("Criando situação DIREITA-DIREITA...\n");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("1. Inserindo 10 (vira raiz)");
            arvore.SPLAYInserirBusca(10);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n2. Inserindo 50 (vira raiz, 10 vai para esquerda)");
            arvore.SPLAYInserirBusca(50);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n3. Inserindo 25 (vai para esquerda de 50)");
            arvore.SPLAYInserirBusca(25);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n4. Inserindo 75 (vira raiz, criando estrutura linear à direita)");
            arvore.SPLAYInserirBusca(75);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n5. Inserindo 90 (vai para direita de 75)");
            arvore.SPLAYInserirBusca(90);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n6. Buscando 90 novamente (força ZagZag):");
            Console.WriteLine("   - 90 está em posição DIREITA-DIREITA em relação à raiz");
            Console.WriteLine("   - Aplicará SPLAYRotacaoZagZag");
            
            arvore.SPLAYInserirBusca(90);
            Console.WriteLine("\nEstrutura após ZagZag:");
            arvore.SPLAYMostraEstrutura();
        }
        
        /// <summary>
        /// Força e demonstra uma rotação ZigZag
        /// </summary>
        public static void DemonstrarZigZag()
        {
            Console.WriteLine("\n=== DEMONSTRAÇÃO: SPLAYRotacaoZigZag ===");
            Console.WriteLine("Criando situação ESQUERDA-DIREITA...\n");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("1. Construindo árvore específica para ZigZag:");
            Console.WriteLine("   Inserindo: 50, 25, 75, 15, 40");
            
            arvore.SPLAYInserirBusca(50);
            arvore.SPLAYInserirBusca(25);
            arvore.SPLAYInserirBusca(75);
            arvore.SPLAYInserirBusca(15);
            arvore.SPLAYInserirBusca(40); // 40 vira raiz
            
            Console.WriteLine("\nEstrutura atual:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n2. Inserindo 35 (vai entre 25 e 40)");
            arvore.SPLAYInserirBusca(35);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n3. Reconstruindo para forçar ESQUERDA-DIREITA:");
            arvore.SPLAYInicializa();
            
            // Criar estrutura específica
            arvore.SPLAYInserirBusca(60);
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYInserirBusca(80);
            arvore.SPLAYInserirBusca(45); // 45 vira raiz
            arvore.SPLAYInserirBusca(30); // força 30 de volta
            
            Console.WriteLine("\nEstrutura para ZigZag:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n4. Buscando elemento em posição ESQUERDA-DIREITA:");
            Console.WriteLine("   - Aplicará SPLAYRotacaoZigZag");
            
            arvore.SPLAYInserirBusca(45);
            Console.WriteLine("\nEstrutura após ZigZag:");
            arvore.SPLAYMostraEstrutura();
        }
        
        /// <summary>
        /// Força e demonstra uma rotação ZagZig
        /// </summary>
        public static void DemonstrarZagZig()
        {
            Console.WriteLine("\n=== DEMONSTRAÇÃO: SPLAYRotacaoZagZig ===");
            Console.WriteLine("Criando situação DIREITA-ESQUERDA...\n");
            
            SPLAY arvore = new SPLAY();
            
            Console.WriteLine("1. Construindo árvore para ZagZig:");
            Console.WriteLine("   Inserindo: 30, 60, 15, 45");
            
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYInserirBusca(60);
            arvore.SPLAYInserirBusca(15);
            arvore.SPLAYInserirBusca(45); // 45 vira raiz
            
            Console.WriteLine("\nEstrutura inicial:");
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n2. Forçando 30 de volta à raiz:");
            arvore.SPLAYInserirBusca(30);
            arvore.SPLAYMostraEstrutura();
            
            Console.WriteLine("\n3. Buscando elemento em posição DIREITA-ESQUERDA:");
            Console.WriteLine("   - 45 está em DIREITA-ESQUERDA em relação à raiz 30");
            Console.WriteLine("   - Aplicará SPLAYRotacaoZagZig");
            
            arvore.SPLAYInserirBusca(45);
            Console.WriteLine("\nEstrutura após ZagZig:");
            arvore.SPLAYMostraEstrutura();
        }
        
        /// <summary>
        /// Executa um exemplo simplificado das rotações
        /// </summary>
        public static void ExecutarDemo()
        {
            Console.WriteLine("DEMONSTRAÇÃO SIMPLIFICADA DAS ROTAÇÕES SPLAY\n");
            Console.WriteLine("Demonstrando os 4 tipos principais de rotação:\n");
            
            Console.WriteLine("1. ZIG-ZIG (ESQ-ESQ):");
            DemonstrarZigZig();
            
            Console.WriteLine("\n2. ZAG-ZAG (DIR-DIR):");
            DemonstrarZagZag();
            
            Console.WriteLine("\n" + new string('-', 40));
            Console.WriteLine("\nEssas são as duas rotações mais comuns no SPLAY.");
            Console.WriteLine("Para ver todas as 4 rotações, use a opção 4 do menu principal.");
        }

        /// <summary>
        /// Executa todas as demonstrações
        /// </summary>
        public static void ExecutarTodasDemonstracoes()
        {
            Console.WriteLine("DEMONSTRAÇÕES DETALHADAS DAS ROTAÇÕES SPLAY\n");
            Console.WriteLine("Cada exemplo força uma situação específica que requer um tipo de rotação.\n");
            
            DemonstrarZigZig();
            Console.WriteLine("\n" + new string('=', 60));
            
            DemonstrarZagZag();
            Console.WriteLine("\n" + new string('=', 60));
            
            DemonstrarZigZag();
            Console.WriteLine("\n" + new string('=', 60));
            
            DemonstrarZagZig();
            
            Console.WriteLine("\n" + new string('=', 60));
            Console.WriteLine("\nRESUMO FINAL:");
            Console.WriteLine("✓ ZigZig: Duas rotações à direita (ESQ-ESQ)");
            Console.WriteLine("✓ ZagZag: Duas rotações à esquerda (DIR-DIR)");
            Console.WriteLine("✓ ZigZag: Zag no filho + Zig na raiz (ESQ-DIR)");
            Console.WriteLine("✓ ZagZig: Zig no filho + Zag na raiz (DIR-ESQ)");
            Console.WriteLine("\nTodas as rotações movem o nó alvo mais próximo da raiz,");
            Console.WriteLine("implementando a propriedade de localidade temporal do SPLAY.");
        }
    }
}