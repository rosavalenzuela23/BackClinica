using Entidades.enums;
using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class IntegranteHogar
    {
       string ocupacion { set; get; }
        
        string nombre { set; get; }

        string estatusRelacion { set; get; }
        
        LocalDate fechaNacimient { set; get; }

        Parentesco parentesco { get; set; }
    }
}
