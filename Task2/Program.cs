using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.Mediator
{

    interface IMediator
    {
        void RegisterRunway(Runway runway);
        void RegisterAircraft(Aircraft aircraft);
        bool RequestLanding(Aircraft aircraft);
        bool RequestTakeOff(Aircraft aircraft);
        Runway? GetAssignedRunway(Aircraft aircraft);
    }

    class CommandCentre : IMediator
    {
        private readonly List<Runway> _runways = new List<Runway>();
        private readonly List<Aircraft> _aircrafts = new List<Aircraft>();

        private readonly Dictionary<Guid, string?> _assignments = new Dictionary<Guid, string?>();

        public CommandCentre(IEnumerable<Runway> runways, IEnumerable<Aircraft> aircrafts)
        {
            foreach (var r in runways) RegisterRunway(r);
            foreach (var a in aircrafts) RegisterAircraft(a);
        }

        public void RegisterRunway(Runway runway)
        {
            if (!_runways.Contains(runway))
            {
                _runways.Add(runway);
                _assignments[runway.Id] = null;
            }
        }

        public void RegisterAircraft(Aircraft aircraft)
        {
            if (!_aircrafts.Contains(aircraft))
            {
                _aircrafts.Add(aircraft);
                aircraft.SetMediator(this);
            }
        }

        public bool RequestLanding(Aircraft aircraft)
        {
            Console.WriteLine($"[CommandCentre] Запит на посадку від літака {aircraft.Name}.");
            var assigned = GetAssignedRunway(aircraft);
            if (assigned != null)
            {
                Console.WriteLine($"[CommandCentre] Літак {aircraft.Name} вже призначений на смугу {assigned.Id}.");
                return true;
            }

            foreach (var runway in _runways)
            {
                if (_assignments[runway.Id] == null)
                {
                    _assignments[runway.Id] = aircraft.Name;
                    runway.HighlightRed();
                    Console.WriteLine($"[CommandCentre] Літак {aircraft.Name} успішно призначено на смугу {runway.Id} для посадки.");
                    return true;
                }
            }

            Console.WriteLine($"[CommandCentre] Немає вільних смуг для літака {aircraft.Name}. Очікуйте.");
            return false;
        }

        public bool RequestTakeOff(Aircraft aircraft)
        {
            Console.WriteLine($"[CommandCentre] Запит на зліт від літака {aircraft.Name}.");
            var runway = GetAssignedRunway(aircraft);
            if (runway == null)
            {
                Console.WriteLine($"[CommandCentre] Для літака {aircraft.Name} немає призначеної смуги. Необхідна попередня посадка/призначення.");
                return false;
            }

            _assignments[runway.Id] = null;
            runway.HighlightGreen();
            Console.WriteLine($"[CommandCentre] Літак {aircraft.Name} злетів зі смуги {runway.Id}. Смуга вільна.");
            return true;
        }

        public Runway? GetAssignedRunway(Aircraft aircraft)
        {
            foreach (var kv in _assignments)
            {
                if (kv.Value == aircraft.Name)
                {
                    return _runways.Find(r => r.Id == kv.Key);
                }
            }
            return null;
        }
    }

    class Aircraft
    {
        public string Name { get; }
        private IMediator? _mediator;

        public Aircraft(string name)
        {
            Name = name;
        }

        internal void SetMediator(IMediator mediator)
        {
            _mediator = mediator;
        }

        public void RequestLanding()
        {
            if (_mediator == null)
            {
                Console.WriteLine($"[Aircraft {Name}] Немає підключення до CommandCentre.");
                return;
            }

            Console.WriteLine($"[Aircraft {Name}] Прошу дозволу на посадку.");
            var ok = _mediator.RequestLanding(this);
            if (ok)
            {
                Console.WriteLine($"[Aircraft {Name}] Посадка дозволена або призначення виконано.");
            }
            else
            {
                Console.WriteLine($"[Aircraft {Name}] Посадка відкладена.");
            }
        }

        public void RequestTakeOff()
        {
            if (_mediator == null)
            {
                Console.WriteLine($"[Aircraft {Name}] Немає підключення до CommandCentre.");
                return;
            }

            Console.WriteLine($"[Aircraft {Name}] Прошу дозволу на зліт.");
            var ok = _mediator.RequestTakeOff(this);
            if (ok)
            {
                Console.WriteLine($"[Aircraft {Name}] Зліт дозволено.");
            }
            else
            {
                Console.WriteLine($"[Aircraft {Name}] Зліт відкладено.");
            }
        }
    }

    class Runway
    {
        public readonly Guid Id = Guid.NewGuid();

        public void HighlightRed()
        {
            Console.WriteLine($"[Runway {Id}] Стан: ЗАЙНЯТА (червоне підсвічування).");
        }

        public void HighlightGreen()
        {
            Console.WriteLine($"[Runway {Id}] Стан: ВІЛЬНА (зелене підсвічування).");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            var r1 = new Runway();
            var r2 = new Runway();
            var r3 = new Runway();

            var a1 = new Aircraft("Aero-101");
            var a2 = new Aircraft("Sky-202");
            var a3 = new Aircraft("Cloud-303");

            var centre = new CommandCentre(new[] { r1, r2, r3 }, new[] { a1, a2, a3 });

            a1.RequestLanding(); 
            Console.WriteLine();

            a2.RequestLanding(); 
            Console.WriteLine();

            a3.RequestLanding(); 
            Console.WriteLine();

            var a4 = new Aircraft("Falcon-404");
            centre.RegisterAircraft(a4);
            a4.RequestLanding();
            Console.WriteLine();

            a2.RequestTakeOff();
            Console.WriteLine();

            a4.RequestLanding();
            Console.WriteLine();

            var a5 = new Aircraft("NoRunway-505");
            centre.RegisterAircraft(a5);
            a5.RequestTakeOff();
            Console.WriteLine();

            Console.WriteLine("=== Кінець демонстрації ===");
        }
    }
}
