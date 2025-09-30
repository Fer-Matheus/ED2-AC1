
namespace AC1
{
    /// Classe que representa um nó da árvore binária ótima
    public class NoArvoreOtima(int chave, double frequencia = 0)
    {
        public int Chave { get; set; } = chave;
        public double FrequenciaInterna { get; set; } = frequencia;
        public NoArvoreOtima? Esquerdo { get; set; } = null;
        public NoArvoreOtima? Direito { get; set; } = null;
    }

    /// Implementação da Árvore Binária de Busca Ótima
    /// Utiliza programação dinâmica para encontrar a árvore com menor custo esperado
    public class ArvoreOtima
    {
        private NoArvoreOtima? raiz;
        private int[] chaves;
        private double[] frequenciasInternas;  // p[i] = frequência de busca da chave i
        private double[] frequenciasExternas;  // q[i] = frequência de busca externa entre chaves i e i+1
        private double[,] custoOtimo;          // e[i,j] = custo ótimo para subárvore com chaves i+1...j
        private double[,] somaPesos;           // w[i,j] = soma dos pesos para chaves i+1...j
        private int[,] raizOtima;              // root[i,j] = raiz ótima para subárvore com chaves i+1...j
        private int n;

        public ArvoreOtima()
        {
            raiz = null;
            chaves = [];
            frequenciasInternas = [];
            frequenciasExternas = [];
            custoOtimo = new double[0, 0];
            somaPesos = new double[0, 0];
            raizOtima = new int[0, 0];
            n = 0;
        }

        /// Inicializa a árvore ótima com as chaves e frequências fornecidas
        public void InicializarArvoreOtima(int[] chaves, double[] frequenciasInternas, double[] frequenciasExternas)
        {
            if (chaves.Length != frequenciasInternas.Length)
                throw new ArgumentException("Número de chaves deve ser igual ao número de frequências internas");
            
            if (frequenciasExternas.Length != chaves.Length + 1)
                throw new ArgumentException("Número de frequências externas deve ser igual ao número de chaves + 1");

            this.n = chaves.Length;
            this.chaves = new int[n + 1]; // Índice 1..n
            this.frequenciasInternas = new double[n + 1]; // p[1..n]
            this.frequenciasExternas = new double[n + 1]; // q[0..n]

            // Copiar dados (ajustando índices para começar em 1)
            for (int i = 0; i < n; i++)
            {
                this.chaves[i + 1] = chaves[i];
                this.frequenciasInternas[i + 1] = frequenciasInternas[i];
                this.frequenciasExternas[i] = frequenciasExternas[i];
            }
            this.frequenciasExternas[n] = frequenciasExternas[n];

            // Inicializar matrizes de programação dinâmica
            custoOtimo = new double[n + 2, n + 1];
            somaPesos = new double[n + 2, n + 1];
            raizOtima = new int[n + 1, n + 1];

            // Calcular a árvore ótima
            CalcularArvoreOtima();
            
            // Construir a árvore física
            raiz = ConstruirArvore(1, n);
        }

        /// Algoritmo de programação dinâmica para calcular a árvore binária ótima
        /// Baseado no algoritmo de Knuth (Optimal Binary Search Trees)
        private void CalcularArvoreOtima()
        {
            // Inicializar casos base (subárvores vazias)
            for (int i = 1; i <= n + 1; i++)
            {
                custoOtimo[i, i - 1] = frequenciasExternas[i - 1];
                somaPesos[i, i - 1] = frequenciasExternas[i - 1];
            }

            // Calcular para subárvores de tamanho crescente
            for (int l = 1; l <= n; l++) // l = tamanho da subárvore
            {
                for (int i = 1; i <= n - l + 1; i++) // i = início da subárvore
                {
                    int j = i + l - 1; // j = fim da subárvore
                    custoOtimo[i, j] = double.MaxValue;

                    // Calcular soma dos pesos para esta subárvore
                    somaPesos[i, j] = somaPesos[i, j - 1] + frequenciasInternas[j] + frequenciasExternas[j];

                    // Tentar cada possível raiz k para a subárvore chaves[i..j]
                    for (int k = i; k <= j; k++)
                    {
                        double custo = custoOtimo[i, k - 1] + custoOtimo[k + 1, j] + somaPesos[i, j];
                        
                        if (custo < custoOtimo[i, j])
                        {
                            custoOtimo[i, j] = custo;
                            raizOtima[i, j] = k;
                        }
                    }
                }
            }
        }

        /// Constrói a árvore física a partir das tabelas de programação dinâmica
        private NoArvoreOtima? ConstruirArvore(int i, int j)
        {
            if (i > j)
                return null;

            int k = raizOtima[i, j];
            NoArvoreOtima no = new NoArvoreOtima(chaves[k], frequenciasInternas[k]);
            
            no.Esquerdo = ConstruirArvore(i, k - 1);
            no.Direito = ConstruirArvore(k + 1, j);
            
            return no;
        }

        /// Busca uma chave na árvore ótima
        public bool Buscar(int chave)
        {
            return BuscarRecursivo(raiz, chave);
        }

        private static bool BuscarRecursivo(NoArvoreOtima? no, int chave)
        {
            if (no == null)
                return false;

            if (chave == no.Chave)
                return true;
            else if (chave < no.Chave)
                return BuscarRecursivo(no.Esquerdo, chave);
            else
                return BuscarRecursivo(no.Direito, chave);
        }

