using System.Text;

namespace ex17.Entities;

public class Post
{
    public DateTime Moment { get; set; }
    public string Title { get; set; }
    public string Content { get; set; }
    public int Likes { get; set; }
    public List<Coments> ComentsList { get; set; } = new List<Coments>();

    public Post()
    {
        
    }

    public Post(DateTime moment, string title, string content, int likes)
    {
        Moment = moment;
        Title = title;
        Content = content;
        Likes = likes;
    }

    public void AddComent(Coments coment)
    {
        ComentsList.Add(coment);
    }

    public void RemoveComent(Coments coment)
    {
        ComentsList.Remove(coment);
    }

    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine(Title);
        sb.Append(Likes);
        sb.Append(" Likes - ");
        sb.AppendLine(Moment.ToString("dd/MM/yyyy HH:mm:ss"));
        sb.Append(Content);
        sb.AppendLine("Comments");
        foreach (Coments c in ComentsList)
        {
            sb.AppendLine(c.Text);
        }
        return sb.ToString();
    }
}