////2)Methoda musbet bir eded gelir, hemin ededin faktorialinin hesablanmasi algoritmi yazmaq (method ve class istifade etmekle). 

//using System;
//internal class Program
//{
//    static void Main(string[] args)
//    {
//        int n = Convert.ToInt32(Console.ReadLine());
//        int s = 1;
//        if (n <= 0)
//        {
//            Console.WriteLine("0-dan asagi ve ya beraber eded daxil edile bilmez");
//        }
//        else
//        {
//            for (int i = 1; i <= n; i++)
//            {
//                s = s * i;
//            }
//            Console.WriteLine(s);
//        }
//    }
//}





//// -----------------------------------------------------------------------------------------------------------------------

////3)Input olaraq mail ve password gelir. 
////Mail beraberdirse emil@code.edu.az -a ve password beraberdirse 12345 -e,
////ekranda "Girish olundu" yazilsin,
////eks halda "Mail ve yaxud password sehvdir" yazilsin.(method ve class istifade etmekle)
//internal class Program
//{
//    static void Main(string[] args)
//    {
//        string mail = "emil@code.edu.az";
//        string password = "12345";
//        string mail_from_user = Console.ReadLine();
//        string password_from_user = Console.ReadLine();
//        if (mail != mail_from_user &&  password != password_from_user)
//        {
//            Console.WriteLine("yanlis mail ve ya sifre");
//        }
//        else {
//            Console.WriteLine("maile yonlendirilirsiniz");
//            }}}


//// -----------------------------------------------------------------------------------------------------------------------



//// Miras
//using System;

//class Car
//    {
//        private string model;     
//        protected int year;      
//        public string color;      

//        public Car(string model, int year, string color)
//        {
//            this.model = model;
//            this.year = year;
//            this.color = color;
//        }

//        public void ShowInfo()
//        {
//            Console.WriteLine($"Model: {model}, İl: {year}, Reng: {color}");
//        }
//    }

//    class SportCar : Car
//    {
//        public SportCar(string model, int year, string color)
//            : base(model, year, color)
//        { }

//        public void ShowYear()
//        {
//            Console.WriteLine($"{year}");
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            Car car1 = new Car("BMW", 2022, "Qara");
//            car1.ShowInfo(); 

//            car1.color = "Ağ";           

//            Console.WriteLine($"{car1.color}");

//            SportCar sc = new SportCar("Ferrari", 2024, "Qırmızı");
//            sc.ShowYear(); 
//        }
//    }


//// -----------------------------------------------------------------------------------------------------------------------



//// Balans,deposit,withdraw

//using System;

//class BankAccount
//{
//    private double balance; 

//    public BankAccount(double initialBalance)
//    {
//        if (initialBalance >= 0)
//            balance = initialBalance;
//        else
//            Console.WriteLine("Başlanğıc balans meenfi ola bilmez");
//    }

//    public void Deposit(double amount)
//    {
//        if (amount > 0)
//        {
//            balance += amount;
//            Console.WriteLine($"{amount} azn yatırıldı. balans: {balance} azn");
//        }
//        else
//        {
//            Console.WriteLine(" yatirilan mebleg menfi ola bilmez");
//        }
//    }

//    public void Withdraw(double amount)
//    {
//        if (amount <= 0)
//        {
//            Console.WriteLine("cixarilan mebleg menfi ola bilmez");
//        }
//        else if (amount > balance)
//        {
//            Console.WriteLine("balansda yeteri qeder balans yoxdur");
//        }
//        else
//        {
//            balance -= amount;
//            Console.WriteLine($"{amount} azn cixarildi. yeni balans: {balance} azn");
//        }
//    }

//    public void ShowBalance()
//    {
//        Console.WriteLine($" balans: {balance} azn");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        BankAccount acc = new BankAccount(100); 
//        acc.ShowBalance();

//        acc.Deposit(50);      
//        acc.Withdraw(30);     
//        acc.Withdraw(200);    
//        acc.Deposit(-20);     
//    }
//}






