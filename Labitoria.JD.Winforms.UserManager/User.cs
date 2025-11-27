using SQLite;

namespace Labitoria.JD.Winforms.UserManager
{
    public class User {
        [PrimaryKey, AutoIncrement] // Data Attrubute/Anotation
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
