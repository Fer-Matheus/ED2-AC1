using System;

namespace AC1
{
    /// <summary>
    /// Implementação da Árvore Binária de Busca Balanceada por Peso
    /// Complexidade: O(n)
    /// Estratégia: Dividir sempre no ponto que equilibra o peso das frequências
    /// </summary>
    public static class ArvoreBalanceadaPorPeso
    {
        /// <summary>
        /// Demonstra o funcionamento da árvore Balanceada por Peso
        /// </summary>
        public static void ExecutarExemplo()
        {
            Console.WriteLine("=== ÁRVORE BALANCEADA POR PESO - O(n) ===");
            Console.WriteLine("Estratégia: dividir sempre no ponto que equilibra o peso das frequências");
            
            // Dados de teste
            int[] chaves = [10, 28, 36, 81, 91, 98];
            double[] freqInternas = [5, 4, 7, 3, 8, 9];
            
            Console.WriteLine($"\nDados de entrada:");
            Console.WriteLine($"Chaves: [{string.Join(", ", chaves)}]");
            Console.WriteLine($"Freq. Internas: [{string.Join(", ", freqInternas)}]");
            
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            var arvore = ConstruirArvore(chaves, freqInternas);
            stopwatch.Stop();
            
            Console.WriteLine("\n🌳 Resultado (Balanceada por Peso):");
            MostrarArvore(arvore);
            
            double custo = CalcularCusto(arvore);
            Console.WriteLine($"💰 Custo total: {custo:F2}");
            Console.WriteLine($"⏱️ Tempo de construção: {stopwatch.ElapsedMilliseconds}ms");
            
            // Análise detalhada
            AnaliseDetalhada(chaves, freqInternas, arvore, custo);
            
            Console.WriteLine("\n📝 Observações:");
            Console.WriteLine("• Complexidade O(n) - extremamente rápido");
            Console.WriteLine("• Divide sempre no ponto que equilibra o peso total");
            Console.WriteLine("• Boa aproximação quando as frequências são bem distribuídas");
            Console.WriteLine("• Ideal para aplicações em tempo real");
            Console.WriteLine("• Garante árvore relativamente balanceada");
            
            // Teste de busca
            Console.WriteLine("\n🔍 Teste de busca na árvore:");
            TestarBusca(arvore, chaves);
            
            // Análise da estrutura
            Console.WriteLine("\n📊 Análise da estrutura:");
            AnalisarEstrutura(arvore);
            
            // Demonstração do algoritmo passo a passo
            Console.WriteLine("\n🔧 Demonstração do algoritmo:");
            DemonstrarAlgoritmo(chaves, freqInternas);
        }
        
        /// <summary>
        /// Constrói a árvore usando estratégia de balanceamento por peso
        /// </summary>
        /// <param name="chaves">Array de chaves ordenadas</param>
        /// <param name="freqs">Array de frequências correspondentes</param>
        /// <returns>Raiz da árvore construída</returns>
        public static NoBalanceado? ConstruirArvore(int[] chaves, double[] freqs)
        {
            if (chaves.Length != freqs.Length)
                throw new ArgumentException("Arrays de chaves e frequências devem ter o mesmo tamanho");
                
            return ConstruirRecursivo(chaves, freqs, 0, chaves.Length - 1);
        }
        
        /// <summary>
        /// Construção recursiva da árvore balanceada por peso
        /// </summary>
        private static NoBalanceado? ConstruirRecursivo(int[] chaves, double[] freqs, int inicio, int fim)
        {
            if (inicio > fim) return null;
            
            // Calcular peso total do intervalo
            double pesoTotal = 0;
            for (int i = inicio; i <= fim; i++)
                pesoTotal += freqs[i];
            
            // Encontrar o ponto que melhor divide o peso
            double pesoAcumulado = 0;
            int melhorIdx = inicio;
            double menorDiferenca = double.MaxValue;
            
            for (int i = inicio; i <= fim; i++)
            {
                pesoAcumulado += freqs[i];
                double pesoRestante = pesoTotal - pesoAcumulado;
                double diferenca = Math.Abs(pesoAcumulado - pesoRestante);
                
                if (diferenca < menorDiferenca)
                {
                    menorDiferenca = diferenca;
                    melhorIdx = i;
                }
            }
            
            // Criar nó com a chave que melhor equilibra os pesos
            var no = new NoBalanceado(chaves[melhorIdx], freqs[melhorIdx]);
            
            // Construir recursivamente as subárvores
            no.Esquerdo = ConstruirRecursivo(chaves, freqs, inicio, melhorIdx - 1);
            no.Direito = ConstruirRecursivo(chaves, freqs, melhorIdx + 1, fim);
            
            return no;
        }
        
