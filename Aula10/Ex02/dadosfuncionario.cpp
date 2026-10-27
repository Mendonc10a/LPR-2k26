#include <iostream>
#include <string>
using namespace std;

class Funcionario {
public:
    string nome;
    double salarioBruto;
    double imposto;

    double salarioLiquido() {
        if (salarioBruto <= 2000)
            imposto = salarioBruto * 0.10;
        else if (salarioBruto <= 3000)
            imposto = salarioBruto * 0.15;
        else
            imposto = salarioBruto * 0.20;

        return salarioBruto - imposto;
    }

    void mostrarDados() {
        cout << "Nome: " << nome << endl;
        cout << "Salario liquido: " << salarioLiquido() << endl;
    }

    double aumentarSalario(double porcentagem) {
        salarioBruto += salarioBruto * porcentagem / 100;
        return salarioBruto;
    }
};

int main() {
    Funcionario f;
    double porcentagem;

    cout << "Nome: ";
    cin >> f.nome;

    cout << "Salario bruto: ";
    cin >> f.salarioBruto;

    f.mostrarDados();

    cout << "Porcentagem de aumento: ";
    cin >> porcentagem;

    f.aumentarSalario(porcentagem);

    cout << "Dados atualizados:" << endl;
    f.mostrarDados();

    return 0;
}