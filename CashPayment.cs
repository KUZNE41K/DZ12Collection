using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DZ12Collection.Interfaces;

namespace DZ12Collection.Structures
{
    public struct CashPayment : IPayment
    {
        // Статическое поле для названия способа оплаты
        public static string PaymentMethodName = "Наличный";

        // Поля
        private double amount;
        private double change; // Сдача

        public CashPayment(double amount, double change)
        {
            this.amount = amount;
            this.change = change;
        }

        // Реализация свойства из интерфейса
        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        // Свойство для сдачи
        public double Change
        {
            get { return change; }
            set { change = value; }
        }

        public string GetInfo()
        {
            return string.Format("Способ оплаты: {0}, Сумма: {1} руб., Сдача: {2} руб.",
                PaymentMethodName, amount, change);
        }
    }
}
