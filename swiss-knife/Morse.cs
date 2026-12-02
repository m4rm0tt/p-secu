namespace swiss_knife;

public class Morse
{
    private string? _answer; // Réponse de l'utilisateur
    private string? _result; // Résultat de la traduction

    private readonly Dictionary<string, string> _traductor = new Dictionary<string, string>()
    {
        {"A", ".-"},
        {"B", "-..."},
        {"C", "-.-."},
        {"D", "-.."},
        {"E", "."},
        {"F", "..-."},
        {"G", "--."},
        {"H", "...."},
        {"I", ".."},
        {"J", ".---"},
        {"K", "-.-"},
        {"L", ".-.."},
        {"M", "--"},
        {"N", "-."},
        {"O", "---"},
        {"P", ".--."},
        {"Q", "--.-"},
        {"R", ".-."},
        {"S", "..."},
        {"T", "-"},
        {"U", "..-"},
        {"V", "...-"},
        {"W", ".--"},
        {"X", "-..-"},
        {"Y", "-.--"},
        {"Z", "--.."},
        {" ", "/"},
        {"1", ".----"},
        {"2", "..---"},
        {"3", "...--"},
        {"4", "....-"},
        {"5", "....."},
        {"6", "-...."},
        {"7", "--..."},
        {"8", "---.."},
        {"9", "----."}
        
    }; // Dictionnaire contenant les association entres les lettres, les chiffres et le code morse

    /// <summary>
    /// Lance le convertisseur morse.
    /// </summary>
    public void Execute()
    {
        _answer = ShowMenu();

        if (_answer is not null)
        {
            _result = TranslateToMorse(_answer);
        }

        if (_result is not null)
        {
            ShowResult(_result);
        }
    }
    
    /// <summary>
    /// Affiche le menu du tools de morse et récupère le texte à traduire de l'utilisateur
    /// </summary>
    /// <returns>Texte à traduire en Morse</returns>
    public string? ShowMenu()
    {
        Console.Clear();
        
        Console.Write("Entrez le texte que vous voulez traduire : ");
        
         string? answer = Console.ReadLine();

         if (answer is not null)
         {
             answer = answer.ToUpper();
         }

        return answer;
    }

    /// <summary>
    /// Traduis un texte en morse
    /// </summary>
    /// <returns>Texte traduis en morse</returns>
    public string? TranslateToMorse(string text)
    {
        string result = "";

        foreach (var letter in text)
        {
            result += _traductor[letter.ToString()] + " ";
        }

        return result;
    }

    /// <summary>
    /// Affiche le résultat de la traduction
    /// </summary>
    /// <param name="result">Résultat de la traduction</param>
    public void ShowResult(string result)
    {
        Console.Clear();
        
        for (int i = 0; i < 3; i++)
        {
            Console.Clear();
            
            Console.WriteLine("Traduction de votre texte en cours.");
            Thread.Sleep(200);
            
            Console.Clear();
            
            Console.WriteLine("Traduction de votre texte en cours..");
            Thread.Sleep(200);
            
            Console.Clear();
            
            Console.WriteLine("Traduction de votre texte en cours...");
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
        
        Thread.Sleep(300);
        
        Console.Clear();
        
        Console.WriteLine($"\nTraduction : {result} ");
    }
}