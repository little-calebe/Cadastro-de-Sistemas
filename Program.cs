using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
namespace Mercado_SENAC
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcao = 0;


            while (opcao != 10)
            {
                
                Console.WriteLine("\nSistema de Cadastro");
                Console.WriteLine("\nEscolha o que você vai fazer\n");

                Console.WriteLine("1 - Cadastro de Animes");
                Console.WriteLine("2 - Cadastro de Supers");
                Console.WriteLine("3 - Cadastro de séries");
                Console.WriteLine("4 - cadastro de locadora de vhs");
                Console.WriteLine("5 - Cadastro de Oficina mecânica");
                Console.WriteLine("6 - Cadastro de Livros");
                Console.WriteLine("7 - Cadastro de restaurante Cardápio");
                Console.WriteLine("8 - Cadastro de Jogos");
                Console.WriteLine("9 - Cadastro de músicas");
                Console.WriteLine("10 - Sair");
                opcao = int.Parse(Console.ReadLine());

                switch (opcao)
                {
                    case 1:
                        cadastroAnimes();
                        break;
                    case 2:
                        cadastroSupers();
                        break;
                    case 3:
                        cadastroSeries();
                        break;
                    case 4:
                        cadastroVHS();
                        break;
                    case 5:
                        cadastroOficina();
                        break;
                    case 6:
                        cadastroLivros();
                        break;
                    case 7:
                        cadastroCardapio();
                        break;
                    case 8:
                        cadastroJogos();
                        break;
                    case 9:
                        cadastroMusicas();
                        break;
                    case 10:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Magenta;
                        Console.WriteLine(@"Tchau");
                        Console.ResetColor();
                        Console.WriteLine("\nAté mais, Volte Sempre");
                        Thread.Sleep(500);
                        Console.WriteLine("Pressione qualquer tecla para sair...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    default:
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Digite um valor válido!");
                        Thread.Sleep(500);
                        break;
                }
            }
        }
        static void cadastroAnimes()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Cadastro de Animes");
            Thread.Sleep(500);
            Console.ResetColor();

            Console.WriteLine("\ntítulo");
            string titulo = Console.ReadLine();

            Console.WriteLine("\nquantidade de episódios");
            int qtd = int.Parse(Console.ReadLine());

            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());

            Console.WriteLine("\npersonagem principal");
            string personagem = Console.ReadLine();

            Console.WriteLine("\nCategorias");
            string categorias = Console.ReadLine();

            Console.WriteLine("\nClassificação");
            string classificacao = Console.ReadLine();

            Console.WriteLine("\navaliação");
            double avaliacao = double.Parse(Console.ReadLine());

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Anime Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroSupers()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Cadastro de Supers");
            Thread.Sleep(500);
            Console.ResetColor();

            Console.WriteLine("\nnome");
            string nome = Console.ReadLine();

            Console.WriteLine("\napelido");
            string apelido = Console.ReadLine();

            Console.WriteLine("\ndata nascimento");
            string data = Console.ReadLine();

            Console.WriteLine("\naltura");
            double altura = double.Parse(Console.ReadLine());

            Console.WriteLine("\npeso");
            double peso = double.Parse(Console.ReadLine());

            Console.WriteLine("\ngênero");
            string genero = Console.ReadLine();

            Console.WriteLine("\ndescrição do traje");
            string traje = Console.ReadLine();

            Console.WriteLine("\nhabilidades");
            string habilidades = Console.ReadLine();

            Console.WriteLine("\npoderes");
            string poderes = Console.ReadLine();

            Console.WriteLine("\npontos fortes");
            string fortes = Console.ReadLine();

            Console.WriteLine("\nfraquezas");
            string fraquezas = Console.ReadLine();

            Console.WriteLine("\ninimigos");
            string inimigos = Console.ReadLine();

            Console.WriteLine("\nquantidade de aliados");
            int aliados = int.Parse(Console.ReadLine());

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Super Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroSeries()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Cadastro de Séries");
            Console.ResetColor();
            Console.WriteLine("\ntítulo");
            string titulo = Console.ReadLine();

            Console.WriteLine("\nquantidade de episódios");
            int qtd = int.Parse(Console.ReadLine());

            Console.WriteLine("\nquantidade de temporadas");
            int temporadas = int.Parse(Console.ReadLine());

            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());

            Console.WriteLine("\npersonagem principal");
            string personagem = Console.ReadLine();

            Console.WriteLine("\nvilão");
            string vilao = Console.ReadLine();

            Console.WriteLine("\ncategoria");
            string categoria = Console.ReadLine();

            Console.WriteLine("\nclassificação");
            string classificacao = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Série Cadastrada com sucesso!");
            Console.ResetColor();
        }
        static void cadastroVHS()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Cadastro de VHS");
            Console.ResetColor();
            Console.WriteLine("\ntítulo");
            string titulo = Console.ReadLine();

            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());

            Console.WriteLine("\ncategoria");
            string categoria = Console.ReadLine();

            Console.WriteLine("\nlivre ou emprestado (L/E)");
            string le = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("VHS Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroOficina()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Cadastro de Oficina");
            Console.ResetColor();
            Console.WriteLine("\nOrdem de serviço");
            string ordem = Console.ReadLine();

            Console.WriteLine("\npeças");
            string pecas = Console.ReadLine();

            Console.WriteLine("\nfuncionários");
            string funcionarios = Console.ReadLine();

            Console.WriteLine("\nhistórico de manutenção");
            string historico = Console.ReadLine();

            Console.WriteLine("\nvalor");
            double valor = double.Parse(Console.ReadLine());

            Console.WriteLine("\ndata de agendamento");
            string data = Console.ReadLine();

            Console.WriteLine("\nnome do cliente");
            string cliente = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Ordem de Serviço Cadastrada com sucesso!");
            Console.ResetColor();
        }
        static void cadastroLivros()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Cadastro de livros");
            Console.ResetColor();
            Console.WriteLine("\ntítulo");
            string titulo = Console.ReadLine();

            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());

            Console.WriteLine("\nclassificação");
            string classificacao = Console.ReadLine();

            Console.WriteLine("\nquantidade de páginas");
            int paginas = int.Parse(Console.ReadLine());

            Console.WriteLine("\ngênero");
            string genero = Console.ReadLine();

            Console.WriteLine("\nautor");
            string autor = Console.ReadLine();

            Console.WriteLine("\neditora");
            string editora = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Livro Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroCardapio()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Cadastro de Cardapio");
            Console.ResetColor();
            Console.WriteLine("\nnome");
            string nome = Console.ReadLine();

            Console.WriteLine("\npreço");
            double preco = double.Parse(Console.ReadLine());

            Console.WriteLine("\ningredientes");
            string ingredientes = Console.ReadLine();

            Console.WriteLine("\ndescrição");
            string descricao = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Item do Cardápio Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroJogos()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkBlue;
            Console.WriteLine("Cadastro de jogos");
            Console.ResetColor();
            Console.WriteLine("\nTítulo");
            string titulo = Console.ReadLine();

            Console.WriteLine("\nano");
            int ano = int.Parse(Console.ReadLine());

            Console.WriteLine("\npreço");
            double preco = double.Parse(Console.ReadLine());

            Console.WriteLine("\ndesenvolvedora");
            string dev = Console.ReadLine();

            Console.WriteLine("\navaliação");
            double avaliacao = double.Parse(Console.ReadLine());

            Console.WriteLine("\nclassificação");
            string classificacao = Console.ReadLine();

            Console.WriteLine("\nplataforma");
            string plataforma = Console.ReadLine();

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Jogo Cadastrado com sucesso!");
            Console.ResetColor();
        }
        static void cadastroMusicas()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine("Cadastro de Músicas");
            Console.ResetColor();
            Console.WriteLine("\ndata de criação");
            string data = Console.ReadLine();

            Console.WriteLine("\nnome da playlist");
            string nome = Console.ReadLine();

            Console.WriteLine("\nquantidade de músicas");
            int qtd = int.Parse(Console.ReadLine());

            Console.WriteLine("\ncadastro das músicas (lista)");
            string lista = Console.ReadLine();

            Console.WriteLine("\nartista mais ouvida");
            string artista = Console.ReadLine();

            Console.WriteLine("\nquantidade de música desse artista");
            int qtdArt = int.Parse(Console.ReadLine());

            Console.WriteLine("\npublica ou privada (P/V)");
            string pub = Console.ReadLine();

            Console.WriteLine("\nduração total em minutos");
            double dur = double.Parse(Console.ReadLine());

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Playlist Cadastrada com sucesso!");
            Console.ResetColor();
        }
    }
}