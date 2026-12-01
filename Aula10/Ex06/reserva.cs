
using System;
using System.Collections.Generic;

class Cliente
{
    public string nome;
    public List<Reserva> reservas = new List<Reserva>();

    public void AdicionarReserva(Reserva reserva)
    {
        reservas.Add(reserva);
        reserva.cliente = this;
    }

    public void ListarReservas()
    {
        Console.WriteLine("Reservas de " + nome + ":");

        foreach (Reserva reserva in reservas)
        {
            Console.WriteLine("Reserva: " + reserva.descricao);
            Console.WriteLine("Data: " + reserva.data);
        }
    }
}

class Reserva
{
    public string descricao;
    public string data;
    public Cliente cliente;
}

class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente();
        cliente.nome = "João";

        Reserva reserva1 = new Reserva();
        reserva1.descricao = "Reserva de hotel";
        reserva1.data = "10/12/2026";

        Reserva reserva2 = new Reserva();
        reserva2.descricao = "Reserva de restaurante";
        reserva2.data = "15/12/2026";

        cliente.AdicionarReserva(reserva1);
        cliente.AdicionarReserva(reserva2);

        cliente.ListarReservas();
    }
}
