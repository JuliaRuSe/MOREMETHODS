
using System;

class CreateAccount
{
    public static void TestWithdraw(BankAccount acc)
    {
        Console.Write("Enter amount to withdraw: ");
        decimal amount =
        decimal.Parse(Console.ReadLine());
        if (!acc.Withdraw(amount))
        {
            Console.WriteLine("Insufficient funds.");
        }
    }
    public static void TestDeposit(BankAccount acc)
    {
        Console.Write("Enter amount to deposit: ");
        decimal amount = decimal.Parse(Console.ReadLine());
        acc.Deposit(amount);
    }
    static void Main() 
    {
        //BankAccount berts = NewBankAccount();
        //Write(berts);
        //TestDeposit(berts);
        //Write(berts);
        //TestWithdraw(berts);
        //Write(berts);

        //BankAccount freds = NewBankAccount();
        //Write(freds);
        //TestDeposit(freds);
        //Write(freds);
        //TestWithdraw(freds);
        //Write(freds);

        ///
        Console.WriteLine("Треугольник равносторонний да (1)/ нет (0)? :");
        int ans = int.Parse(Console.ReadLine());
        
        if (ans == 0)
        {
            Console.Write("Enter the a : ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Enter the b : ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Enter the c : ");
            double c = double.Parse(Console.ReadLine());

            Triangle createdTr = new Triangle(a, b, c);

            WriteTriangle(createdTr);
            double p = createdTr.Perimetr();
            double s = createdTr.Square();
            bool r = createdTr.TrueTriangle();
            Console.WriteLine("Периметр = {0}, Площадь = {1}, Треугольник существует = {2}", p, s, r);
        }
        else
        {
            Console.Write("Enter the a : ");
            double a = double.Parse(Console.ReadLine());

            Triangle createdTr = new Triangle(a);

            WriteTriangle(createdTr);
            double p = createdTr.Perimetr();
            double s = createdTr.Square();
            bool r = createdTr.TrueTriangle();
            Console.WriteLine("Периметр = {0}, Площадь = {1}, Треугольник существует = {2}", p, s, r);
        }
    }
    
    static BankAccount NewBankAccount()
    {       
        BankAccount created = new BankAccount();
        
        Console.Write("Enter the account balance! : ");
        decimal balance = decimal.Parse(Console.ReadLine());
        
        created.Populate(balance);
        
        return created;
    }
    
    static void Write(BankAccount acc)
    {
        Console.WriteLine("Account number is {0}",  acc.Number());
        Console.WriteLine("Account balance is {0}", acc.Balance());
        Console.WriteLine("Account type is {0}", acc.Type());
    }
    /////
    //static Triangle NewTriangle()
    //{
        

    //    Console.Write("Enter the a : ");
    //    double a = double.Parse(Console.ReadLine());

    //    Console.Write("Enter the b : ");
    //    double b = double.Parse(Console.ReadLine());

    //    Console.Write("Enter the c : ");
    //    double c = double.Parse(Console.ReadLine());

    //    Triangle createdTr = new Triangle(a, b, c);

        
    //    return createdTr;
    //}
    static void WriteTriangle(Triangle tri)
    {
        Console.WriteLine("a is {0}", tri.A());
        Console.WriteLine("b is {0}", tri.B());
        Console.WriteLine("c is {0}", tri.C());
    }
}
