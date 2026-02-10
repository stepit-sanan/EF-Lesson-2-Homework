using EF_Lesson_2___Homework.Entities.Abstract;

namespace EF_Lesson_2___Homework.Entities.Concrete;

internal class Order : BaseEntity
{
    public DateTime OrderDate { get; set; }
    public Customer Customer { get; set; } //nav

    //foreign
    public Guid CustomerID { get; set; }
    public ICollection<OrderDetail> OrderDetails { get; set; }

    public Order() : base() { }

    public Order(Customer customer) : base()
    {
        ID = Guid.NewGuid();
        OrderDate = DateTime.Now;
        Customer = customer;
    }
}
