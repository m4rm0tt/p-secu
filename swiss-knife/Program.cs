namespace swiss_knife;

class Program
{
    private static Morse? _morse;

    private static int? _answer;
    private static bool _valid;
    
    static void Main(string[] args)
    {
        _morse = new Morse();
        _valid = false;
        
        Console.WriteLine("Hello, World!");

        

        while (!_valid)
        {
            _answer = ShowMenu();
            
            switch(_answer)
            {
                case 1:
                    _valid = true;
                    
                    _morse.Execute();
                    break;
                
                case 2:
                    _valid = true;
                    
                    Console.Clear();
                    Console.WriteLine("WIP");
                    Thread.Sleep(300);
                    break;
                
                case 3:
                    _valid = true;
                    
                    Console.Clear();
                    Console.WriteLine("WIP");
                    Thread.Sleep(300);
                    break;
                case 4:
                    _valid = true;
                    
                    Environment.Exit(0);
                    break;
                
                default:
                    _valid = false;
                    
                    Console.Clear();
                    Console.WriteLine("Choix invalide, veuillez presser une touche pour recommencer.");
                    Console.ReadKey();
                    
                    break;
            }
        }
        
        
    }

    /// <summary>
    /// Affiche le menu et récolte la réponse de l'utilisateur
    /// </summary>
    /// <returns>La réponse de l'utilisateur</returns>
    static int ShowMenu()
    {
        int answer;
        
        Console.Clear();
        
        Console.Write("Liste des outils disponible : \n" +
                      "\n" +
                      "1. Morse\n" +
                      "2. Convertisseur (WIP)\n" +
                      "3. Stéganographie (WIP)\n" +
                      "4. Quitter\n");
        
        string? input = Console.ReadLine();

        if (input is not null)
        {
            if (int.TryParse(input, out int a))
            {
                answer = a;
                
                for (int i = 0; i < 3; i++)
                {
                    Console.Clear();
            
                    Console.WriteLine("Chargement de l'outil en cours.");
                    Thread.Sleep(200);
            
                    Console.Clear();
            
                    Console.WriteLine("Chargement de l'outil en cours..");
                    Thread.Sleep(200);
            
                    Console.Clear();
            
                    Console.WriteLine("Chargement de l'outil en cours...");
                    Thread.Sleep(200);
                }

                Console.WriteLine("3");
                Thread.Sleep(1000);
        
                Console.WriteLine("2");
                Thread.Sleep(1000);
        
        
                Console.Write("1");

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