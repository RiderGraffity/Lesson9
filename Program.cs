using System;
using System.Timers;
using System.Windows.Forms;

namespace Tamagotchi
{
    enum RequestType
    {
        Feed,
        Walk,
        Sleep,
        Heal,
        Play
    }

    class Tamagotchi
    {
        private RequestType? lastRequest = null;
        private int ignoreCount = 0;
        private bool isSick = false;
        private bool isAlive = true;

        private readonly Random random = new();
        private readonly System.Timers.Timer timer;
        private readonly DateTime endTime;

        public Tamagotchi()
        {
            endTime = DateTime.Now.AddSeconds(random.Next(60, 120));

            timer = new System.Timers.Timer(5000);

            timer.Elapsed += OnTimer;
        }

        public void Start()
        {
            Console.Clear();
            Draw();
            timer.Start();

            while (isAlive && DateTime.Now < endTime)
            {
                System.Threading.Thread.Sleep(200);
            }

            timer.Stop();

            if (isAlive)
            {
                Console.Clear();
                Console.WriteLine("Tamagochi happy live his life");
            }
        }

        private void OnTimer(object? sender, ElapsedEventArgs e)
        {
            if (!isAlive) return;

            RequestType request = GetRandomRequest();

            if (isSick && request != RequestType.Heal)
                request = RequestType.Heal;

            DialogResult result = MessageBox.Show(
                $"Asked: {RequestToText(request)}",
                "Tamagochi",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                HandleSuccess(request);
            }
            else
            {
                HandleIgnore();
            }

            Draw();
        }

        private RequestType GetRandomRequest()
        {
            RequestType request;
            do
            {
                request = (RequestType)random.Next(0, 5);
            }
            while (request == lastRequest);

            lastRequest = request;
            return request;
        }

        private void HandleSuccess(RequestType request)
        {
            ignoreCount = 0;

            if (request == RequestType.Heal)
                isSick = false;
        }

        private void HandleIgnore()
        {
            ignoreCount++;

            if (ignoreCount >= 3 && !isSick)
            {
                isSick = true;
                ignoreCount = 0;
            }
            else if (ignoreCount >= 3 && isSick)
            {
                isAlive = false;
                timer.Stop();
                MessageBox.Show("Tamagochi died", "END", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Draw()
        {
            Console.Clear();

            Console.WriteLine("  (-_-) ");
            Console.WriteLine(" /|   |\\");
            Console.WriteLine("  |   | ");
            Console.WriteLine(" / \\ / \\");
            Console.WriteLine();

            Console.WriteLine($"State: {(isSick ? "Ill" : "Happy")}");
            Console.WriteLine($"Dont think: {ignoreCount}/3");
        }

        private string RequestToText(RequestType request) => request switch
        {
            RequestType.Feed => "Eating",
            RequestType.Walk => "Walking",
            RequestType.Sleep => "Go sleep",
            RequestType.Heal => "Give antibiotic",
            RequestType.Play => "Plaing",
            _ => ""
        };
    }

    internal class Program
    {
        static void Main()
        {
            Tamagotchi t = new();
            t.Start();
        }
    }
}
