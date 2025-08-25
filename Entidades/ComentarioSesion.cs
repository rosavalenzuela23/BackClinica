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
        int numeroSesion { set; get; }

        LocalDate fecha { set; get; }

        string aspectoMedir { set; get; }

        byte inicio { set; get; }

        byte fin { set; get; }
    }
}
