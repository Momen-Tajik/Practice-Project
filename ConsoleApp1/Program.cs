using Clean_arch.Domain.Shared;
using Clean_arch.Domain.Users;

var money = Money.FromToman(150);
var money2 = Money.FromToman(100);

Console.WriteLine((money + money2).ToString());

var user = new User("ali", "tajik", PhoneNumber.Create("09924641799"));
var user2 = new User("ali", "tajik", PhoneNumber.Create("09924641799"));

Console.WriteLine(user.PhoneNumber==user2.PhoneNumber);