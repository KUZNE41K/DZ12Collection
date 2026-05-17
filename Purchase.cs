using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DZ12Collection.Structures;

using DZ12Collection.Interfaces;

namespace DZ12Collection.Classes
{
    // Обобщённый класс «Покупка»
    // TPayment - тип оплаты (CashlessPayment или CashPayment)
    public class Purchase<TPayment> where TPayment : IPayment
    {
        // Приватные поля
        private string phoneNumber;
        private TPayment payment;
        private double purchaseAmount;

        public Purchase(string phoneNumber, TPayment payment, double purchaseAmount)
        {
            this.phoneNumber = phoneNumber;
            this.payment = payment;
            this.purchaseAmount = purchaseAmount;
            // Синхронизируем сумму оплаты с суммой покупки
            payment.Amount = purchaseAmount;
        }

        // Свойства
        public string PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        public TPayment Payment
        {
            get { return payment; }
            set { payment = value; }
        }

        public double PurchaseAmount
        {
            get { return purchaseAmount; }
            set
            {
                purchaseAmount = value;
                payment.Amount = value;
            }
        }

        public string GetPurchaseInfo()
        {
            string paymentInfo = "";

            // Определяем тип оплаты и получаем информацию
            if (payment is CashlessPayment cashless)
            {
                paymentInfo = cashless.GetInfo();
            }
            else if (payment is CashPayment cash)
            {
                paymentInfo = cash.GetInfo();
            }
            else
            {
                paymentInfo = "Неизвестный способ оплаты";
            }

            return string.Format("Номер телефона: {0}, Сумма покупки: {1} руб.\n{2}",
                phoneNumber, purchaseAmount, paymentInfo);
        }
    }
}