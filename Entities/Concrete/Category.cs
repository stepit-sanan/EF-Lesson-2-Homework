using EF_Lesson_2___Homework.Entities.Abstract;

namespace EF_Lesson_2___Homework.Entities.Concrete;

internal class Category : BaseEntity
{
    public string Name { get; set; }

    //nav
    public ICollection<Product> Products { get; set; }


    public Category() : base() { }
    public Category(string name) : base()
    {
        ID = Guid.NewGuid();
        Name = name;
    }
}
