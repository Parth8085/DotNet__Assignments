namespace FirstProjectDelegate
{
    public delegate void NotifyEventHandler(string message);
    internal class Program
    {
        static void Main(string[] args)
        {
            Publisher pub = new Publisher();
            Subscriber sub = new Subscriber();

            //coupling should be done before
            pub.Notify += sub.methodA;
            pub.Notify += sub.methodB;

            //event raised here 
            pub.NotifySubscriber("Hello you got the sale message of 80% off");

            //here i have decoupled the the event for email only 
            Console.WriteLine("Here the subs opted out the email merges");
            pub.Notify -= sub.methodB;
            pub.NotifySubscriber("Now this time youll be getting it 90%");


        }
        public class Subscriber
        {
            public void methodA(string message)
            {
                Console.WriteLine($"{message} for messages");
            }
            public void methodB(string message)
            {
                Console.WriteLine($"{message} for email");
            }

        }
        public class Publisher
        {
            public event NotifyEventHandler Notify;
            public void NotifySubscriber(string message)
            {
                Notify?.Invoke(message);

            }
        }

    }
}
