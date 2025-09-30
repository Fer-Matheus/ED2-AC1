namespace AC1;

// Classe que representa um nó da árvore SPLAY
public class NoSPLAY(int dado)
{
    public int Dado { get; set; } = dado;
    public NoSPLAY? Esquerdo { get; set; } = null;
    public NoSPLAY? Direito { get; set; } = null;
}

// Classe principal da árvore SPLAY
public class SPLAY
{
    private NoSPLAY? raiz;

    public SPLAY()
    {
        raiz = null;
    }

    // SPLAYInicializa - Inicializa a árvore SPLAY
    public void SPLAYInicializa()
    {
        raiz = null;
    }

    // SPLAYRotacaoZig - Rotação simples à direita (Zig)
    private static NoSPLAY SPLAYRotacaoZig(NoSPLAY y)
    {
        NoSPLAY x = y.Esquerdo!;
        y.Esquerdo = x.Direito;
        x.Direito = y;
        return x;
    }

    // SPLAYRotacaoZag - Rotação simples à esquerda (Zag)
    private static NoSPLAY SPLAYRotacaoZag(NoSPLAY x)
    {
        NoSPLAY y = x.Direito!;
        x.Direito = y.Esquerdo;
        y.Esquerdo = x;
        return y;
    }

    // SPLAYRotacaoZigZig - Rotação dupla à direita (Zig-Zig)
    public static NoSPLAY SPLAYRotacaoZigZig(NoSPLAY z)
    {
        z = SPLAYRotacaoZig(z);     // Primeira rotação Zig
        z = SPLAYRotacaoZig(z);     // Segunda rotação Zig
        return z;
    }

    // SPLAYRotacaoZagZag - Rotação dupla à esquerda (Zag-Zag)
    public static NoSPLAY SPLAYRotacaoZagZag(NoSPLAY z)
    {
        z = SPLAYRotacaoZag(z);     // Primeira rotação Zag
        z = SPLAYRotacaoZag(z);     // Segunda rotação Zag
        return z;
    }

    // SPLAYRotacaoZigZag - Rotação Zig-Zag (Esquerda-Direita)
    public static NoSPLAY SPLAYRotacaoZigZag(NoSPLAY z)
    {
        z.Esquerdo = SPLAYRotacaoZag(z.Esquerdo!);  // Zag no filho esquerdo
        z = SPLAYRotacaoZig(z);                     // Zig na raiz
        return z;
    }

    // SPLAYRotacaoZagZig - Rotação Zag-Zig (Direita-Esquerda)
    public static NoSPLAY SPLAYRotacaoZagZig(NoSPLAY z)
    {
        z.Direito = SPLAYRotacaoZig(z.Direito!);    // Zig no filho direito
        z = SPLAYRotacaoZag(z);                     // Zag na raiz
        return z;
    }

    // SplayOperation - Move o nó com a chave especificada para a raiz
    private static NoSPLAY? SplayOperation(NoSPLAY? raiz, int chave)
    {
        // Caso base: árvore vazia ou chave na raiz
        if (raiz == null || raiz.Dado == chave)
            return raiz;

        // Chave está na subárvore esquerda
        if (chave < raiz.Dado)
        {
            // Chave não está na árvore
            if (raiz.Esquerdo == null)
                return raiz;

            // Zig-Zig (Esquerda-Esquerda)
            if (chave < raiz.Esquerdo.Dado)
            {
                // Recursivamente splay para o neto esquerdo-esquerdo
                raiz.Esquerdo.Esquerdo = SplayOperation(raiz.Esquerdo.Esquerdo, chave);

                // Primeira rotação para raiz se o neto esquerdo-esquerdo existe
                if (raiz.Esquerdo.Esquerdo != null)
                    raiz = SPLAYRotacaoZig(raiz);
            }
            // Zig-Zag (Esquerda-Direita)
            else if (chave > raiz.Esquerdo.Dado)
            {
                // Recursivamente splay para o neto esquerdo-direito
                raiz.Esquerdo.Direito = SplayOperation(raiz.Esquerdo.Direito, chave);

                // Primeira rotação para o filho esquerdo se o neto esquerdo-direito existe
                if (raiz.Esquerdo.Direito != null)
                    raiz.Esquerdo = SPLAYRotacaoZag(raiz.Esquerdo);
            }

            // Segunda rotação para raiz se o filho esquerdo existe
            return (raiz.Esquerdo == null) ? raiz : SPLAYRotacaoZig(raiz);
        }
        // Chave está na subárvore direita
        else
        {
            // Chave não está na árvore
            if (raiz.Direito == null)
                return raiz;

            // Zag-Zig (Direita-Esquerda)
            if (chave < raiz.Direito.Dado)
            {
                // Recursivamente splay para o neto direito-esquerdo
                raiz.Direito.Esquerdo = SplayOperation(raiz.Direito.Esquerdo, chave);

                // Primeira rotação para o filho direito se o neto direito-esquerdo existe
                if (raiz.Direito.Esquerdo != null)
                    raiz.Direito = SPLAYRotacaoZig(raiz.Direito);
            }
            // Zag-Zag (Direita-Direita)
            else if (chave > raiz.Direito.Dado)
            {
                // Recursivamente splay para o neto direito-direito
                raiz.Direito.Direito = SplayOperation(raiz.Direito.Direito, chave);

                // Primeira rotação para raiz se o neto direito-direito existe
                if (raiz.Direito.Direito != null)
                    raiz = SPLAYRotacaoZag(raiz);
            }

            // Segunda rotação para raiz se o filho direito existe
            return (raiz.Direito == null) ? raiz : SPLAYRotacaoZag(raiz);
        }
    }

