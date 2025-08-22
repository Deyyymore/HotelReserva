using HotelReserva.Models;

namespace HotelReserva;

class Program
{
    // "banco" em memória
    private static readonly List<Suite> _suites = new();
    private static readonly List<Reserva> _reservas = new();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.Clear();
            Titulo("SISTEMA DE HOSPEDAGEM - HOTEL RESERVA");
            Console.WriteLine("1) Cadastrar suíte");
            Console.WriteLine("2) Listar suítes");
            Console.WriteLine("3) Criar reserva");
            Console.WriteLine("4) Listar reservas");
            Console.WriteLine("5) Detalhar uma reserva");
            Console.WriteLine("6) Adicionar hóspede a uma reserva");
            Console.WriteLine("7) Cadastrar todos os hóspedes de uma vez");
            Console.WriteLine("8) Alterar dias de uma reserva");
            Console.WriteLine("0) Sair");
            Console.Write("\nEscolha: ");

            var opc = Console.ReadLine();
            try
            {
                switch (opc)
                {
                    case "1": CadastrarSuite(); break;
                    case "2": ListarSuites(); break;
                    case "3": CriarReserva(); break;
                    case "4": ListarReservas(); break;
                    case "5": DetalharReserva(); break;
                    case "6": AdicionarHospede(); break;
                    case "7": CadastrarHospedesDeUmaVez(); break;
                    case "8": AlterarDiasReserva(); break;
                    case "0": return;
                    default: Msg("Opção inválida."); break;
                }
            }
            catch (Exception ex)
            {
                Msg($"Erro: {ex.Message}");
            }
        }
    }

    // --------- Menus ---------

    static void CadastrarSuite()
    {
        Titulo("CADASTRAR SUÍTE");
        string tipo = LerTexto("Tipo da suíte (Ex.: Standard, Luxo): ");
        int capacidade = LerInt("Capacidade (nº de hóspedes): ");
        decimal diaria = LerDecimal("Valor da diária (R$): ");

        var s = new Suite(tipo, capacidade, diaria);
        _suites.Add(s);

        Msg($"Suíte cadastrada: {s}");
    }

    static void ListarSuites()
    {
        Titulo("LISTA DE SUÍTES");
        if (_suites.Count == 0) { Msg("Nenhuma suíte cadastrada."); return; }
        _suites.ForEach(s => Console.WriteLine(s));
        Pausa();
    }

    static void CriarReserva()
    {
        Titulo("CRIAR RESERVA");
        if (_suites.Count == 0) { Msg("Cadastre ao menos 1 suíte antes."); return; }

        ListarSuitesSimples();
        int idSuite = LerInt("\nInforme o ID da suíte: ");
        var suite = _suites.FirstOrDefault(s => s.Id == idSuite)
                    ?? throw new Exception("Suíte não encontrada.");

        int dias = LerInt("Dias reservados: ");

        var r = new Reserva(suite, dias);
        _reservas.Add(r);

        Msg($"Reserva criada: {r}");
    }

    static void ListarReservas()
    {
        Titulo("LISTA DE RESERVAS");
        if (_reservas.Count == 0) { Msg("Nenhuma reserva criada."); return; }
        _reservas.ForEach(r => Console.WriteLine(r));
        Pausa();
    }

    static void DetalharReserva()
    {
        Titulo("DETALHAR RESERVA");
        var r = SelecionarReserva();
        Console.WriteLine(r);
        Console.WriteLine($"\nHóspedes ({r.ObterQuantidadeHospedes()}/{r.Suite.Capacidade}):");
        if (r.Hospedes.Count == 0) Console.WriteLine("- (vazio)");
        else r.Hospedes.ForEach(h => Console.WriteLine($"- {h}"));
        Pausa();
    }

    static void AdicionarHospede()
    {
        Titulo("ADICIONAR HÓSPEDE");
        var r = SelecionarReserva();

        string nome = LerTexto("Nome do hóspede: ");
        int idade = LerInt("Idade: ");
        r.AdicionarHospede(new Pessoa(nome, idade));

        Msg("Hóspede adicionado com sucesso!");
    }

    static void CadastrarHospedesDeUmaVez()
    {
        Titulo("CADASTRAR HÓSPEDES (LOTE)");
        var r = SelecionarReserva();

        int qtd = LerInt($"Quantos hóspedes? (capacidade {r.Suite.Capacidade}): ");
        var lista = new List<Pessoa>();
        for (int i = 1; i <= qtd; i++)
        {
            Console.WriteLine($"\nHóspede #{i}");
            string nome = LerTexto("Nome: ");
            int idade = LerInt("Idade: ");
            lista.Add(new Pessoa(nome, idade));
        }

        r.CadastrarHospedes(lista);
        Msg("Hóspedes cadastrados com sucesso!");
    }

    static void AlterarDiasReserva()
    {
        Titulo("ALTERAR DIAS DA RESERVA");
        var r = SelecionarReserva();
        int dias = LerInt("Novo nº de dias: ");
        r.AlterarDias(dias);
        Msg($"Dias alterados. Total atualizado: R${r.CalcularValorReserva():F2}");
    }

    // --------- Helpers ---------

    static Reserva SelecionarReserva()
    {
        if (_reservas.Count == 0) throw new Exception("Nenhuma reserva criada.");
        ListarReservasSimples();
        int id = LerInt("\nInforme o ID da reserva: ");
        return _reservas.FirstOrDefault(r => r.Id == id)
               ?? throw new Exception("Reserva não encontrada.");
    }

    static void ListarSuitesSimples()
    {
        Console.WriteLine("\nSuítes disponíveis:");
        _suites.ForEach(s => Console.WriteLine(s));
    }

    static void ListarReservasSimples()
    {
        Console.WriteLine("\nReservas:");
        _reservas.ForEach(r =>
            Console.WriteLine($"#{r.Id} | Suíte #{r.Suite.Id} - {r.Suite.Tipo} | Dias: {r.DiasReservados} | Hóspedes: {r.Hospedes.Count} | Total: R${r.CalcularValorReserva():F2}")
        );
    }

    static string LerTexto(string label)
    {
        Console.Write(label);
        var t = Console.ReadLine();
        return string.IsNullOrWhiteSpace(t) ? "" : t.Trim();
    }

    static int LerInt(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (int.TryParse(Console.ReadLine(), out var v) && v >= 0) return v;
            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }

    static decimal LerDecimal(string label)
    {
        while (true)
        {
            Console.Write(label);
            if (decimal.TryParse(Console.ReadLine(), out var v) && v >= 0) return v;
            Console.WriteLine("Valor inválido. Tente novamente.");
        }
    }

    static void Titulo(string t)
    {
        Console.WriteLine(new string('=', t.Length));
        Console.WriteLine(t);
        Console.WriteLine(new string('=', t.Length));
    }

    static void Msg(string texto)
    {
        Console.WriteLine($"\n{texto}");
        Pausa();
    }

    static void Pausa()
    {
        Console.WriteLine("\n(Pressione qualquer tecla para continuar...)");
        Console.ReadKey(true);
    }
}
