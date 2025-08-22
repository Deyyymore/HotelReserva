namespace HotelReserva.Models;

public class Reserva
{
    public int Id { get; }
    public Suite Suite { get; private set; }
    public List<Pessoa> Hospedes { get; } = new();
    public int DiasReservados { get; private set; }

    private static int _sequencia = 1;

    public Reserva(Suite suite, int diasReservados)
    {
        if (diasReservados <= 0)
            throw new ArgumentException("Dias reservados deve ser > 0.");

        Id = _sequencia++;
        Suite = suite ?? throw new ArgumentNullException(nameof(suite));
        DiasReservados = diasReservados;
    }

    public void AlterarDias(int dias)
    {
        if (dias <= 0) throw new ArgumentException("Dias reservados deve ser > 0.");
        DiasReservados = dias;
    }

    public void CadastrarHospedes(IEnumerable<Pessoa> hospedes)
    {
        var lista = hospedes.ToList();
        if (lista.Count == 0) throw new ArgumentException("Informe ao menos 1 hóspede.");

        if (lista.Count > Suite.Capacidade)
            throw new InvalidOperationException("Número de hóspedes maior que a capacidade da suíte.");

        Hospedes.Clear();
        Hospedes.AddRange(lista);
    }

    public void AdicionarHospede(Pessoa p)
    {
        if (Hospedes.Count >= Suite.Capacidade)
            throw new InvalidOperationException("Capacidade da suíte atingida.");
        Hospedes.Add(p);
    }

    public int ObterQuantidadeHospedes() => Hospedes.Count;

    public decimal CalcularValorReserva()
    {
        decimal total = DiasReservados * Suite.ValorDiaria;
        if (DiasReservados > 10)
            total *= 0.90m; // desconto 10%
        return total;
    }

    public override string ToString()
        => $"Reserva #{Id} | Suíte: {Suite.Tipo} (#{Suite.Id}) | Dias: {DiasReservados} | Hóspedes: {Hospedes.Count} | Total: R${CalcularValorReserva():F2}";
}
