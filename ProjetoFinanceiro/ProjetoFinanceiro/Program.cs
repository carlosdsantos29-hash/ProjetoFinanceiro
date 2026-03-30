using ProjetoFinanceiro;

internal class Program
{
    private static void Main(string[] args)
    {

        Cliente cliente = new Cliente();
        cliente.Nome = "João";
        cliente.EstadoUF = "SE";

        ContaBancaria contaBancaria = new ContaBancaria(100000m) { Titular = cliente };
        AnalisadorCredito analisadorCred = new AnalisadorCredito();
        int score  = analisadorCred.Calcular(contaBancaria);


        Console.WriteLine($"Nome do Cliente: {cliente.Nome}");
        Console.WriteLine($"Saldo do Cliente: R${contaBancaria.Saldo:F2}");
        Console.WriteLine($"Localidade: {cliente.EstadoUF}");
        Console.WriteLine($"Score: {score}");
    }
}