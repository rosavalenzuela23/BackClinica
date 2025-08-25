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
        string? telefonoEmergencia { get; set; }

        string nombre { get; set; }

        TipoVivienda tipoVivienda { get; set; }

        string telefono { get; set; }
        
        EstadoCivil estadoCivil { get; set; }

    }
}
