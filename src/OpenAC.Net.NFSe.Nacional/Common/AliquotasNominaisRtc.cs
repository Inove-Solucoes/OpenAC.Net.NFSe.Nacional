using System;

namespace OpenAC.Net.NFSe.Nacional.Common;

/// <summary>Alíquotas nominais de CBS e IBS, expressas em percentuais.</summary>
public sealed class AliquotasNominaisRtc
{
    /// <summary>Inicializa as alíquotas nominais aplicáveis à operação.</summary>
    public AliquotasNominaisRtc(decimal cbs, decimal ibsEstadual, decimal ibsMunicipal)
    {
        Cbs = Validar(cbs, nameof(cbs));
        IbsEstadual = Validar(ibsEstadual, nameof(ibsEstadual));
        IbsMunicipal = Validar(ibsMunicipal, nameof(ibsMunicipal));
    }

    /// <summary>Alíquota nominal da CBS.</summary>
    public decimal Cbs { get; }

    /// <summary>Alíquota nominal do IBS estadual.</summary>
    public decimal IbsEstadual { get; }

    /// <summary>Alíquota nominal do IBS municipal.</summary>
    public decimal IbsMunicipal { get; }

    private static decimal Validar(decimal valor, string parametro)
    {
        if (valor is < 0 or > 100)
            throw new ArgumentOutOfRangeException(parametro, "Informe uma alíquota percentual entre 0 e 100.");
        return valor;
    }
}
