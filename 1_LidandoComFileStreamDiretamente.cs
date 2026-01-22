using ByteBankIO;
using System.Text;

partial class Program
{
    static void LidandoComFileStreamDiretamente()
    {
        Console.Clear();
        string caminhoArquivo = "contas.txt";

        using (var fluxoDoArquivo = new FileStream(caminhoArquivo, FileMode.Open))
        {
            int numeroDeByteLidos = -1;        
            byte[] buffer = new byte[1024];

            while(numeroDeByteLidos != 0)
            {
                numeroDeByteLidos = fluxoDoArquivo.Read(buffer, 0, 1024);
                EscreverBuffer(buffer, numeroDeByteLidos);
            }

            fluxoDoArquivo.Close();
        }
    }

    public static void EscreverBuffer(byte[] buffer, int bytesLidos)
    {
        UTF8Encoding utf8 = new UTF8Encoding();
        string texto = utf8.GetString(buffer, 0, bytesLidos);
        Console.Write(texto);
    }
}