using EF_Lesson_2___Homework.Entities.Abstract;

namespace EF_Lesson_2___Homework.Entities.Concrete;

internal class OrderDetail : BaseEntity
{
    public Order Order { get; set; } //nav
    public Product Product { get; set; } //nav
    public int Quantity { get; set; }

    //foreign
    public Guid OrderID { get; set; }
    public Guid ProductID { get; set; }



    public OrderDetail() : base() { }
    public OrderDetail(Order order, Product product, int quantity) : base()
    {
        ID = Guid.NewGuid();
        Order = order;
        Product = product;
        Quantity = quantity;
    }
}
