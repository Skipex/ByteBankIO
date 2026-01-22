using ByteBankIO;
using System.Text;

partial class Program
{
    static void Main(string[] args)
    {
        Console.Clear();

        //CriarArquivoComWriter();
        //EscreverBufferNoArquivo();

        EscritaBinaria();
        LeituraBinaria();

        Console.WriteLine("Tecle enter para finalizar...");

        
        Console.ReadLine();    
    }
   
}