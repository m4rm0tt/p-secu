namespace swiss_knife;

public class Converter
{
    public void Execute()
    {
        Console.Clear();
        Console.WriteLine("Hello World !");
    }
    
    /// <summary>
    /// Affiche le menu et récolte la réponse de l'utilisateur
    /// </summary>
    /// <returns>La réponse de l'utilisateur</returns>
    static int ShowMenu()
    {
        int answer;
        
        Console.Clear();
        
        Console.Write("Liste des convertisseurs disponible : \n" +
                      "\n" +
                      "1. Décimal > Binaire\n" +
                      "2. Binaire > Décimal\n" +
                      "3. Binaire > Octal\n" +
                      "4. Octal > Binaire\n" +
                      "5. Décimal > Octal\n" +
                      "6. Octal > Décimal");
        
        string? input = Console.ReadLine();

        if (input is not null)
        {
            if (int.TryParse(input, out int a))
            {
                answer = a;
                
                for (int i = 0; i < 3; i++)
                {
                    Console.Clear();
            
                    Console.WriteLine("Chargement du convertisseur en cours.");
                    Thread.Sleep(200);
            
                    Console.Clear();
            
                    Console.WriteLine("Chargement du convertisseur en cours..");
                    Thread.Sleep(200);
            
                    Console.Clear();
            
                    Console.WriteLine("Chargement du convertisseur en cours...");
                    Thread.Sleep(200);
                    
                    
                }
                
                Console.Clear();

                for (int i = 0; i < 3; i++)
                {
                    
                    Thread.Sleep(300);
            
                    Console.Write(".");
                }
            }
            else
            {
                Console.Clear();
                
                Console.WriteLine("Choix invalide, veuillez recommencer.");
                Thread.Sleep(200);
                
                Console.WriteLine("Choix invalide, veuillez recommencer..");
                Thread.Sleep(200);
                
                Console.WriteLine("Choix invalide, veuillez recommencer..");
                Thread.Sleep(200);

                return ShowMenu();
            }
            
            return answer;
        }
        else
        {
            return ShowMenu();
        }
    }
}