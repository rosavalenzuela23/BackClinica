using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Expediente
    {
        string? enfermedadPrevia { set; get; }

        List<MedicamentoDelExpediente>? medicamentos { set; get; }

        Diagnostico? diagnostico { set; get; }

        string antecedente { set; get; }

        string preguntaMagica { set; get; }

        List<IntegranteHogar> integrantesHogar { set; get; }

        List<FamiliaresConfianza>familiaresConfianzas { set; get; }

        string motivoConsulta { set; get; }

        List<Instrumento>instrumentos { set; get;  }

    }
}
