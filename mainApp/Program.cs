using mainApp;

//task4-----------------------------------------------------------------------
// Car car1 = new Car { Brand = "Toyota", Model = "Corolla", Year = 2020 };
// Car car2 = new Car { Brand = "Honda", Model = "Civic", Year = 2021 };
// car1.Drive();
// car2.Drive();


//task5-----------------------------------------------------------------------
// List<Shape> shapes = new List<Shape>
// {
//     new Circle { Radius = 5 },
//     new Rectangle { Width = 4, Height = 6 }
// };

// foreach (var s in shapes)
// {
//     System.Console.WriteLine(s.Area());
// }

//task6-----------------------------------------------------------------------
// Console.WriteLine("Enter a number: ");
// try
// {
//    int a=Convert.ToInt32(Console.ReadLine());
// }
// catch (System.Exception)
// {
//     System.Console.WriteLine("Invalid input, please enter a number!");
//     throw;
// }
//task7-------------------------------------------------------------------------------
// void PrintStatus(OrderStatus status)
// {
//     switch (status)
//     {
//         case OrderStatus.Pending:
//         System.Console.WriteLine("Order pending");
//         break;
//         case OrderStatus.Processing: 
//         System.Console.WriteLine("Order processing"); 
//         break;
//         case OrderStatus.Shipped:
//         System.Console.WriteLine("Order shipped"); 
//         break;
//         case OrderStatus.Delivered:
//         System.Console.WriteLine("Order delivered");
//         break;
//     }
// }
// PrintStatus(OrderStatus.Shipped);
//task8-------------------------------------------------------------------
// BankAccount acc1 = new BankAccount
// { 
// AccountNumber = 1,
// Balance = 500, 
// Type = AccountType.Savings
// };

// BankAccount acc2 = new BankAccount
// { 
// AccountNumber = 2, 
// Balance = 1000, 
// Type = AccountType.Checking 
// };
// acc1.Withdraw(200); 
// acc2.Withdraw(1500); 


//savolo-------------------------------------------------------------
/*
//task1----------------------------------------------------------------------------------- 
Инкапсуляция-барои бачо кардани даруни обект ва доступ
мета через метод ва свойствахо 
private string name; поле бачо 
public string Name ;свойство барои доступ
//task2------------------------------------------------------------------------
наследование -ин я шохаи ооп буда ки дар он мо ёри медихад ки 
мо барои сохтани  классени монанди класи асоси ки мо аз 
у методхо ва свойсвахоща
абстракция - бачомекна логикаща ва нищонмета чизои мухимща 
//task3---------------------------------------------------------------------------
Полиморфизм-метона хдша чанд хел истифода барем 
маласан хурдани саг ва пишак аз хайвонхо интефейсащ мегирад
бо ёрии  virtual/override ва  интерфейсы сохта мешавад 
//task4----------------------------------------------------------------------------
барои чи истифода мешавад  try-catch -барои  обработки ошибок 
дар вакти истифода шави програмаа
//task5----------------------------------------------------------------------------------
мисоли catch
try
{
    int x = int.Parse(Console.ReadLine());
}
catch (FormatException)
{
    System.Console.WriteLine("хато");
}
catch (Exception)
{
    System.Console.WriteLine("зато");
}
//task6------------------------------------------------------------------------
Роль finally-кор мена ба ошибка нигох накарда (авто)
//task7---------------------------------------------------------------------
Enum - чамъи номхоииии констант,
ёри медихад ки мо осон кардани рузхо ва хафта мохо 
//task8--------------------------------------------------------------------------
метонаки enum хранить строки- Не факат ракам метона
//task9-------------------------------------------------------------------------------
Перечисление рузхоооо
enum Day 
    {
    Monday, 
    Tuesday,
    Wednesday,
    Thursday, 
    Friday, 
    Saturday,
    Sunday 
    }
*/


