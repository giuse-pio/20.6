namespace _20._6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter the path to the file containing the grades:");
            string inputFile = "";
            while (string.IsNullOrEmpty(inputFile))
            {
                inputFile=Console.ReadLine();
                if (!File.Exists(inputFile)) {
                    Console.WriteLine("File not found");
                    inputFile = "";
                }
            }
            var file=new StreamReader(inputFile);
            int count = 0;
            float somma = 0;
            float media = 0;
            List<float> numeriMemorizzati = new List<float>();

            while(!file.EndOfStream)
            {
                string line = file.ReadLine();
                if(!float.TryParse(line, out float numero))
                {
                    Console.WriteLine("valore errato\n");
                }
                else
                {
                    numeriMemorizzati.Add(numero);
                    somma += numero;
                    count++;
                }
            }
            media= somma / count;
            Console.WriteLine($"the average grade id: {media}");


            foreach(var n in numeriMemorizzati)
            {
                if(n>media)
                {
                    Console.WriteLine($"i voti superiori alla media sono: {n}\n");
                }
            }
            file.Close();
        }
    }
}
