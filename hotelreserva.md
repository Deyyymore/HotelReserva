# HotelReserva (Console • .NET 8)

Sistema de hospedagem em console para gestão simples de **suítes**, **hóspedes** e **reservas**.

- **POO completa** com `Pessoa`, `Suite` e `Reserva`
- **Menu interativo**: cadastra suítes, cria reservas, adiciona hóspedes, lista e detalha
- **Regra de negócio**: desconto de **10%** para reservas com **mais de 10 dias**
- **Validações**: capacidade da suíte, valores positivos, entradas numéricas

## Pré-requisitos

- [.NET SDK 8+](https://dotnet.microsoft.com/download)
- VS Code ou terminal

## Como rodar

```bash
git clone https://github.com/Deyyymore/HotelReserva.git
cd HotelReserva
dotnet run
```

Uso (menu)

Cadastrar suíte – define tipo (Standard/Luxo), capacidade e diária

Listar suítes – visualiza as suítes cadastradas

Criar reserva – seleciona a suíte por ID e informa a quantidade de dias

Listar reservas – mostra reservas resumidas e valor total

Detalhar uma reserva – mostra hóspedes da reserva e total calculado

Adicionar hóspede a uma reserva – adiciona um por vez (até a capacidade)

Cadastrar hóspedes (lote) – informa todos os hóspedes de uma vez

Alterar dias da reserva – atualiza os dias (recalcula o total)

O desconto de 10% é aplicado automaticamente se DiasReservados > 10.

Exemplo rápido

Suíte Luxo (capacidade 2, diária R$200)

Reserva de 12 dias → 12 * 200 = R$ 2400, com desconto 10% → R$ 2160

Estrutura
```
HotelReserva/
├── Program.cs
└── Models/
    ├── Pessoa.cs
    ├── Suite.cs
    └── Reserva.cs
    hotelreserva.md
```
