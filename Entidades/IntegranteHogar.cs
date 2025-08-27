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
       string Ocupacion { set; get; }
        
        string Nombre { set; get; }

        string EstadoRelacion { set; get; }
        
        LocalDate FechaNacimiento { set; get; }

        Parentesco Parentesco { get; set; }
    }
}
