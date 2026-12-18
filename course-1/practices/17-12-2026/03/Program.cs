//1
var product1 = new Product("Хлэб", 100, 10);
product1.PrintInfo();
//2
product1.Price = -50;
product1.PrintInfo();
 //3
product1.Sell(3);
product1.PrintInfo();
//3
if (!product1.Sell(20)) Console.WriteLine("Недостаточно товара");
product1.PrintInfo();

// product1.Stock = 100; Рид онли, ёпт 