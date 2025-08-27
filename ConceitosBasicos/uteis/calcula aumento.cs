using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConceitosBasicos.uteis
{
    internal class calcula_aumento
    {
        public decimal Calcular(decimal salario, float percentual)
        {
            return salario * ((decimal)percentual /100);

        }
 
            
    }
}
