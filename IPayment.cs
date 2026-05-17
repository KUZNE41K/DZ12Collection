using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DZ12Collection.Interfaces
{
    public interface IPayment
    {
        // Статическое поле для названия способа оплаты
        static string PaymentMethodName { get; set; }

        // Свойство для суммы оплаты
        double Amount { get; set; }
    }
}