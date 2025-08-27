using Entidades.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class FamiliaresConfianza
    {

        string? Nombre { set; get; }

        Parentesco Parentesco { get; set; }

        string? Telefono {set; get;}
    }
}
