using System;

var b1 = new BankAccount("A1", 43_000);
var b2 = new BankAccount("A2", 12_000);

decimal sum1 = decimal.Parse(Console.ReadLine());
b1.Deposit(sum1);
b1.PrintInfo();

decimal sum2 = decimal.Parse(Console.ReadLine());
b2.Withdraw(sum2);
b2.PrintInfo();