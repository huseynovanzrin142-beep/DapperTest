using Dapper;
using DapperTest.Entites;
using Microsoft.Data.SqlClient;
namespace DapperTest;
public class Program
{
    static string ConnectionString = "Server=(localdb)\\MSSQLLOCALDB;Initial Catalog=GameDB;Trusted_Connection=True";

    static List<Player> GetPlayers()
    {
        List<Player> players = new List<Player>();
        var conn = ConnectionString;

        using (var connection = new SqlConnection(conn))
        {
            var data = connection.Query<Player>("SELECT * FROM Players");
            players = data.ToList();
            return players;
        }
    }

    public static Player GetPlayerById(int id)
    {
        var conn = ConnectionString;
        using (var connection = new SqlConnection(conn))
        {
            //var text = 1;
            var player = connection.QueryFirstOrDefault<Player>($"SELECT * FROM Players WHERE Id=@PId",
                new { PId = id });
            return player!;
        }
    }

    public static void Insert(Player player)
    {
        var conn = ConnectionString;
        using (var connection = new SqlConnection(conn))
        {
            var rowAffected = connection.Execute(@"INSERT INTO Players(Name,Score,IsStar)
VALUES(@PName,@PScore,@PIsStar)",
     new { PName = player.Name, PScore = player.Score, PIsStar = player.IsStar });
            if (rowAffected > 0)
            {
                Console.WriteLine("Player added succesflly");
            }
        }
    }

    public static void Update(Player player)
    {
        var conn = ConnectionString;
        using (var connection = new SqlConnection(conn))
        {
            var rowAffected = connection.Execute(@"
UPDATE Players
SET Namw=@PName, Score=@PScore, IsStar=@PIsStar
WHERE Id=@PId",
    new { PName = player.Name, PScore = player.Score, PIsStar = player.IsStar, PId = player.Id });
            if (rowAffected > 0) Console.WriteLine("Player updated succesfully");
        }
    }

    public static void Delete(Player player) 
    {
        var conn = ConnectionString;
        using (var connection = new SqlConnection(conn))
        {
            var rowAffected = connection.Execute(@"DELETE FROM Players WHERE Id=@PId",
                new { PId=player.Id});
            if (rowAffected > 0) Console.WriteLine("Player updated succesfully");
        }
    }
    static void Main(string[] args)
    {
        var players = GetPlayers();
        foreach (var player3 in players)
        {
            Console.WriteLine($"ID :{player3.Id}");
            Console.WriteLine($"NAME :{player3.Name}");
            Console.WriteLine($"SCORE :{player3.Score}");
            Console.WriteLine($"IS STAR :{(player3.IsStar ? "Yes" : "No")}");
        }
        var player1 = GetPlayerById(4);
        if (player1 != null) 
        {
            player1.Name = "John Johnlu";
        }

        var player = new Player
        {
            Name = "Kobby Briant",
            Score = 100,
            IsStar = true
        };
        Insert(player);
    }
}
