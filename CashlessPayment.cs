using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DZ12Collection.Interfaces;

namespace DZ12Collection.Structures
{
    public struct CashlessPayment : IPayment
    {
        // Статическое поле для названия способа оплаты
        public static string PaymentMethodName = "Безналичный";

        // Поля
        private double amount;
        private string cardNumber;
        private DateTime issueDate;
        private string cardholderName;
        private int cvcCode;
        public CashlessPayment(double amount, string cardNumber, DateTime issueDate, string cardholderName, int cvcCode)
        {
            this.amount = amount;
            this.cardNumber = cardNumber;
            this.issueDate = issueDate;
            this.cardholderName = cardholderName;
            this.cvcCode = cvcCode;
        }

        // Реализация свойства из интерфейса
        public double Amount
        {
            get { return amount; }
            set { amount = value; }
        }

        // Свойства для доступа к полям
        public string CardNumber
        {
            get { return cardNumber; }
            set { cardNumber = value; }
        }

        public DateTime IssueDate
        {
            get { return issueDate; }
            set { issueDate = value; }
        }

        public string CardholderName
        {
            get { return cardholderName; }
            set { cardholderName = value; }
        }

        public int CvcCode
        {
            get { return cvcCode; }
            set { cvcCode = value; }
        }
        private string MaskCardNumber(string number)
        {
            if (string.IsNullOrEmpty(number) || number.Length < 4)
                return "****";
            return "****" + number.Substring(number.Length - 4);
        }
        public string GetInfo()
        {
            return string.Format("Способ оплаты: {0}, Сумма: {1} руб., Карта: {2}, Владелец: {3}",
                PaymentMethodName, amount, MaskCardNumber(cardNumber), cardholderName);
        }
    }
}
