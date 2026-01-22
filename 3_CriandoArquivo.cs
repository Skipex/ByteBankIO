using ByteBankIO;
using System.Text;

partial class Program
{
    static void CriarArquivo()
    {
        string enderecoArquivoNovo = "contasNovas.txt";
        Encoding encoding = Encoding.UTF8;

        using( FileStream fluxoDoArquivo = new FileStream(enderecoArquivoNovo, FileMode.Create))
        {
            string contaComoString = "456,78901,10000.50,Ricardo";
            byte[] bytes = encoding.GetBytes(contaComoString);
            fluxoDoArquivo.Write(bytes, 0, bytes.Length);
        }
    }

    static void CriarArquivoComWriter()
    {
        string enderecoDoArquivoNovo = "contasExportadas.csv";

        using(FileStream fluxoDoArquivo = new FileStream(enderecoDoArquivoNovo, FileMode.Create))
        using (var escritor = new StreamWriter(fluxoDoArquivo, Encoding.UTF8))
        {
            escritor.Write("123,45678,10000.50,Gustavo");
        }
        
    }

    static void EscreverBufferNoArquivo()
    {
        string enderecoArquivoLog = "log.txt";

        using (var fluxoDoArquivo = new FileStream(enderecoArquivoLog, FileMode.Create))
        using (var escritor = new StreamWriter(fluxoDoArquivo))
        {
            for (int i = 0; i < 100000; i++)
            {
                escritor.WriteLine($"Linha {i}");
                escritor.Flush();
                Console.WriteLine($"Linha {i} foi escrita no arquivo.");
                Console.ReadLine();
            }
        }
    }

}