using ByteBankIO;
using System.Text;
partial class Program
{
    static void LerArquivoComStreamReader()
    {
        string enderecoDoArquivo = "contas.txt";

        using var fluxoDoArquivo = new FileStream(enderecoDoArquivo, FileMode.Open);
        var leitor = new StreamReader(fluxoDoArquivo);

        //Para mostrar a linha
        //string linha = leitor.ReadLine();
        //Console.WriteLine(linha);

        //Para mostrar o arquivo todo
        //string arquivoTodo = leitor.ReadToEnd();
        //Console.WriteLine(arquivoTodo);

        //traz o primeiro byte do arquivo
        //int numero = leitor.Read();

        //Vai lendo o arquivo linha a linha até que encontre o final do arquivo
        while (!leitor.EndOfStream)
        {
            string linha = leitor.ReadLine();
            ContaCorrente conta = ConverterStringParaContaCorrente(linha);

            string msg = $"Titular: {conta.Titular.Nome}, Agência: {conta.Agencia}, Conta: {conta.Numero}, Saldo: R$ {conta.Saldo}";
            Console.WriteLine(msg);

        }
    }

    static ContaCorrente ConverterStringParaContaCorrente(string linha)
    {
        //Modelo de dados: '1234 56789 1000.50 Rodrigo' 
        //Agência, conta, saldo, titular
        string[] campos = linha.Split(",");

        int agencia = int.Parse(campos[0]);
        int numero = int.Parse(campos[1]);
        double saldo = double.Parse(campos[2], System.Globalization.CultureInfo.InvariantCulture);
        //ou double saldo = double.Parse(campos[2].Replace(".", ",")); se o sistema usar vírgula como separador decimal
        string titular = campos[3];

        ContaCorrente conta = new ContaCorrente(agencia, numero);
        conta.Depositar(saldo);
        conta.Titular = new Cliente();
        conta.Titular.Nome = titular;
        return conta;
    }    
}