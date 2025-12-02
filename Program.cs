namespace _23._11._2025DZ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //19
            string text = "ababaabababa";
            string pattern = "aba";
            int count = 0;
            for (int i = 0; i <= text.Length - pattern.Length; i++)
            {
                if (text.Substring(i, pattern.Length) == pattern)
                    count++;
            }
            Console.WriteLine("Количество вхождений 'aba': " + count);
            //20
            string text2 = "  This   is  a   test string.  ";
            string trimmed = text2.Trim();
            string result = "";
            bool lastWasSpace = false;

            for (int i = 0; i < trimmed.Length; i++)
            {
                if (trimmed[i] != ' ')
                {
                    result += trimmed[i];
                    lastWasSpace = false;
                }
                else if (!lastWasSpace)
                {
                    result += ' ';
                    lastWasSpace = true;
                }
            }
            Console.WriteLine(result);
            //21
            string text3 = "apple;orange,banana|grape";
            string separators = ";,|";
            string word = "";
            for (int i = 0; i < text3.Length; i++)
            {
                if (separators.IndexOf(text3[i]) == -1)
                {
                    word += text3[i];
                }
                else
                {
                    if (word != "")
                    {
                        Console.WriteLine(word);
                        word = "";
                    }
                }
            }
            if (word != "")
                Console.WriteLine(word);
            //22
            string text4 = "abc12345def6789";
            int maxCount = 0;
            int currentCount = 0;

            for (int i = 0; i < text4.Length; i++)
            {
                if (text4[i] >= '0' && text4[i] <= '9')
                {
                    currentCount++;
                    if (currentCount > maxCount)
                        maxCount = currentCount;
                }
                else
                {
                    currentCount = 0;
                }
            }
            Console.WriteLine("Максимальное количество подряд идущих цифр: " + maxCount);
            //23
            string text5 = "a1b2c3";
            int sum = 0;

            for (int i = 0; i < text5.Length; i++)
            {
                if (text5[i] >= '0' && text5[i] <= '9')
                    sum += text5[i] - '0';
            }
            Console.WriteLine("Сумма цифр: " + sum);
            //24
            string text6 = "abc 123 def 45 6ghi";
            int totalSum = 0;
            string number = "";
            for (int i = 0; i < text6.Length; i++)
            {
                if (text6[i] >= '0' && text6[i] <= '9')
                {
                    number += text6[i]; 
                }
                else
                {
                    if (number != "")
                    {
                        Console.WriteLine("Слово из цифр: " + number);
                        totalSum += int.Parse(number);
                        number = "";
                    }
                }
            }
            if (number != "")
            {
                Console.WriteLine("Слово из цифр: " + number);
                totalSum += int.Parse(number);
            }
            Console.WriteLine("Сумма чисел: " + totalSum);
            Console.ReadKey();
        }
    }
}
