using NodaTime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class ComentarioSesion
    {
        int NumeroSesion { set; get; }

        LocalDate Fecha { set; get; }

        string AspectoAMedir { set; get; }

        byte Inicio { set; get; }

        byte Fin { set; get; }
    }
}