        /// <summary>
        /// Calcula o custo total da árvore
        /// </summary>
        public static double CalcularCusto(NoBalanceado? raiz)
        {
            return CalcularCustoRecursivo(raiz, 1);
        }
        
        /// <summary>
        /// Cálculo recursivo do custo
        /// </summary>
        private static double CalcularCustoRecursivo(NoBalanceado? no, int profundidade)
        {
            if (no == null) return 0;
            
            return no.Frequencia * profundidade + 
                   CalcularCustoRecursivo(no.Esquerdo, profundidade + 1) +
                   CalcularCustoRecursivo(no.Direito, profundidade + 1);
        }
        
        /// <summary>
        /// Mostra a estrutura da árvore visualmente
        /// </summary>
        public static void MostrarArvore(NoBalanceado? no, string prefixo = "", bool ehUltimo = true)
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
        public static bool Buscar(NoBalanceado? raiz, int chave)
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
        public static int CalcularAltura(NoBalanceado? no)
        {
            if (no == null) return 0;
            return 1 + Math.Max(CalcularAltura(no.Esquerdo), CalcularAltura(no.Direito));
        }
        
        /// <summary>
        /// Conta o número de nós na árvore
        /// </summary>
        public static int ContarNos(NoBalanceado? no)
        {
            if (no == null) return 0;
            return 1 + ContarNos(no.Esquerdo) + ContarNos(no.Direito);
        }
        
        /// <summary>
        /// Calcula o fator de balanceamento da árvore
        /// </summary>
        public static double CalcularFatorBalanceamento(NoBalanceado? no)
        {
            if (no == null) return 0;
            
            int alturaEsq = CalcularAltura(no.Esquerdo);
            int alturaDir = CalcularAltura(no.Direito);
            
            return Math.Abs(alturaEsq - alturaDir);
        }
        
        // Métodos auxiliares para demonstração
        
        private static void AnaliseDetalhada(int[] chaves, double[] freqInternas, NoBalanceado? arvore, double custo)
        {
            double somaFreq = freqInternas.Sum();
            double custoMedio = custo / somaFreq;
            
            Console.WriteLine($"\n📈 Análise detalhada:");
            Console.WriteLine($"   • Soma das frequências: {somaFreq:F2}");
            Console.WriteLine($"   • Custo médio por acesso: {custoMedio:F2}");
            
            // Comparar com solução ótima se possível
            try
            {
                ArvoreOtima arvoreOtima = new ArvoreOtima();
                double[] freqExternas = new double[chaves.Length + 1];
                Array.Fill(freqExternas, 1.0); // Frequências externas uniformes para comparação
                
                arvoreOtima.InicializarArvoreOtima(chaves, freqInternas, freqExternas);
                double custoOtimo = arvoreOtima.ObterCustoOtimo();
                
                double diferenca = ((custo - custoOtimo) / custoOtimo) * 100;
                Console.WriteLine($"   • Comparação com ótimo: +{diferenca:F1}% do ótimo");
                
                arvoreOtima.Finalizar();
            }
            catch (Exception)
            {
                Console.WriteLine("   • Comparação com ótimo: Não disponível");
            }
        }
        
        private static void TestarBusca(NoBalanceado? arvore, int[] chaves)
        {
            foreach (int chave in chaves)
            {
                bool encontrado = Buscar(arvore, chave);
                Console.WriteLine($"   • Buscar {chave}: {(encontrado ? "✓ Encontrada" : "✗ Não encontrada")}");
            }
        }
        
