using System.Collections.Generic;

namespace OpenAC.Net.NFSe.Nacional.Common.Model;

/// <summary>
/// Resposta da consulta de NFS-e na SEFIN Nacional ou em um provedor municipal.
/// </summary>
public sealed class RespostaConsultaNFSe : RespostaSoapBase
{
    /// <summary>
    /// NFS-e retornadas na consulta.
    /// </summary>
    public List<NotaFiscalServico> NotasFiscais { get; set; } = new();
}
