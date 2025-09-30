namespace AC1
{
    // Classe que representa um nó da árvore AVL
    public class NoAVL(int dado)
    {
        public int Dado { get; set; } = dado;
        public NoAVL? Esquerdo { get; set; } = null;
        public NoAVL? Direito { get; set; } = null;
        public int Altura { get; set; } = 1;
    }

    // Classe principal da árvore AVL
    public class AVL
    {
        private NoAVL? raiz;

        public AVL()
        {
            raiz = null;
        }

        // Método auxiliar para obter a altura de um nó
        private static int ObterAltura(NoAVL? no)
        {
            if (no == null)
                return 0;
            return no.Altura;
        }

        // Método auxiliar para obter o fator de balanceamento
        private int ObterFatorBalanceamento(NoAVL? no)
        {
            if (no == null)
                return 0;
            return ObterAltura(no.Esquerdo) - ObterAltura(no.Direito);
        }

        // Método auxiliar para atualizar a altura de um nó
        private void AtualizarAltura(NoAVL no)
        {
            no.Altura = 1 + Math.Max(ObterAltura(no.Esquerdo), ObterAltura(no.Direito));
        }

        // AVLInicializa - Inicializa a árvore AVL
        public void AVLInicializa()
        {
            raiz = null;
        }

        // RotacaoSimples - Rotação simples à direita
        private NoAVL RotacaoSimplesDireita(NoAVL y)
        {
            NoAVL x = y.Esquerdo!;
            NoAVL? T2 = x.Direito;

            // Executa a rotação
            x.Direito = y;
            y.Esquerdo = T2;

            // Atualiza as alturas
            AtualizarAltura(y);
            AtualizarAltura(x);

            // Retorna a nova raiz
            return x;
        }

        // RotacaoSimples - Rotação simples à esquerda
        private NoAVL RotacaoSimplesEsquerda(NoAVL x)
        {
            NoAVL y = x.Direito!;
            NoAVL? T2 = y.Esquerdo;

            // Executa a rotação
            y.Esquerdo = x;
            x.Direito = T2;

            // Atualiza as alturas
            AtualizarAltura(x);
            AtualizarAltura(y);

            // Retorna a nova raiz
            return y;
        }

        // RotacaoDupla - Rotação dupla esquerda-direita
        private NoAVL RotacaoDuplaEsquerdaDireita(NoAVL no)
        {
            no.Esquerdo = RotacaoSimplesEsquerda(no.Esquerdo!);
            return RotacaoSimplesDireita(no);
        }

        // RotacaoDupla - Rotação dupla direita-esquerda
        private NoAVL RotacaoDuplaDireitaEsquerda(NoAVL no)
        {
            no.Direito = RotacaoSimplesDireita(no.Direito!);
            return RotacaoSimplesEsquerda(no);
        }

        // AVLInserir - Insere um valor na árvore AVL
        public void AVLInserir(int dado)
        {
            raiz = InserirRecursivo(raiz, dado);
        }

        // Método auxiliar recursivo para inserção
        private NoAVL InserirRecursivo(NoAVL? no, int dado)
        {
            // 1. Inserção normal de BST
            if (no == null)
                return new NoAVL(dado);

            if (dado < no.Dado)
                no.Esquerdo = InserirRecursivo(no.Esquerdo, dado);
            else if (dado > no.Dado)
                no.Direito = InserirRecursivo(no.Direito, dado);
            else // Dados iguais não são permitidos
                return no;

            // 2. Atualizar altura do nó ancestral
            AtualizarAltura(no);

            // 3. Obter o fator de balanceamento
            int balance = ObterFatorBalanceamento(no);

            // 4. Se o nó ficou desbalanceado, há 4 casos:

            // Caso Esquerda-Esquerda
            if (balance > 1 && dado < no.Esquerdo!.Dado)
                return RotacaoSimplesDireita(no);

            // Caso Direita-Direita
            if (balance < -1 && dado > no.Direito!.Dado)
                return RotacaoSimplesEsquerda(no);

            // Caso Esquerda-Direita
            if (balance > 1 && dado > no.Esquerdo!.Dado)
                return RotacaoDuplaEsquerdaDireita(no);

            // Caso Direita-Esquerda
            if (balance < -1 && dado < no.Direito!.Dado)
                return RotacaoDuplaDireitaEsquerda(no);

            // Retorna o nó (sem mudança)
            return no;
        }

        // AVLBusca - Busca um valor na árvore AVL
        public bool AVLBusca(int dado)
        {
            return BuscarRecursivo(raiz, dado);
        }

        // Método auxiliar recursivo para busca
        private static bool BuscarRecursivo(NoAVL? no, int dado)
        {
            // Caso base: nó vazio ou valor encontrado
            if (no == null)
                return false;

            if (dado == no.Dado)
                return true;

            // Buscar na subárvore esquerda ou direita
            if (dado < no.Dado)
                return BuscarRecursivo(no.Esquerdo, dado);
            else
                return BuscarRecursivo(no.Direito, dado);
        }

        // AVLRemove - Remove um valor da árvore AVL
        public void AVLRemove(int dado)
        {
            raiz = RemoverRecursivo(raiz, dado);
        }

        // Método auxiliar recursivo para remoção
        private NoAVL? RemoverRecursivo(NoAVL? no, int dado)
        {
            // 1. Remoção normal de BST
            if (no == null)
                return no;

            if (dado < no.Dado)
                no.Esquerdo = RemoverRecursivo(no.Esquerdo, dado);
            else if (dado > no.Dado)
                no.Direito = RemoverRecursivo(no.Direito, dado);
            else
            {
                // Nó com apenas um filho ou nenhum filho
                if (no.Esquerdo == null || no.Direito == null)
                {
                    NoAVL? temp = no.Esquerdo ?? no.Direito;

                    // Caso sem filhos
                    if (temp == null)
                    {
                        temp = no;
                        no = null;
                    }
                    else // Caso com um filho
                        no = temp; // Copia o conteúdo do filho não-vazio
                }
                else
                {
                    // Nó com dois filhos: obter o sucessor inorder (menor na subárvore direita)
                    NoAVL temp = ObterMenorValor(no.Direito);

                    // Copiar o dado do sucessor inorder para este nó
                    no.Dado = temp.Dado;

                    // Deletar o sucessor inorder
                    no.Direito = RemoverRecursivo(no.Direito, temp.Dado);
                }
            }

            // Se a árvore tinha apenas um nó, retorna
            if (no == null)
                return no;

            // 2. Atualizar altura do nó atual
            AtualizarAltura(no);

            // 3. Obter o fator de balanceamento
            int balance = ObterFatorBalanceamento(no);

            // 4. Se o nó ficou desbalanceado, há 4 casos:

            // Caso Esquerda-Esquerda
            if (balance > 1 && ObterFatorBalanceamento(no.Esquerdo) >= 0)
                return RotacaoSimplesDireita(no);

            // Caso Esquerda-Direita
            if (balance > 1 && ObterFatorBalanceamento(no.Esquerdo) < 0)
                return RotacaoDuplaEsquerdaDireita(no);

            // Caso Direita-Direita
            if (balance < -1 && ObterFatorBalanceamento(no.Direito) <= 0)
                return RotacaoSimplesEsquerda(no);

            // Caso Direita-Esquerda
            if (balance < -1 && ObterFatorBalanceamento(no.Direito) > 0)
                return RotacaoDuplaDireitaEsquerda(no);

            return no;
        }

        // Método auxiliar para encontrar o nó com menor valor
        private static NoAVL ObterMenorValor(NoAVL no)
        {
            NoAVL atual = no;
            while (atual.Esquerdo != null)
                atual = atual.Esquerdo;
            return atual;
        }

        // AVLMostra - Exibe a árvore AVL (percurso em-ordem)
        public void AVLMostra()
        {
            Console.WriteLine("Árvore AVL (percurso em-ordem):");
            if (raiz == null)
            {
                Console.WriteLine("Árvore vazia.");
                return;
            }
            MostrarEmOrdem(raiz);
            Console.WriteLine();
        }

        // Método auxiliar para percurso em-ordem
        private static void MostrarEmOrdem(NoAVL? no)
        {
            if (no != null)
            {
                MostrarEmOrdem(no.Esquerdo);
                Console.Write($"{no.Dado} ");
                MostrarEmOrdem(no.Direito);
            }
        }

        // Método para exibir a estrutura da árvore
        public void AVLMostraEstrutura()
        {
            Console.WriteLine("Estrutura da árvore AVL:");
            if (raiz == null)
            {
                Console.WriteLine("Árvore vazia.");
                return;
            }
            MostrarEstrutura(raiz, "", true);
        }

        // Método auxiliar para mostrar a estrutura visual
        private static void MostrarEstrutura(NoAVL? no, string prefixo, bool ehUltimo)
        {
            if (no != null)
            {
                Console.WriteLine(prefixo + (ehUltimo ? "└── " : "├── ") + $"{no.Dado} (h:{no.Altura})");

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

        // AVLFinaliza - Limpa a árvore AVL
        public void AVLFinaliza()
        {
            raiz = FinalizarRecursivo(raiz);
        }

        // Método auxiliar recursivo para limpeza
        private static NoAVL? FinalizarRecursivo(NoAVL? no)
        {
            if (no == null)
                return null;

            // Limpar recursivamente as subárvores
            no.Esquerdo = FinalizarRecursivo(no.Esquerdo);
            no.Direito = FinalizarRecursivo(no.Direito);

            // Em C#, o garbage collector cuida da liberação de memória
            // Mas podemos limpar as referências explicitamente
            no.Esquerdo = null;
            no.Direito = null;

            return null;
        }

        // Método auxiliar para verificar se a árvore está vazia
        public bool EstaVazia()
        {
            return raiz == null;
        }

        // Método auxiliar para obter a altura da árvore
        public int ObterAlturaArvore()
        {
            return ObterAltura(raiz);
        }

        /// <summary>
        /// Método estático para demonstração da árvore AVL
        /// </summary>
        public static void ExemploAVL()
        {
            // Demonstração da classe AVL
            Console.WriteLine("=== Demonstração da Árvore AVL ===\n");

            // Criar e inicializar a árvore AVL
            AVL arvore = new AVL();
            arvore.AVLInicializa();

            Console.WriteLine("1. Árvore inicializada:");
            arvore.AVLMostra();

            // Inserir valores
            Console.WriteLine("\n2. Inserindo valores: 10, 20, 30, 40, 50, 25");
            int[] valores = { 10, 20, 30, 40, 50, 25 };

            foreach (int valor in valores)
            {
                arvore.AVLInserir(valor);
                Console.WriteLine($"Inserido: {valor}");
            }

            Console.WriteLine("\n3. Árvore após inserções:");
            arvore.AVLMostra();

            Console.WriteLine("\n4. Estrutura visual da árvore:");
            arvore.AVLMostraEstrutura();

            // Buscar valores
            Console.WriteLine("\n5. Testando busca:");
            int[] buscar = { 25, 35, 10, 100 };
            foreach (int valor in buscar)
            {
                bool encontrado = arvore.AVLBusca(valor);
                Console.WriteLine($"Buscar {valor}: {(encontrado ? "Encontrado" : "Não encontrado")}");
            }

            // Remover valores
            Console.WriteLine("\n6. Removendo valor 30:");
            arvore.AVLRemove(30);
            arvore.AVLMostra();

            Console.WriteLine("\n7. Estrutura após remoção:");
            arvore.AVLMostraEstrutura();

            Console.WriteLine("\n8. Removendo valor 50:");
            arvore.AVLRemove(50);
            arvore.AVLMostra();

            Console.WriteLine($"\n9. Altura da árvore: {arvore.ObterAlturaArvore()}");
            Console.WriteLine($"Árvore está vazia: {arvore.EstaVazia()}");

            // Finalizar a árvore
            Console.WriteLine("\n10. Finalizando a árvore...");
            arvore.AVLFinaliza();
            Console.WriteLine($"Árvore está vazia após finalização: {arvore.EstaVazia()}");

            Console.WriteLine("\n=== Demonstração da Árvore AVL concluída ===");
        }
    }

}