        /// Exibe a árvore em percurso em-ordem
        public void MostrarArvore()
        {
            Console.WriteLine("Árvore Binária Ótima (percurso em-ordem):");
            if (raiz == null)
            {
                Console.WriteLine("Árvore vazia.");
                return;
            }
            MostrarEmOrdem(raiz);
            Console.WriteLine();
        }

        private static void MostrarEmOrdem(NoArvoreOtima? no)
        {
            if (no != null)
            {
                MostrarEmOrdem(no.Esquerdo);
                Console.Write($"{no.Chave}(p={no.FrequenciaInterna:F2}) ");
                MostrarEmOrdem(no.Direito);
            }
        }

        /// Exibe a estrutura visual da árvore
        public void MostrarEstrutura()
        {
            Console.WriteLine("Estrutura da Árvore Binária Ótima:");
            if (raiz == null)
            {
                Console.WriteLine("Árvore vazia.");
                return;
            }
            MostrarEstrutura(raiz, "", true);
        }

        private static void MostrarEstrutura(NoArvoreOtima? no, string prefixo, bool ehUltimo)
        {
            if (no != null)
            {
                Console.WriteLine(prefixo + (ehUltimo ? "└── " : "├── ") + 
                    $"{no.Chave} (freq: {no.FrequenciaInterna:F2})");
                
                if (no.Esquerdo != null || no.Direito != null)
                {
                    if (no.Esquerdo != null)
                        MostrarEstrutura(no.Esquerdo, prefixo + (ehUltimo ? "    " : "│   "), no.Direito == null);
                    else
                        Console.WriteLine(prefixo + (ehUltimo ? "    " : "│   ") + "├── null");

                    if (no.Direito != null)
                        MostrarEstrutura(no.Direito, prefixo + (ehUltimo ? "    " : "│   "), true);
                    else
                        Console.WriteLine(prefixo + (ehUltimo ? "    " : "│   ") + "└── null");
                }
            }
        }

        /// Retorna o custo ótimo total da árvore
        public double ObterCustoOtimo()
        {
            return n > 0 ? custoOtimo[1, n] : 0;
        }

        /// Exibe as tabelas de programação dinâmica para análise
        public void MostrarTabelas()
        {
            Console.WriteLine("\n=== TABELAS DE PROGRAMAÇÃO DINÂMICA ===");
            
            Console.WriteLine("\nFrequências Internas (p[i]):");
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"p[{i}]={frequenciasInternas[i]:F2} ");
            }
            
            Console.WriteLine("\n\nFrequências Externas (q[i]):");
            for (int i = 0; i <= n; i++)
            {
                Console.Write($"q[{i}]={frequenciasExternas[i]:F2} ");
            }

            Console.WriteLine("\n\nMatriz de Custos Ótimos (e[i,j]):");
            Console.Write("     ");
            for (int j = 0; j <= n; j++)
                Console.Write($"{j,8}");
            Console.WriteLine();
            
            for (int i = 1; i <= n + 1; i++)
            {
                Console.Write($"{i,3}: ");
                for (int j = 0; j <= n; j++)
                {
                    if (j >= i - 1)
                        Console.Write($"{custoOtimo[i, j],8:F2}");
                    else
                        Console.Write($"{"",8}");
                }
                Console.WriteLine();
            }

            Console.WriteLine("\nMatriz de Raízes Ótimas (root[i,j]):");
            Console.Write("     ");
            for (int j = 1; j <= n; j++)
                Console.Write($"{j,6}");
            Console.WriteLine();
            
            for (int i = 1; i <= n; i++)
            {
                Console.Write($"{i,3}: ");
                for (int j = 1; j <= n; j++)
                {
                    if (j >= i)
                        Console.Write($"{raizOtima[i, j],6}");
                    else
                        Console.Write($"{"",6}");
                }
                Console.WriteLine();
            }
        }

        /// Calcula o custo esperado de busca baseado nas frequências
        public double CalcularCustoEsperado()
        {
            if (raiz == null) return 0;
            
            double custoTotal = 0;
            CalcularCustoEsperadoRecursivo(raiz, 1, ref custoTotal);
            
            // Adicionar custo das buscas externas
            for (int i = 0; i <= n; i++)
            {
                custoTotal += frequenciasExternas[i] * ObterProfundidadeExterna(i);
            }
            
            return custoTotal;
        }

        private static void CalcularCustoEsperadoRecursivo(NoArvoreOtima? no, int profundidade, ref double custoTotal)
        {
            if (no != null)
            {
                custoTotal += no.FrequenciaInterna * profundidade;
                CalcularCustoEsperadoRecursivo(no.Esquerdo, profundidade + 1, ref custoTotal);
                CalcularCustoEsperadoRecursivo(no.Direito, profundidade + 1, ref custoTotal);
            }
        }

        private static int ObterProfundidadeExterna(int indiceExterno)
        {
            // Simplificação: assume profundidade 1 para buscas externas
            // Em uma implementação completa, calcularia a profundidade real baseada na posição
            return 1;
        }

        /// Limpa a árvore
        public void Finalizar()
        {
            raiz = null;
            chaves = [];
            frequenciasInternas = [];
            frequenciasExternas = [];
            n = 0;
        }

        /// Verifica se a árvore está vazia
        public bool EstaVazia()
        {
            return raiz == null;
        }
    }
}