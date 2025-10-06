using Library;
class Program
{
    static void Main(string[] args)
    {
        Book book = new Book("C# for beginners", "BillGates", "12345678");
        Book book1 = new Book("Ultimate C#", "Microsoft", "2324345");
        book.DisplayInfo();
        book1.DisplayInfo();

        Member member = new Member(1, "John Smith", "1 High Street", 090928272);
        Member member1 = new Member(2, "Mary Jones", "102 Garden Road", 0943435423);

        Console.WriteLine("Current library members:");
        member.DisplayInfo();
        member1.DisplayInfo();

    }
}
