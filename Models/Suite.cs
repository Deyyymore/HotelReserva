namespace HotelReserva.Models;

public class Suite
{
    public int Id { get; }
    public string Tipo { get; set; }
    public int Capacidade { get; set; }
    public decimal ValorDiaria { get; set; }

    private static int _sequencia = 1;

    public Suite(string tipo, int capacidade, decimal valorDiaria)
    {
        if (string.IsNullOrWhiteSpace(tipo))
            throw new ArgumentException("Tipo é obrigatório.");
        if (capacidade <= 0)
            throw new ArgumentException("Capacidade deve ser > 0.");
        if (valorDiaria <= 0)
            throw new ArgumentException("Valor da diária deve ser > 0.");

        Id = _sequencia++;
        Tipo = tipo;
        Capacidade = capacidade;
        ValorDiaria = valorDiaria;
    }

    public override string ToString()
        => $"#{Id} - {Tipo} | Capacidade: {Capacidade} | Diária: R${ValorDiaria:F2}";
}