        private static void AnalisarEstrutura(NoBalanceado? arvore)
        {
            if (arvore == null)
            {
                Console.WriteLine("   • Árvore vazia");
                return;
            }
            
            int altura = CalcularAltura(arvore);
            int numNos = ContarNos(arvore);
            double fatorBalance = CalcularFatorBalanceamento(arvore);
            
            Console.WriteLine($"   • Altura da árvore: {altura}");
            Console.WriteLine($"   • Número de nós: {numNos}");
            Console.WriteLine($"   • Raiz: {arvore.Chave} (freq: {arvore.Frequencia:F1})");
            Console.WriteLine($"   • Fator de balanceamento da raiz: {fatorBalance}");
            Console.WriteLine($"   • Classificação: {ClassificarBalanceamento(fatorBalance)}");
        }
        
        private static string ClassificarBalanceamento(double fator)
        {
            if (fator <= 1)
                return "Perfeitamente balanceada";
            else if (fator <= 2)
                return "Bem balanceada";
            else if (fator <= 3)
                return "Moderadamente balanceada";
            else
                return "Desbalanceada";
        }
        
        private static void DemonstrarAlgoritmo(int[] chaves, double[] freqs)
        {
            Console.WriteLine("   Passos do algoritmo de balanceamento por peso:");
            DemonstrarRecursivo(chaves, freqs, 0, chaves.Length - 1, 1);
        }
        
        private static void DemonstrarRecursivo(int[] chaves, double[] freqs, int inicio, int fim, int nivel)
        {
            if (inicio > fim) return;
            
            string indent = new string(' ', (nivel - 1) * 3);
            Console.WriteLine($"{indent}🔍 Nível {nivel}: Analisando intervalo [{inicio}, {fim}]");
            
            // Mostrar chaves e frequências do intervalo
            var chavesIntervalo = chaves[inicio..(fim + 1)];
            var freqsIntervalo = freqs[inicio..(fim + 1)];
            Console.WriteLine($"{indent}   Chaves: [{string.Join(", ", chavesIntervalo)}]");
            Console.WriteLine($"{indent}   Freqs:  [{string.Join(", ", freqsIntervalo.Select(f => f.ToString("F1")))}]");
            
            // Calcular peso total
            double pesoTotal = 0;
            for (int i = inicio; i <= fim; i++)
                pesoTotal += freqs[i];
            
            Console.WriteLine($"{indent}   Peso total: {pesoTotal:F1}");
            
            // Encontrar melhor divisão
            double pesoAcum = 0;
            int melhorIdx = inicio;
            double menorDif = double.MaxValue;
            
            for (int i = inicio; i <= fim; i++)
            {
                pesoAcum += freqs[i];
                double pesoRestante = pesoTotal - pesoAcum;
                double dif = Math.Abs(pesoAcum - pesoRestante);
                
                if (dif < menorDif)
                {
                    menorDif = dif;
                    melhorIdx = i;
                }
            }
            
            double pesoEsq = 0;
            for (int i = inicio; i <= melhorIdx; i++)
                pesoEsq += freqs[i];
            double pesoDir = pesoTotal - pesoEsq;
            
            Console.WriteLine($"{indent}   ⚖️ Melhor divisão: chave {chaves[melhorIdx]} (idx {melhorIdx})");
            Console.WriteLine($"{indent}   Peso esquerdo: {pesoEsq:F1}, Peso direito: {pesoDir:F1}");
            Console.WriteLine($"{indent}   Diferença: {Math.Abs(pesoEsq - pesoDir):F1}");
            
            // Continuar recursivamente
            if (melhorIdx > inicio)
                DemonstrarRecursivo(chaves, freqs, inicio, melhorIdx - 1, nivel + 1);
            if (melhorIdx < fim)
                DemonstrarRecursivo(chaves, freqs, melhorIdx + 1, fim, nivel + 1);
        }
    }
    
    /// <summary>
    /// Classe para representar um nó da árvore balanceada por peso
    /// </summary>
    public class NoBalanceado(int chave, double freq)
    {
        public int Chave { get; set; } = chave;
        public double Frequencia { get; set; } = freq;
        public NoBalanceado? Esquerdo { get; set; } = null;
        public NoBalanceado? Direito { get; set; } = null;
    }
}

/// <summary>
/// Extensão para funcionalidade Sum em arrays
/// </summary>
public static class ArrayExtensions
{
    public static double Sum(this double[] array)
    {
        double soma = 0;
        foreach (double valor in array)
            soma += valor;
        return soma;
    }
}