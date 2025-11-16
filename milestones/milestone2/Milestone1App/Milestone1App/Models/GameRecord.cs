namespace Milestone1App.Models
{
    public class GameRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }       // foreign key to Users table
        public DateTime DateSaved { get; set; }
        public string GameData { get; set; } = string.Empty;
    }
}
