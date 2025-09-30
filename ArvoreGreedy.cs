using System;

namespace AC1
{
    /// <summary>
    /// Implementação da Árvore Binária de Busca usando heurística Greedy
    /// Complexidade: O(n log n)
    /// Estratégia: Sempre escolher a chave com maior frequência como raiz
    /// </summary>
    public static class ArvoreGreedy
    {
        /// <summary>
        /// Demonstra o funcionamento da árvore Greedy
        /// </summary>
        public static void ExecutarExemplo()
        {
            Console.WriteLine("=== ÁRVORE GREEDY - O(n log n) ===");
            Console.WriteLine("Heurística: escolher sempre a chave com maior frequência como raiz");
            
            // Dados de teste
            int[] chaves = [10, 28, 36, 81, 91, 98];
            double[] freqInternas = [5, 4, 7, 3, 8, 9];
            double[] freqExternas = [1, 17, 6, 9, 8, 5, 11];
            
            Console.WriteLine($"\nDados de entrada:");
            Console.WriteLine($"Chaves: [{string.Join(", ", chaves)}]");
            Console.WriteLine($"Freq. Internas: [{string.Join(", ", freqInternas)}]");
            
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var arvore = ConstruirArvore(chaves, freqInternas);
            stopwatch.Stop();
            
            Console.WriteLine("\n🌳 Resultado (Greedy):");
            MostrarArvore(arvore);
            
            double custo = CalcularCusto(arvore);
            Console.WriteLine($"💰 Custo total: {custo:F2}");
            Console.WriteLine($"⏱️ Tempo de construção: {stopwatch.ElapsedMilliseconds}ms");
            
            // Comparar com solução ótima para referência
            CompararComOtimo(chaves, freqInternas, freqExternas, custo);
            
            Console.WriteLine("\n📝 Observações:");
            Console.WriteLine("• Complexidade O(n log n) - muito mais rápido que O(n³)");
            Console.WriteLine("• Não garante solução ótima, mas oferece boa aproximação");
            Console.WriteLine("• Adequado para conjuntos grandes onde O(n³) é impraticável");
            Console.WriteLine("• A qualidade da aproximação depende da distribuição das frequências");
            
            // Teste de busca
            Console.WriteLine("\n🔍 Teste de busca na árvore:");
            TestarBusca(arvore, chaves);
            
            // Análise da estrutura
            Console.WriteLine("\n📊 Análise da estrutura:");
            AnalisarEstrutura(arvore);
        }
        
        /// <summary>
        /// Constrói a árvore usando estratégia Greedy
        /// </summary>
        /// <param name="chaves">Array de chaves ordenadas</param>
        /// <param name="freqs">Array de frequências correspondentes</param>
        /// <returns>Raiz da árvore construída</returns>
        public static NoGreedy? ConstruirArvore(int[] chaves, double[] freqs)
        {
            if (chaves.Length != freqs.Length)
                throw new ArgumentException("Arrays de chaves e frequências devem ter o mesmo tamanho");
                
            return ConstruirRecursivo(chaves, freqs, 0, chaves.Length - 1);
        }
        
        /// <summary>
        /// Construção recursiva da árvore Greedy
        /// </summary>
        private static NoGreedy? ConstruirRecursivo(int[] chaves, double[] freqs, int inicio, int fim)
        {
            if (inicio > fim) return null;
            
            // Encontrar índice da chave com maior frequência no intervalo [inicio, fim]
            int maxIdx = inicio;
            for (int i = inicio + 1; i <= fim; i++)
            {
                if (freqs[i] > freqs[maxIdx])
                    maxIdx = i;
            }
            
            // Criar nó com a chave de maior frequência
            var no = new NoGreedy(chaves[maxIdx], freqs[maxIdx]);
            
            // Construir recursivamente as subárvores
            no.Esquerdo = ConstruirRecursivo(chaves, freqs, inicio, maxIdx - 1);
            no.Direito = ConstruirRecursivo(chaves, freqs, maxIdx + 1, fim);
            
            return no;
        }
        
        /// <summary>
        /// Calcula o custo total da árvore
        /// </summary>
        public static double CalcularCusto(NoGreedy? raiz)
        {
            return CalcularCustoRecursivo(raiz, 1);
        }
        
        /// <summary>
        /// Cálculo recursivo do custo
        /// </summary>
        private static double CalcularCustoRecursivo(NoGreedy? no, int profundidade)
        {
            if (no == null) return 0;
            
            return no.Frequencia * profundidade + 
                   CalcularCustoRecursivo(no.Esquerdo, profundidade + 1) +
                   CalcularCustoRecursivo(no.Direito, profundidade + 1);
        }
        
