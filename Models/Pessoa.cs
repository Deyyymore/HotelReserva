namespace HotelReserva.Models;

public class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }

    public Pessoa(string nome, int idade)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("Nome do hóspede é obrigatório.");

        if (idade < 0) throw new ArgumentException("Idade inválida.");

        Nome = nome;
        Idade = idade;
    }

    public override string ToString() => $"{Nome} ({Idade} anos)";
}
