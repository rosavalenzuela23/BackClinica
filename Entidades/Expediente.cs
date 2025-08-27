using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidades
{
    class Expediente
    {
        string? EnfermedadPrevia { set; get; }

        List<MedicamentoDelExpediente>? Medicamentos { set; get; }

        Diagnostico? Diagnostico { set; get; }

        string Antecedente { set; get; }

        string PreguntaMagica { set; get; }

        List<IntegranteHogar> IntegrantesHogar { set; get; }

        List<FamiliaresConfianza> FamiliaresDeConfianza { set; get; }

        string MotivoDeConsulta { set; get; }

        List<Instrumento> Instrumentos { set; get; }

    }
}