        /// <summary>
        /// Mostra a estrutura da árvore visualmente
        /// </summary>
        public static void MostrarArvore(NoGreedy? no, string prefixo = "", bool ehUltimo = true)
        {
            if (no != null)
            {
                Console.WriteLine(prefixo + (ehUltimo ? "└── " : "├── ") + $"{no.Chave} (freq: {no.Frequencia:F1})");
                
                if (no.Esquerdo != null || no.Direito != null)
                {
                    if (no.Esquerdo != null)
                        MostrarArvore(no.Esquerdo, prefixo + (ehUltimo ? "    " : "│   "), no.Direito == null);
                    if (no.Direito != null)
                        MostrarArvore(no.Direito, prefixo + (ehUltimo ? "    " : "│   "), true);
                }
            }
        }
        
        /// <summary>
        /// Busca uma chave na árvore
        /// </summary>
        public static bool Buscar(NoGreedy? raiz, int chave)
        {
            var no = raiz;
            while (no != null)
            {
                if (chave == no.Chave)
                    return true;
                else if (chave < no.Chave)
                    no = no.Esquerdo;
                else
                    no = no.Direito;
            }
            return false;
        }
        
        /// <summary>
        /// Calcula a altura da árvore
        /// </summary>
        public static int CalcularAltura(NoGreedy? no)
        {
            if (no == null) return 0;
            return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
        }
        
        /// <summary>
        /// Conta o número de nós na árvore
        /// </summary>
        public static int ContarNos(NoGreedy? no)
        {
            if (no == null) return 0;
            return 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);
        }
        
        // Métodos auxiliares para demonstração
        
        private static void CompararComOtimo(int[] chaves, double[] freqInternas, double[] freqExternas, double custoGreedy)
        {
            try
            {
                ArvoreOtima arvoreOtima = new ArvoreOtima();
                arvoreOtima.InicializarArvoreOtima(chaves, freqInternas, freqExternas);
                double custoOtimo = arvoreOtima.ObterCustoOtimo();
                
                double diferenca = ((custoGreedy - custoOtimo) / custoOtimo) * 100;
                Console.WriteLine($"📊 Comparação com ótimo:");
                Console.WriteLine($"   • Custo ótimo: {custoOtimo:F2}");
                Console.WriteLine($"   • Custo Greedy: {custoGreedy:F2}");
                Console.WriteLine($"   • Diferença: +{diferenca:F1}% do ótimo");
                
                arvoreOtima.Finalizar();
            }
            catch (Exception)
            {
                Console.WriteLine("📊 Não foi possível comparar com solução ótima");
            }
        }
        
        private static void TestarBusca(NoGreedy? arvore, int[] chaves)
        {
            foreach (int chave in chaves)
            {
                bool encontrado = Buscar(arvore, chave);
                Console.WriteLine($"   • Buscar {chave}: {(encontrado ? "✓ Encontrada" : "✗ Não encontrada")}");
            }
        }
        
        private static void AnalisarEstrutura(NoGreedy? arvore)
        {
            if (arvore == null)
            {
                Console.WriteLine("   • Árvore vazia");
                return;
            }
            
            int altura = CalcularAltura(arvore);
            int numNos = ContarNos(arvore);
            
            Console.WriteLine($"   • Altura da árvore: {altura}");
            Console.WriteLine($"   • Número de nós: {numNos}");
            Console.WriteLine($"   • Raiz: {arvore.Chave} (freq: {arvore.Frequencia:F1})");
            Console.WriteLine($"   • Balanceamento: {AnaliseBalanceamento(arvore)}");
        }
        
        private static string AnaliseBalanceamento(NoGreedy? no)
        {
            if (no == null) return "N/A";
            
            int alturaEsq = CalcularAltura(no.Esquerdo);
            int alturaDir = CalcularAltura(no.Direito);
            int diferenca = Math.Abs(alturaEsq - alturaDir);
            
            if (diferenca <= 1)
                return "Bem balanceada";
            else if (diferenca <= 3)
                return "Moderadamente desbalanceada";
            else
                return "Muito desbalanceada";
        }
    }
    
    /// <summary>
    /// Classe para representar um nó da árvore Greedy
    /// </summary>
    public class NoGreedy(int chave, double freq)
    {
        public int Chave { get; set; } = chave;
        public double Frequencia { get; set; } = freq;
        public NoGreedy? Esquerdo { get; set; } = null;
        public NoGreedy? Direito { get; set; } = null;
    }
}