using ex17.Entities;
using System;

class Program 
{
  static void Main(string[] args)
  {
    Coments c1 = new Coments("Have a nice trip");
    Coments c2 = new Coments("Wow that s awesome");

    Post p1 = new Post(
      DateTime.Parse("2021-03-02 13:02:34"),
      "Traveling to New Zealand",
      "I`m going to visit a wonderful coutry",
      12);
    p1.AddComent(c1);
    p1.AddComent(c2);
    
    Coments c3 = new Coments("Good night");
    Coments c4 = new Coments("Have a nice trip");

    Post p2 = new Post(
      DateTime.Parse("2021-03-02 16:00:41"),
      "Good night guys",
      "see you tomorrow",
      5);
    
    p2.AddComent(c3);
    p2.AddComent(c4);

    Console.WriteLine(p1);
    Console.WriteLine(p2);
  }
}