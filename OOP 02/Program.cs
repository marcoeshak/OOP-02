

namespace OOP_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Encapsulation

            #region Without Encapsulation

            //BankAccount account = new BankAccount();
            //account.AccountNumber = -10; // Invalid account number
            //account.Balance = -1000m; // Invalid balance
            //account.Name = "M.A"; // Invalid name

            #endregion

            #region With Encapsulation 

            #region Applying Encapsulation Using Getter and Setter Methods

            //BankAccount account = new BankAccount();
            ////account._balance = -1000m; // Invalid balance, but we can set it because it's private
            //account.SetBalance(-1000m); // Invalid balance, but we can set it through a method that can validate the input
            //Console.WriteLine(account.GetBalance());
            //// Balance cannot be negative.
            //// 0

            //account.SetBalance(1000m); // Valid balance
            //Console.WriteLine(account.GetBalance()); // 1000 

            #endregion

            #region Applying Encapsulation Using Properties

            //BankAccount account = new BankAccount();
            //account.Name = "MA"; // Invalid name
            //Console.WriteLine(account.Name);
            //// Name cannot be empty or Less than 3 char.

            //account.Name = "Mohamed Ahmed"; // Valid name
            //Console.WriteLine(account.Name); // Mohamed Ahmed

            #endregion

            #endregion

            #endregion

            #region Property 

            //BankAccount account = new BankAccount(12345, 1000m, "Mohamed Ahmed", 1234)
            //{
            //	Pin = 78965 // valid  , but we cannot change it later because it's an init-only property
            //};

            #region Read/Write Property

            //account.AccountNum = 54321;
            //Console.WriteLine(account.AccountNum); // 54321

            #endregion

            #region Read-Only Property 

            //account.AccountNum = 54321; // Error: Cannot assign to 'AccountNum' because it is read-only
            //Console.WriteLine(account.AccountNum); // 12345

            #endregion

            #region Write-Only Property 

            //account.AccountNum = 54321;
            //Console.WriteLine(account.AccountNum); // Error: Cannot read from 'AccountNum' because it is write-only

            #endregion

            #region Property with Private Setter
            //account.Pin = 12345; // Error: Cannot assign to 'Pin' because it has a private setter
            //Console.WriteLine(account.Pin); // 1234
            #endregion

            #region Computed Property

            //Console.WriteLine(account.HasBalance); // True
            #endregion

            #region Init-Only Property

            //account.Pin = 5678; // Error: Cannot assign to 'Pin' because it is an init-only property
            //Console.WriteLine(account.Pin); // 78965
            #endregion

            #endregion

            #region Indexer 

            #region ToDo List Example
            //ToDoList tasks = new ToDoList(5);

            //tasks[0] = "Task01";
            //tasks[1] = "Task02";
            //tasks[2] = "Task03";
            //tasks[3] = "Task04";
            //tasks[4] = "Task05";
            ////tasks[5] = "Task06"; // Error: Index was outside the bounds of the array.

            //Console.WriteLine($"First Task  = {tasks[0]}"); // First Task  = Task01 
            #endregion

            #region Library Example 

            //Library lib = new Library("City Library");

            //lib.AddBook(new Book("978-1-61729-453-2", "C#"));
            //lib.AddBook(new Book("978-0-13-235088-4", "Clean Code"));

            //Console.WriteLine(lib[0].Title); // C#                    
            //Console.WriteLine(lib["978-0-13-235088-4"]);   // Clean Code
            //Console.WriteLine(lib[99]);       // Book not found.
            //Console.WriteLine(lib.BookCount); // 2


            ////foreach (var item in lib) // invalid 
            ////{

            ////}

            //// Print all books in the library using the indexer
            //for (int i = 0; i < lib.BookCount; i++)
            //{
            //	Console.WriteLine(lib[i]);
            //}

            #endregion

            #endregion

            #region Static 

            #region Static Fields
            //Student s1 = new Student("Ahmed");
            //Console.WriteLine($"After creating Ahmed: TotalStudents = {Student.TotalStudents}");
            //// After creating Ahmed: TotalStudents = 1

            //Student s2 = new Student("Mohamed");
            //Console.WriteLine($"After creating Mohamed: TotalStudents = {Student.TotalStudents}");
            //// After creating Mohamed: TotalStudents = 2

            //Student s3 = new Student("Mona");
            //Console.WriteLine($"After creating Mona: TotalStudents = {Student.TotalStudents}");
            //// After creating Mona: TotalStudents = 3

            //Console.WriteLine($"All objects share the same static field:");
            //Console.WriteLine($" s1.Name = {s1.Name}, s2.Name = {s2.Name}, s3.Name = {s3.Name}");
            ////   s1.Name = Ahmed, s2.Name = Mohamed, s3.Name = Mona
            //Console.WriteLine($" Student.TotalStudents = {Student.TotalStudents}");
            ////  Student.TotalStudents = 3

            #endregion

            #region Static Methods 

            //Counter.Increment();
            //Counter.Increment();
            //Counter.Increment();
            //Console.WriteLine($"Count = {Counter.GetCount()}"); // Count = 3
            //Counter.Reset();
            //Console.WriteLine($"After Reset: Count  = {Counter.GetCount()}");  // After Reset: Count  = 0

            #endregion

            #region Static Constructor 
            //Product p1 = new Product("Laptop", 999.99m);
            //Product p2 = new Product("Mouse", 29.99m);
            //Product p3 = new Product("Keyboard", 79.99m);

            //Console.WriteLine($"p1: {p1}");  // p1: [1] Laptop - $999.99
            //Console.WriteLine($"p2: {p2}");  // p2: [2] Mouse - $29.99
            //Console.WriteLine($"p3: {p3}");  // p3: [3] Keyboard - $79.99
            //Console.WriteLine($"TotalProducts = {Product.TotalProducts}"); // TotalProducts = 3


            #endregion

            #region Combining Static and Instance Members

            //Console.WriteLine($"Total Accounts at First : {BankAccount.TotalAccounts}");
            //Console.WriteLine($"Total Balance at First : {BankAccount.TotalBalance}");
            //BankAccount account01 = new BankAccount(12345, 1000m, "Mohamed Ahmed", 1234);
            //BankAccount account02 = new BankAccount(54321, 500m, "Mona Ahmed", 5678);
            //Console.WriteLine(account01);
            //Console.WriteLine(account02);
            //Console.WriteLine($"Total Accounts after creating 2 accounts: {BankAccount.TotalAccounts}");
            //Console.WriteLine($"Total Balance after creating 2 accounts: {BankAccount.TotalBalance}");

            ////BankAccount.TotalBalance = 10000; // Total balance cannot be set directly because it has a private setter

            #endregion

            #endregion
        }
    }
    }
}