    // SPLAYInserirBusca - Insere um valor na árvore SPLAY (também funciona como busca)
    public bool SPLAYInserirBusca(int chave)
    {
        if (raiz == null)
        {
            raiz = new NoSPLAY(chave);
            return false; // Inserção realizada
        }

        raiz = SplayOperation(raiz, chave);

        // Se a chave já existe na raiz após o splay
        if (raiz!.Dado == chave)
            return true; // Chave encontrada

        // Inserir nova chave
        NoSPLAY novoNo = new NoSPLAY(chave);

        if (chave < raiz.Dado)
        {
            novoNo.Direito = raiz;
            novoNo.Esquerdo = raiz.Esquerdo;
            raiz.Esquerdo = null;
        }
        else
        {
            novoNo.Esquerdo = raiz;
            novoNo.Direito = raiz.Direito;
            raiz.Direito = null;
        }

        raiz = novoNo;
        return false; // Inserção realizada
    }

    // SPLAYRemove - Remove um valor da árvore SPLAY
    public bool SPLAYRemove(int chave)
    {
        if (raiz == null)
            return false; // Chave não encontrada

        raiz = SplayOperation(raiz, chave);

        // Se a chave não está na raiz após o splay
        if (raiz!.Dado != chave)
            return false; // Chave não encontrada

        // Remover a raiz
        if (raiz.Esquerdo == null)
        {
            raiz = raiz.Direito;
        }
        else
        {
            NoSPLAY temp = raiz;
            raiz = SplayOperation(raiz.Esquerdo, chave); // Splay o maior elemento da subárvore esquerda
            raiz!.Direito = temp.Direito;
        }

        return true; // Remoção realizada
    }

    // SPLAYMostra - Exibe a árvore SPLAY (percurso em-ordem)
    public void SPLAYMostra()
    {
        Console.WriteLine("Árvore SPLAY (percurso em-ordem):");
        if (raiz == null)
        {
            Console.WriteLine("Árvore vazia.");
            return;
        }
        MostrarEmOrdemSplay(raiz);
        Console.WriteLine();
    }

    // Método auxiliar para percurso em-ordem na árvore SPLAY
    private static void MostrarEmOrdemSplay(NoSPLAY? no)
    {
        if (no != null)
        {
            MostrarEmOrdemSplay(no.Esquerdo);
            Console.Write($"{no.Dado} ");
            MostrarEmOrdemSplay(no.Direito);
        }
    }

    // Método para exibir a estrutura da árvore SPLAY
    public void SPLAYMostraEstrutura()
    {
        Console.WriteLine("Estrutura da árvore SPLAY:");
        if (raiz == null)
        {
            Console.WriteLine("Árvore vazia.");
            return;
        }
        MostrarEstruturaSplay(raiz, "", true);
    }

    // Método auxiliar para mostrar a estrutura visual da árvore SPLAY
    private static void MostrarEstruturaSplay(NoSPLAY? no, string prefixo, bool ehUltimo)
    {
        if (no != null)
        {
            Console.WriteLine(prefixo + (ehUltimo ? "└── " : "├── ") + $"{no.Dado}");

            if (no.Esquerdo != null || no.Direito != null)
            {
                if (no.Esquerdo != null)
                    MostrarEstruturaSplay(no.Esquerdo, prefixo + (ehUltimo ? "    " : "│   "), no.Direito == null);
                else
                    Console.WriteLine(prefixo + (ehUltimo ? "    " : "│   ") + "├── null");

                if (no.Direito != null)
                    MostrarEstruturaSplay(no.Direito, prefixo + (ehUltimo ? "    " : "│   "), true);
                else
                    Console.WriteLine(prefixo + (ehUltimo ? "    " : "│   ") + "└── null");
            }
        }
    }

    // SPLAYFinaliza - Limpa a árvore SPLAY
    public void SPLAYFinaliza()
    {
        raiz = FinalizarRecursivoSplay(raiz);
    }

    // Método auxiliar recursivo para limpeza da árvore SPLAY
    private static NoSPLAY? FinalizarRecursivoSplay(NoSPLAY? no)
    {
        if (no == null)
            return null;

        // Limpar recursivamente as subárvores
        no.Esquerdo = FinalizarRecursivoSplay(no.Esquerdo);
        no.Direito = FinalizarRecursivoSplay(no.Direito);

        // Em C#, o garbage collector cuida da liberação de memória
        // Mas podemos limpar as referências explicitamente
        no.Esquerdo = null;
        no.Direito = null;

        return null;
    }

    // Método auxiliar para verificar se a árvore SPLAY está vazia
    public bool EstaVaziaSplay()
    {
        return raiz == null;
    }

    // Método auxiliar para obter a raiz da árvore SPLAY
    public int? ObterRaizSplay()
    {
        return raiz?.Dado;
    }
}
