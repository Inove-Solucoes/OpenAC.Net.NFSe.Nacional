using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using OpenAC.Net.DFe.Core.Extensions;
using OpenAC.Net.NFSe.Nacional.Common;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;

namespace OpenAC.Net.NFSe.Nacional.Webservice.SilTecnologia;

internal sealed class SilTecnologiaCalculadoraRtc
{
    private const string AvisoCalculoPosteriorA2026 = "6";
    private static readonly JsonSerializerOptions OpcoesRequisicao = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly Uri endereco;
    private readonly Func<HttpMethod, string, HttpContent?, CancellationToken, Task<HttpResponseMessage>> enviar;

    internal SilTecnologiaCalculadoraRtc(string url,
        Func<HttpMethod, string, HttpContent?, CancellationToken, Task<HttpResponseMessage>> enviar)
    {
        if (!Uri.TryCreate(url.Trim().TrimEnd('/') + "/", UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new InvalidOperationException("Informe a URL HTTP(S) da Calculadora RTC offline.");

        endereco = uri;
        this.enviar = enviar;
    }

    internal async Task<RTCIBSCBS?> CalcularAsync(InfNFSe nota,
        Func<string, CancellationToken, Task<string>> nomeMunicipio,
        Func<DateTime, string, AliquotasNominaisRtc?>? obterAliquotas, CancellationToken token)
    {
        var dps = nota.Dps.Informacoes;
        var declaracao = dps.IBSCBS!;
        var tributos = declaracao.Valores.Tributos;
        var cst = Codigo(tributos.CodigoSituacaoTributaria, 3, "CST");
        var classificacao = Codigo(tributos.CodigoClassificacaoTributaria, 6, "cClassTrib");
        var data = dps.Competencia.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        var regra = await ConsultarAsync($"dados-abertos/classificacoes-tributarias/cbs-ibs/NFSE/{classificacao}?data={data}",
            null, token).ConfigureAwait(false);
        if (!regra.GetProperty("validoParaSiglaDfeInformado").GetBoolean() ||
            !classificacao.StartsWith(cst, StringComparison.Ordinal))
            throw new InvalidOperationException("O CST e a classificação tributária informados não são válidos para a NFS-e.");
        if (!regra.GetProperty("exigeGrupoIbsCbs").GetBoolean()) return null;

        if (dps.Prestador.Regime.OptanteSimplesNacional != OptanteSimplesNacional.NaoOptante ||
            declaracao.TipoEnteGovernamental.HasValue ||
            declaracao.FinalidadeNFSe != RTCFinNFSe.Regular ||
            dps.Servico.Informacoes.CodTributacaoNacional.StartsWith("9903", StringComparison.Ordinal) ||
            dps.Valores.ValoresAjusteBC?.ValorAjusteBCIBSCBSComercioExterior is not (null or 0))
            throw new InvalidOperationException("O cálculo automático de IBS/CBS da SIL atende à emissão regular de serviços. " +
                                                "Para esta operação, forneça o grupo calculado da NFS-e antes do envio.");

        var indicador = Codigo(declaracao.CodigoIndicadorOperacao, 6, "cIndOp");
        var nbs = Codigo(dps.Servico.Informacoes.CodNBS, 9, "cNBS");
        var local = await ConsultarAsync($"nfse/local-operacao?cIndOp={indicador}&dataOcorrenciaFatoGerador={data}",
            null, token).ConfigureAwait(false);
        var municipio = MunicipioIncidencia(nota, local.GetProperty("codigoLocalIncidencia").GetInt32());
        var aliquotas = dps.Competencia.Year >= 2027
            ? obterAliquotas?.Invoke(dps.Competencia, municipio) ?? throw new InvalidOperationException(
                $"Informe as alíquotas nominais de CBS, IBS estadual e IBS municipal para {dps.Competencia.Year} no município {municipio}.")
            : null;
        var baseCalculo = await CalcularBaseAsync(nota, token).ConfigureAwait(false);
        var calculo = await ConsultarAsync("regime-geral", new
        {
            id = Guid.NewGuid().ToString("N"),
            versao = "0.0.1",
            dhFatoGerador = new DateTimeOffset(dps.Competencia.Date, dps.DhEmissao.Offset),
            municipio = int.Parse(municipio, CultureInfo.InvariantCulture),
            uf = SilTecnologiaNFSe.SiglaUF(municipio),
            tpDoc = 91,
            itens = new[] { new { numero = 1, nbs, cst, cClassTrib = classificacao, baseCalculo, aliquotasNominais = aliquotas } }
        }, token, aliquotas != null).ConfigureAwait(false);
        var item = calculo.GetProperty("objetos").EnumerateArray().Single();
        if (aliquotas == null && item.TryGetProperty("calculoSimulado", out var simulado) &&
            simulado.ValueKind == JsonValueKind.True)
            throw new InvalidOperationException("A Calculadora RTC retornou dados simulados para esta NFS-e.");
        var resultado = item.GetProperty("tribCalc").GetProperty("IBSCBS");
        if (!resultado.TryGetProperty("gIBSCBS", out var grupo) || grupo.ValueKind != JsonValueKind.Object)
            throw new InvalidOperationException("A Calculadora RTC não retornou os valores de IBS/CBS da NFS-e.");
        var nome = await nomeMunicipio(municipio, token).ConfigureAwait(false);
        return MontarGrupo(grupo, municipio, nome, nota.Valores.ValorLiquido ?? 0, dps.Competencia.Year, aliquotas);
    }

    private async Task<decimal> CalcularBaseAsync(InfNFSe nota, CancellationToken token)
    {
        var dps = nota.Dps.Informacoes;
        var valores = dps.Valores;
        var pisCofins = valores.Tributos.Federal?.PisCofins;
        var reembolsos = dps.IBSCBS?.Valores.ReeRepRes?.Documentos
            .Sum(doc => doc.ValorReembolsoRepasseRessarcimento) ?? 0;
        var documentos = valores.ValoresAjusteBC?.Documentos;
        if (reembolsos != 0 && documentos is { Count: > 0 })
            throw new InvalidOperationException("A DPS combina reembolsos do leiaute anterior com documentos de ajuste da base.");

        if (reembolsos != 0)
        {
            var baseAnterior = await ConsultarAsync("nfse/base-calculo", new
            {
                anoFatoGerador = dps.Competencia.Year,
                valorServico = valores.ValoresServico.Valor,
                descontoIncondicional = valores.ValoresDesconto?.ValorIncodicional ?? 0,
                vCalcReeRepRes = reembolsos,
                iss = nota.Valores.ValorISSQN ?? 0,
                pis = pisCofins?.ValorPis ?? 0,
                cofins = pisCofins?.ValorCofins ?? 0
            }, token).ConfigureAwait(false);
            return Numero(baseAnterior, "baseCalculo");
        }

        var resposta = await ConsultarAsync("base-calculo/base-calculo-unificada-nfse", new
        {
            anoFatoGerador = dps.Competencia.Year,
            opSimpNac = 1,
            situacao = documentos?.Any(doc => doc.TipoAjusteBC == RTCTpAjusteBC.ProfissionalParceiro) == true
                ? "salaoParceiro"
                : "comum",
            vServ = valores.ValoresServico.Valor,
            vDescIncond = valores.ValoresDesconto?.ValorIncodicional ?? 0,
            vISSQN = nota.Valores.ValorISSQN ?? 0,
            vPIS = pisCofins?.ValorPis ?? 0,
            vCOFINS = pisCofins?.ValorCofins ?? 0,
            documentos = documentos?.Select(doc => new
            {
                tpAjusteBC = doc.TipoAjusteBC.GetDFeValue(),
                vAjusteAplic = doc.ValorAjusteAplicado,
                xTpAjusteBC = doc.DescricaoTipoAjusteBC
            })
        }, token).ConfigureAwait(false);

        if (resposta.TryGetProperty("erros", out var erros) && erros.GetArrayLength() > 0)
            throw new InvalidOperationException("A Calculadora RTC rejeitou os componentes da base de cálculo: " + erros);
        return Numero(resposta, "baseRG");
    }

    private static string MunicipioIncidencia(InfNFSe nota, int local)
    {
        var dps = nota.Dps.Informacoes;
        var municipioTomador = (dps.Tomador?.Endereco?.Municipio as MunicipioNacional)?.CodMunicipio;
        var municipio = local switch
        {
            1 when dps.IndicadorDestinatario == RTCIndDest.ProprioTomador => municipioTomador,
            1 => (dps.Destinatario?.Endereco?.Municipio as MunicipioNacional)?.CodMunicipio,
            2 => municipioTomador,
            3 => nota.Emitente.Endereco.CodMunicipio,
            4 => dps.Servico.Localidade.CodMunicipioPrestacao,
            5 => dps.Servico.Evento?.CodigoMunicipio ?? dps.Servico.Localidade.CodMunicipioPrestacao,
            6 => dps.IBSCBS?.Imovel?.CodigoMunicipio,
            _ => null
        };
        return Codigo(municipio, 7, "município de incidência do IBS");
    }

    private static RTCIBSCBS MontarGrupo(JsonElement calculo, string municipio, string nome, decimal liquido, int ano,
        AliquotasNominaisRtc? aliquotas)
    {
        var estadual = calculo.GetProperty("gIBSUF");
        var municipal = calculo.GetProperty("gIBSMun");
        var federal = calculo.GetProperty("gCBS");
        var aliquotaUf = Numero(estadual, "pIBSUF");
        var aliquotaMun = Numero(municipal, "pIBSMun");
        var aliquotaCbs = Numero(federal, "pCBS");
        if (aliquotas != null && (aliquotaUf != aliquotas.IbsEstadual || aliquotaMun != aliquotas.IbsMunicipal ||
                                 aliquotaCbs != aliquotas.Cbs))
            throw new InvalidOperationException("As alíquotas nominais retornadas pela Calculadora RTC diferem das configuradas.");

        var valorIbs = Numero(calculo, "vIBS");
        var valorCbs = Numero(federal, "vCBS");

        return new RTCIBSCBS
        {
            CodigoLocalidadeIncidencia = municipio,
            DescricaoLocalidadeIncidencia = nome,
            Valores = new RTCValoresIBSCBS
            {
                ValorBaseCalculo = Numero(calculo, "vBC"),
                Estado = new RTCValoresIBSCBSUf
                {
                    PercentualIBSUf = aliquotaUf,
                    PercentualReducaoAliquotaUf = Reducao(estadual, "pRedAliq", 0),
                    PercentualAliquotaEfetivaUf = Reducao(estadual, "pAliqEfet", aliquotaUf)
                },
                Municipio = new RTCValoresIBSCBSMunicipio
                {
                    PercentualIBSMunicipal = aliquotaMun,
                    PercentualReducaoAliquotaMunicipal = Reducao(municipal, "pRedAliq", 0),
                    PercentualAliquotaEfetivaMunicipal = Reducao(municipal, "pAliqEfet", aliquotaMun)
                },
                Federal = new RTCValoresIBSCBSFederal
                {
                    PercentualCBS = aliquotaCbs,
                    PercentualReducaoAliquotaCBS = Reducao(federal, "pRedAliq", 0),
                    PercentualAliquotaEfetivaCBS = Reducao(federal, "pAliqEfet", aliquotaCbs)
                }
            },
            Totais = new RTCTotalCIBS
            {
                ValorTotalNF = ano <= 2026 ? liquido : liquido + valorIbs + valorCbs,
                TotalIBS = new RTCTotalIBS
                {
                    ValorTotalIBS = valorIbs,
                    TotalEstadual = new RTCTotalIBSUF { ValorIBSUF = Numero(estadual, "vIBSUF") },
                    TotalMunicipal = new RTCTotalIBSMun { ValorIBSMunicipal = Numero(municipal, "vIBSMun") }
                },
                TotalCBS = new RTCTotalCBS { ValorCBS = valorCbs }
            }
        };
    }

    private async Task<JsonElement> ConsultarAsync(string rota, object? dados, CancellationToken token,
        bool informouAliquotas = false)
    {
        using var conteudo = dados == null ? null :
            new StringContent(JsonSerializer.Serialize(dados, OpcoesRequisicao), Encoding.UTF8, "application/json");
        using var resposta = await enviar(dados == null ? HttpMethod.Get : HttpMethod.Post,
            new Uri(endereco, rota).AbsoluteUri, conteudo, token).ConfigureAwait(false);
        var json = await resposta.Content.ReadAsStringAsync().ConfigureAwait(false);
        if (!resposta.IsSuccessStatusCode)
            throw new InvalidOperationException($"A Calculadora RTC retornou HTTP {(int)resposta.StatusCode} em {rota}: {json}");
        // A versão atual da API marca cálculos posteriores a 2026 mesmo com alíquotas fornecidas.
        if (resposta.Headers.TryGetValues("x-warning-dados-simulados", out var avisos) &&
            (!informouAliquotas || avisos.Any(aviso => aviso != AvisoCalculoPosteriorA2026)))
            throw new InvalidOperationException("A Calculadora RTC retornou dados simulados para esta NFS-e.");
        using var documento = JsonDocument.Parse(json);
        return documento.RootElement.Clone();
    }

    private static decimal Reducao(JsonElement tributo, string campo, decimal semReducao) =>
        tributo.TryGetProperty("gRed", out var grupo) && grupo.ValueKind == JsonValueKind.Object
            ? Numero(grupo, campo)
            : semReducao;

    private static decimal Numero(JsonElement objeto, string campo)
    {
        var valor = objeto.GetProperty(campo);
        return valor.ValueKind == JsonValueKind.String
            ? decimal.Parse(valor.GetString()!, CultureInfo.InvariantCulture)
            : valor.GetDecimal();
    }

    private static string Codigo(string? codigo, int tamanho, string campo)
    {
        if (codigo == null || codigo.Length != tamanho || codigo.Any(c => c is < '0' or > '9'))
            throw new InvalidOperationException($"Informe {campo} com {tamanho} dígitos para calcular o IBS/CBS da NFS-e.");
        return codigo;
    }
}
