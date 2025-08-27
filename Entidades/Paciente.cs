using Entidades.enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Paciente
    {
        string? TelefonoEmergencia { get; set; }

        string Nombre { get; set; }

        TipoVivienda TipoVivienda { get; set; }

        string Telefono { get; set; }
        
        EstadoCivil EstadoCivil { get; set; }

    }
}
