
using System;

class Personagem
{
    public string nome;
    public int vida;
    public int nivel;
    public Arma arma;

    public void Atacar(Inimigo inimigo)
    {
        inimigo.ReceberDano(arma.dano);
        Console.WriteLine(nome + " atacou " + inimigo.nome);
    }

    public void Curar()
    {
        vida += 20;
        Console.WriteLine(nome + " recuperou vida.");
    }
}

class Arma
{
    public string nome;
    public int dano;
    public string tipo;

    public void Melhorar()
    {
        dano += 10;
    }
}

class Inimigo
{
    public string nome;
    public int vida;
    public int dano;

    public void Atacar(Personagem personagem)
    {
        personagem.vida -= dano;
        Console.WriteLine(nome + " atacou " + personagem.nome);
    }

    public void ReceberDano(int valor)
    {
        vida -= valor;

        if (vida < 0)
            vida = 0;
    }
}

class Program
{
    static void Main()
    {
        Arma espada = new Arma();
        espada.nome = "Espada";
        espada.dano = 30;
        espada.tipo = "Corpo a corpo";

        Personagem jogador = new Personagem();
        jogador.nome = "Herói";
        jogador.vida = 100;
        jogador.nivel = 1;
        jogador.arma = espada;

        Inimigo inimigo = new Inimigo();
        inimigo.nome = "Dragão";
        inimigo.vida = 80;
        inimigo.dano = 15;

        jogador.Atacar(inimigo);

        Console.WriteLine("Vida do inimigo: " + inimigo.vida);

        inimigo.Atacar(jogador);

        Console.WriteLine("Vida do personagem: " + jogador.vida);

        jogador.Curar();

        Console.WriteLine("Vida após cura: " + jogador.vida);
    }
}
