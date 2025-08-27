using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Sesion
    {
        Problema ProblemaSesion { set; get; }

        List<ComentarioSesion> Comentarios { set; get; }

    }
}
