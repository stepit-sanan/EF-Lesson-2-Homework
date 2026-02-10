using EF_Lesson_2___Homework.Entities.Abstract;

namespace EF_Lesson_2___Homework.Entities.Concrete;

internal class Product : BaseEntity
{
    public string Name { get; set; }
    public int Price { get; set; }
    public Category Category { get; set; } //nav

    //foreign
    public Guid CategoryID { get; set; }


    public Product() : base() { }
    public Product(string name, int price, Category category) : base()
    {
        ID = Guid.NewGuid();
        Name = name;
        Price = price;
        Category = category;
    }

    public override string ToString() => $"Name: {Name}, Price: {Price}";
}
