// See https://aka.ms/new-console-template for more information


Console.WriteLine("Enter a calcul with +,-,*,/ :");
string calcul = Console.ReadLine();
for (int i = 0; i < calcul.Length; i++)
{
    if (calcul[i] == '+' || calcul[i] == '-' || calcul[i] == '*' || calcul[i] == '/')
    {
        string number1 = calcul.Substring(0, i);
        string number2 = calcul.Substring(i + 1);
        int chiffre1 =  int.Parse(number1);
        int chiffre2 = int.Parse(number2);
        switch (calcul[i])
        {
            case '+':
                Console.WriteLine(chiffre1 + chiffre2);
                break;
            case '-':
                Console.WriteLine(chiffre1 - chiffre2);
                break;
            case '*':
                Console.WriteLine(chiffre1 * chiffre2);
                break;
            case '/':
                if (chiffre2 == 0)
                {
                    Console.WriteLine("Erreur : division par zéro.");
                }
                else
                {
                    Console.WriteLine(chiffre1 / chiffre2);
                }
                break;
        }
        break;
    }
}
