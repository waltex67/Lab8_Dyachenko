using System;
using System.Collections.Generic;
using System.Text;

namespace Lab8_Dyachenko
{
    public class Logistics<T>
    {
        private readonly Queue<T> _deliveryQueue = new Queue<T>();

        public void AddOrder(T order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order), "Замовлення не може бути порожнім.");
            }

            _deliveryQueue.Enqueue(order);
        }

        public bool CompleteDelivery(out T? completedOrder)
        {
            if (_deliveryQueue.Count > 0)
            {
                completedOrder = _deliveryQueue.Dequeue();
                return true;
            }

            completedOrder = default;
            return false;
        }

        public int GetRemainingCount()
        {
            return _deliveryQueue.Count;
        }

        public bool TryPeekNext(out T? nextOrder)
        {
            if (_deliveryQueue.Count > 0)
            {
                nextOrder = _deliveryQueue.Peek();
                return true;
            }

            nextOrder = default;
            return false;
        }
    }

    public class DeliveryOrder
    {
        public int OrderId { get; }
        public string Destination { get; }

        public DeliveryOrder(int orderId, string destination)
        {
            OrderId = orderId;
            Destination = destination;
        }

        public override string ToString() => $"Замовлення #{OrderId} -> {Destination}";
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Logistics<DeliveryOrder> parcelLogistics = new Logistics<DeliveryOrder>();

            parcelLogistics.AddOrder(new DeliveryOrder(101, "Харків, вул. Сумська, 12"));
            parcelLogistics.AddOrder(new DeliveryOrder(102, "Київ, пр. Берестейський, 45"));
            parcelLogistics.AddOrder(new DeliveryOrder(103, "Львів, пл. Ринок, 8"));

            Console.WriteLine($"Залишок замовлень у черзі: {parcelLogistics.GetRemainingCount()}");

            if (parcelLogistics.TryPeekNext(out DeliveryOrder? nextOrder))
            {
                Console.WriteLine($"Наступне до відправки: {nextOrder}");
            }

            Console.WriteLine("\n--- Виконання доставок ---");
            while (parcelLogistics.CompleteDelivery(out DeliveryOrder? doneOrder))
            {
                Console.WriteLine($"Виконано: {doneOrder} | Залишилось: {parcelLogistics.GetRemainingCount()}");
            }

            Console.WriteLine($"Перевірка залишку після завершення: {parcelLogistics.GetRemainingCount()}");

            Console.WriteLine("\n--- Приклад для типу string ---");
            Logistics<string> expressLogistics = new Logistics<string>();
            expressLogistics.AddOrder("Посилка #A-1 (Харків)");
            expressLogistics.AddOrder("Посилка #A-2 (Дніпро)");

            if (expressLogistics.CompleteDelivery(out string? firstExpress))
            {
                Console.WriteLine($"Доставлено: {firstExpress}");
            }
            Console.WriteLine($"Залишок експрес-замовлень: {expressLogistics.GetRemainingCount()}");
        }
    }
}