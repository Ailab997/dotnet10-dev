//Console.WriteLine("Hello, World!");


// For .NET 6+ (Top-Level Statements)
// Program.cs
if (args.Length > 0)
{
    Console.WriteLine($"First argument: {args[0]}");
}
else
{
    Console.WriteLine("No arguments provided.");
}

//  For .NET 6+ (Top-Level Statements)
if (args.Length > 0)
{
    Console.WriteLine($"Hello, {args[0]}!");
}
else
{
    Console.WriteLine("Hello, World!");
}

// For  Older .NET Versions
// using System;

// namespace HelloWorld
// {
//     class Program
//     {
//         static void Main(string[] args)
//         {
//             if (args.Length > 0)
//             {
//                 Console.WriteLine($"Hello, {args[0]}!");
//             }
//             else
//             {
//                 Console.WriteLine("Hello, World!");
//             }
//         }
//     }
// }
