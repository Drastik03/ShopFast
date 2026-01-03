using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopFast.Domain.ObjectValue
{
    public class Email
    {
        public string Address { get; } = string.Empty!;
        public Email() { }
        public Email(string address)
        {
            if (string.IsNullOrWhiteSpace(address))
                throw new ArgumentException("El correo electrónico no puede estar vacío.", nameof(address));

            if (!address.Contains("@") || !address.Contains("."))
                throw new ArgumentException("El correo electrónico no es válido.", nameof(address));

            Address = address;
        }


    }
}
