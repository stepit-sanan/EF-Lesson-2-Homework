using EF_Lesson_2___Homework.Entities.Abstract;

namespace EF_Lesson_2___Homework.Entities.Concrete;

internal class Customer : BaseEntity
{
    public string Username { get; set; }
    public string Password { get; set; }

    //nav
    public ICollection<Order> Orders { get; set; }


    public Customer() : base() { }
    public Customer(string username, string password) : base()
    {
        ID = Guid.NewGuid();
        Username = username;
        Password = password;
    }
}
