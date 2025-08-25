using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Problema
    {
        string descripcion { set; get; }

        int intensidad { set; get; }

        string frecuencia { set; get; }

        byte afectacionFamiliar { set; get; }

        byte afectacionSalud { set; get; }

        byte afectacionPareja { set; get; }

        byte afectacionAmigos { set; get; }

        byte afectacionLaboral { set; get; }


    }
}
