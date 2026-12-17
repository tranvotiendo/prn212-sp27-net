namespace ActionDelegate
{
    delegate void ActionDelegate();
    internal class Program
    {
        static void Main(string[] args)
        {
            //ReviewDelegate();
            IntroductionAction();

        }

        static void IntroductionAction()
        {
            ActionDelegate f = delegate () { };

            ActionDelegate f2 = () => { };

            Action f3 = () => { };
            // Hàm không input, không output thì sử dụng Action thay thế cho việc
            // khai báo delegate hàm không vào không ra
            Console.WriteLine(">>> Using Action");

            Action f4 = ShowNotification;
            f4();

            Action f5 = () => Console.WriteLine("Noti using Action & Lambda");
            f5.Invoke();
        }

        static void ReviewDelegate()
        {
            ActionDelegate f = delegate ()
            {
                Console.WriteLine("Hello style anonymous function!!!");
            };
            f();

            ActionDelegate f2 = () =>
            {
                Console.WriteLine("Hello style lambda!!!");
            };

            ActionDelegate f3 = () => Console.WriteLine("Hello style lambda!!!");
            f3();

            ActionDelegate f4 = ShowNotification;
            f4();
        }
        static void ShowNotification() => Console.WriteLine("Hello style delegate!!!");

    }
}
