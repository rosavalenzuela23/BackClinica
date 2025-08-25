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

        string? nombre { set; get; }

        Parentesco parentesco { get; set; }

        string? telefono {set; get;}
    }
}
