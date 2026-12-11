using System;
using System.Collections.Generic;
using System.Text;

namespace Equipment_Renatal_System.Exceptions
{
    public class RequiredValueException:Exception
    {
        public RequiredValueException()
       : base("مقدار ورودی نمی‌تواند خالی یا فقط شامل فاصله باشد.")
        {
        }

        public RequiredValueException(string message)
            : base(message)
        {
        }
    }
}
