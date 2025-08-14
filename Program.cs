namespace AD03
{

    //class 
    //interface
    //enum
    //struct
    // delegate

    public delegate int StringFuncDelegate(string s);
    //New delegate (class ) : ref (pointer ) can refer to function or more (pointer)

    internal class Program
    {

        public static void PrintArray<T>(T[] values)
        {
            Console.WriteLine();
            foreach (T item in values)
            {
                Console.WriteLine($"{item}");
            }
            Console.WriteLine();

        }

        static void Main(string[] args)
        {

            //delegate : C# feature

            //C# pure oop 

            // functional programming

            //Event-Driven programming 


            //Java : pure oop 
            //DP : 

            // StringFuncDelegate x ;
            // x = StringFunctions.GetCountOfUpperCaseChars;
            //int count = x.Invoke("Hello World");
            // Console.WriteLine(count);

            //StringFuncDelegate x = StringFunctions.GetCountOfUpperCaseChars;

            //int[] numbers = { 9, 8, 7, 6, 3, 2, 1, 5, 7, 2 };

            //PrintArray(numbers);

            //SortingAlgorithms.BubbleSortAscending(numbers);

            //PrintArray(numbers);



            //string[] Names = { "ahmed ", "ali", "mariam", "mahmoud", "amr", "mona", "khaled" };
        }
    }
}
