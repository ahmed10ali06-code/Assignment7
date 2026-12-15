namespace Assignment7;

internal class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }

    #region Theoretical Questions
    #region Q1
    //A)Method Overloading: write the same method with the same name and the same usage but the parametars are different in the typr or the number
    //Method Overriding: use the same method in a different classes by inhertins 
    //using the same method in a different classes by inheriting
    //----------------------------------------
    //B) Static Binding: resolve in copmile time, the compiler preform it, decided by reference type, the keyword is "new" or nothing, faster , we use it with method overloading,method hiding,static method, non-virual method
    //Dynamic Binding: resolve in run time, the CLR preform it, decided by the object, the keyword is "visual", slighly slower, we use it with method overriding

    #endregion
    #region Q2
    //A) when use sealed on class it will prevent other class it inherite it 
    //B) sealed class prevent other class from inheriting this calss
    //sealed method prevent furthur overriding, the child won't be able to override this method
    //C)no, sealed method can't be overriden because the keyword "sealed" prevent other to override it

    #endregion
    #endregion
}
