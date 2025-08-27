using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Problema
    {
        string Descripcion { set; get; }

        int Intensidad { set; get; }

        string Frecuencia { set; get; }

        byte AfectacionFamiliar { set; get; }

        byte AfectacionSalud { set; get; }

        byte AfectacionPareja { set; get; }

        byte AfectacionAmigos { set; get; }

        byte AfectacionLaboral { set; get; }


    }
}
