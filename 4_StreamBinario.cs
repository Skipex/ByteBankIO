using ByteBankIO;
using System.Text;

partial class Program
{
    static void EscritaBinaria()
    {
        using(var fs = new FileStream("contaCorrenteBinaria.txt", FileMode.Create))
        using(var escritor = new BinaryWriter(fs))
        {
            escritor.Write(456); // numero da agencia - int
            escritor.Write(78901); // número da conta - int
            escritor.Write(10000.50); // saldo - double
            escritor.Write("Ricardo"); // titular - string
        }
    }

    static void LeituraBinaria()
    {
        using(var fs = new FileStream("contaCorrenteBinaria.txt", FileMode.Open))
        using(var leitor = new BinaryReader(fs))
        {
            int agencia = leitor.ReadInt32();
            int conta = leitor.ReadInt32();
            double saldo = leitor.ReadDouble();
            string titular = leitor.ReadString();

            Console.WriteLine($"Agência: {agencia}");
            Console.WriteLine($"Conta: {conta}");
            Console.WriteLine($"Saldo: {saldo}");
            Console.WriteLine($"Titular: {titular}");
        }
    }
   
}