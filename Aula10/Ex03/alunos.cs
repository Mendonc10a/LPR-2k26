using System;

class Aluno
{
    public int matricula;
    public string nome;
    public double nota1;
    public double nota2;
    public double notaTrabalho;

    public double calcMedia()
    {
        return ((nota1*2.5) + (nota2*2.5) + (notaTrabalho*2)) / 3;
        //Nota1 --> prova vale 15
        //Nota2 --> prova vale 15
        //NotaTrabalho --> trabalho vale 12,5
    }

    public string calcFinal()
    {
        double media = calcMedia();
        if (media >= 6)
        {
            return "Aprovado"; // Aprovado
        }
        else
        {
            return "Reprovado"; // Nota necessária para aprovação
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Aluno aluno = new Aluno();
        Console.WriteLine("Digite a matrícula do aluno:");
        aluno.matricula = int.Parse(Console.ReadLine());
        Console.WriteLine("Digite o nome do aluno:");
        aluno.nome = Console.ReadLine();
        Console.WriteLine("Digite a nota da primeira prova:");
        aluno.nota1 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a nota da segunda prova:");
        aluno.nota2 = double.Parse(Console.ReadLine());
        Console.WriteLine("Digite a nota do trabalho:");
        aluno.notaTrabalho = double.Parse(Console.ReadLine());
        Console.WriteLine("Média: " + aluno.calcMedia());
        Console.WriteLine("Situação: " + aluno.calcFinal());
    }
}