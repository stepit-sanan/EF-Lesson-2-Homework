using EF_Lesson_2___Homework.Context;
using EF_Lesson_2___Homework.Entities.Concrete;

var context = new EF2HomeWorkDB();

#region Create
//var category1 = new Category("Drink");

//var product1 = new Product("Cola", 1, category1);
//var product2 = new Product("Fanta", 2, category1);
//var product3 = new Product("Water", 1, category1);
//var product4 = new Product("RedBull", 3, category1);
//var product5 = new Product("Mirinda", 2, category1);

//var customer1 = new Customer("sanan", "sanan123");
//var customer2 = new Customer("kamran", "kamran123");

//var order1 = new Order(customer1);
//var order2 = new Order(customer2);

//var orderDetail1 = new OrderDetail(order1, product1, 5);
//var orderDetail2 = new OrderDetail(order1, product2, 6);
//var orderDetail3 = new OrderDetail(order1, product3, 7);
//var orderDetail4 = new OrderDetail(order2, product4, 10);
//var orderDetail5 = new OrderDetail(order2, product5, 11);

//context.Categories.Add(category1);
//context.SaveChanges();

//context.Products.AddRange(product1, product2, product3, product4, product5);
//context.SaveChanges();

//context.Customers.AddRange(customer1, customer2);
//context.SaveChanges();

//context.Orders.AddRange(order1, order2);
//context.SaveChanges();

//context.OrderDetails.AddRange(orderDetail1, orderDetail2, orderDetail3, orderDetail4, orderDetail5);
//context.SaveChanges();

//Console.WriteLine("Complete");
#endregion

#region Read

//int i = 0;

//IQueryable<Product> products = context.Products.Where(p => p.Price > 1);

//Console.WriteLine("All Products >>>");
//foreach (var item in products)
//{
//    Console.Write($"{++i}. ");
//    Console.WriteLine(item);
//}

#endregion

#region Update

//Category updatedCategory = context.Categories.FirstOrDefault(c => c.Name == "Drink");
//updatedCategory.Name = "Beverages";

//context.SaveChanges();

//context.Categories.ToList().ForEach(c => Console.WriteLine(c.Name));

#endregion

#region Delete

//ozunden sonra hec bir baglanti olmayan cedvel
//var orderDetail = context.OrderDetails.FirstOrDefault(od => od.ID == new Guid("29118668-81AD-44F3-8F80-B2A5544DE056"));
//context.OrderDetails.Remove(orderDetail);
//context.SaveChanges();

//ozunden sonra dependent cedvel olan
//burada artiq migration zamani cedvel Referantial Integrity nece yaradilibsa (Cascase, no actio ve s.) o sekilde tenzimlenir
//var order = context.Orders.FirstOrDefault(o => o.ID == new Guid("BC6560BC-1F1F-4C35-9750-5E102A1057AF"));
//context.Orders.Remove(order);
//context.SaveChanges();

#endregion
