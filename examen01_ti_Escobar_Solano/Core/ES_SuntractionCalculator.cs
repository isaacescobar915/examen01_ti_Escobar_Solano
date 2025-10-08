using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace examen01_ti_Escobar_Solano.Core
{
    public class ES_SuntractionCalculator: ES_ICalculator
    {
        public string ES_ICalculator(string numberA_ES, string numberB_ES)
        {
            int maxLength_ES = Math.Max(numberA_ES.Length, numberB_ES.Length);
            numberA_ES = numberA_ES.PadLeft(maxLength_ES, '0');
            numberB_ES = numberB_ES.PadLeft(maxLength_ES, '0');

            int borrow_ES = 0;
            string result_ES = "";

            for (int i = maxLength_ES - 1; i >= 0; i--)
            {
                int sub_ES = (numberA_ES[i] - '0') - (numberB_ES[i] - '0') - borrow_ES;
                if (sub_ES < 0)
                {
                    sub_ES += 10;
                    borrow_ES = 1;
                }
                else
                {
                    borrow_ES = 0;
                }
                result_ES = sub_ES + result_ES;
            }

            // Eliminar ceros a la izquierda
            return result_ES.TrimStart('0') == "" ? "0" : result_ES.TrimStart('0');
        }
    }
}
