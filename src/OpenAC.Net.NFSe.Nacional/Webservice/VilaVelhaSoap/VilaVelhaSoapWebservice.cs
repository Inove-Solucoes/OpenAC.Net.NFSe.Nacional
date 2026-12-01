using OpenAC.Net.DFe.Core.Http;
using OpenAC.Net.Core.Extensions;
using OpenAC.Net.Core.Logging;
using OpenAC.Net.DFe.Core.Extensions;
using OpenAC.Net.NFSe.Nacional.Common;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using System;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OpenAC.Net.NFSe.Nacional.Webservice.VilaVelhaSoap
{
    /// <summary>
    /// Provedor para o Webservice SOAP de Vila Velha.
    /// Autor: Lucas Giovani de Paula Salgado
    /// Contato: lucas@salgado.dev
    /// Data: 10/03/2026
    /// </summary>
    public class VilaVelhaSoapWebservice : NFSeWebserviceBase
    {
        #region Construtor

        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="VilaVelhaSoapWebservice"/>
        /// </summary>
        /// <param name="configuracaoNFSe">Configuração da NFSe.</param>
        /// <param name="serviceInfo">Informações do serviço</param>"

        public VilaVelhaSoapWebservice(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo)
            : this(configuracaoNFSe, serviceInfo, null)
        { Console.WriteLine("Provider Vila Velha Carregado."); }

        public VilaVelhaSoapWebservice(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo, IDFeHttpTransport? httpTransport)
            : base(configuracaoNFSe, serviceInfo, httpTransport)
        { }

        #endregion

        #region Métodos

        #region DANFSe

        /// <summary>
        /// Retorna o DANFSe de uma NFS-e a partir de sua chave de acesso.
        /// </summary>
        /// <param name="chave">Chave de acesso da NFS-e.</param>
        /// <returns>Array de bytes contendo o DANFSe.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<byte[]> DownloadDANFSeAsync(string chave, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        #endregion DANFSe

        #region DFe

        /// <summary>
        /// Distribui os DF-e para contribuintes relacionados à NFS-e.
        /// </summary>
        /// <param name="nsu">Número NSU.</param>
        /// <param name="cnpjCpf">Documento do contribuinte.</param>
        /// <returns>Resposta da consulta contendo os DF-e.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaConsultaDFe>> ConsultaNsuAsync(int nsu, string? cnpjCpf = null, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Distribui os DF-e vinculados à chave de acesso informada.
        /// </summary>
        /// <param name="chave">Chave de acesso da NFS-e.</param>
        /// <returns>Resposta da consulta contendo os DF-e.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaConsultaDFe>> ConsultaChaveAsync(string chave, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        #endregion DFe

        #region DPS

        /// <summary>
        /// Retorna a chave de acesso da NFS-e a partir do identificador do DPS.
        /// </summary>
        /// <param name="id">Identificação do DPS.</param>
        /// <returns>Resposta da consulta contendo a chave de acesso.</returns>

        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaConsultaChaveDps>> ConsultaChaveDpsAsync(string id, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Verifica se uma NFS-e foi emitida a partir do Id do DPS.
        /// </summary>
        /// <param name="id">Identificação do DPS.</param>
        /// <returns>True se existir, caso contrário false.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<bool> ConsultaExisteDpsAsync(string id, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        /// <summary>
        /// Verifica se uma NFS-e foi emitida a partir do Id do DPS.
        /// </summary>
        /// <param name="idDPS">Identificação do DPS.</param>
        /// <param name="token">Token de Integração com a Prefeitura</param>
        /// <returns>True se existir, caso contrário false.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaEnvioDps>> ConsultaExisteDpsAsync(string idDPS, string token, CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }

        #endregion DPS

        #region Eventos

        /// <summary>
        /// Recepciona o Pedido de Registro de Evento e gera Eventos de NFS-e, crédito, débito e apuração.
        /// </summary>
        /// <param name="evento">Evento a ser enviado.</param>
        /// <returns>Resposta do envio do evento.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaEnvioEvento>> EnviarEventoAsync(PedidoRegistroEvento evento, CancellationToken cancellationToken = default)
        {
            var xmlEvento = AdicionarEventoDeCancelarVilaVelha(evento);

            xmlEvento = Uteis.AssinarUsandoOCampoInfEvento(xmlEvento, Configuracao);

            var soapXml = Uteis.MontarSoap(xmlEvento, "NotaFiscalNacionalCancelar");

            var documento = evento.Informacoes.CPFAutor ?? evento.Informacoes.CNPJAutor;

            await GravarDpsEmDiscoAsync(soapXml, $"{evento.Informacoes.nSeq}-{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento.Descricao}_evento.xml",
            documento, evento.Informacoes.DhEvento.DateTime, cancellationToken: cancellationToken);

            var envio = new EventoEnvio
            {
                XmlEvento = soapXml
            };


            var content = new StringContent(soapXml, Encoding.UTF8, "text/xml");
            var strEnvio = await content.ReadAsStringAsync();

            this.Log().Debug($"Webservice: [Evento][Envio] - {strEnvio}");

            await GravarArquivoEmDiscoAsync(strEnvio, $"Evento-{evento.Informacoes.nSeq}-{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento.Descricao}-env.xml", documento, cancellationToken: cancellationToken);

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][Common.Types.TipoUrl.EnviarEvento];
            content.Headers.Clear();
            content.Headers.Add("Content-Type", "text/xml; charset=utf-8");

            using var httpResponse = await SendAsync(content, HttpMethod.Post, url, cancellationToken: cancellationToken);

            var strResponse = await httpResponse.Content.ReadAsStringAsync();

            this.Log().Debug($"Webservice: [Evento][Resposta] - {strResponse}");

            await GravarArquivoEmDiscoAsync(strResponse, $"Evento-{evento.Informacoes.nSeq}-{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento.Descricao}-resp.xml", documento, cancellationToken: cancellationToken);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            return NFSeResponse<RespostaEnvioEvento>.Create(evento.Xml, strEnvio, strResponse,
                httpResponse.IsSuccessStatusCode, jsonOptions);
        }

        #endregion Eventos

        #region NFS-e

        /// <summary>
        /// Recepciona a DPS e gera a NFS-e de forma síncrona.
        /// </summary>
        /// <param name="dps">DPS a ser enviada.</param>
        /// <returns>Resposta do envio da DPS.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaEnvioDps>> EnviarAsync(Dps dps, CancellationToken cancellationToken = default)
        {
            // AjustarDpsVilaVelha(ref dps);

            //var xmlDps = Uteis.GerarXmlDpsSemAssinatura(dps);

            //xmlDps = dps.GetXml();

            dps.Assinar(Configuracao);

            ValidarSchema(SchemaNFSe.DPS, dps.Xml, dps.Versao);

            var xmlComNFse = AdicionarNFSeVilaVelha(dps.Xml, dps);

            xmlComNFse = Uteis.AssinarUsandoOCampoInfNFSe(xmlComNFse, Configuracao);

            var soapXml = Uteis.MontarSoap(xmlComNFse, "NotaFiscalNacionalGerar");

            var documento = dps.Informacoes.Prestador.CPF ?? dps.Informacoes.Prestador.CNPJ;

            // salva DPS xml
            await GravarDpsEmDiscoAsync(
                dps.Xml,
                $"{dps.Informacoes.NumeroDps:000000}_dps.xml",
                documento,
                dps.Informacoes.DhEmissao.DateTime
            , cancellationToken: cancellationToken);

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][Common.Types.TipoUrl.Enviar];

            this.Log().Debug($"Webservice Vila Velha: [Enviar][Envio] - {dps.Xml}");

            // salva envio SOAP
            await GravarArquivoEmDiscoAsync(
                soapXml,
                $"Enviar-{dps.Informacoes.NumeroDps:000000}-env.xml",
                documento
            , cancellationToken: cancellationToken);

            var content = new StringContent(soapXml, Encoding.UTF8, "text/xml");
            content.Headers.Clear();
            content.Headers.Add("Content-Type", "text/xml; charset=utf-8");

            using var httpResponse = await SendAsync(content, HttpMethod.Post, url, cancellationToken: cancellationToken);

            var respostaXml = await httpResponse.Content.ReadAsStringAsync();

            this.Log().Debug($"Webservice Vila Velha: [Enviar][Resposta] - {respostaXml}");

            // salva resposta SOAP
            await GravarArquivoEmDiscoAsync(
                respostaXml,
                $"Enviar-{dps.Informacoes.NumeroDps:000000}-resp.xml",
                documento
            , cancellationToken: cancellationToken);

            var retorno = NFSeResponse<RespostaEnvioDps>.Create(
                dps.Xml,
                soapXml,
                respostaXml,
                httpResponse.IsSuccessStatusCode
            );

            // se retorno contiver NFSe
            if (retorno.Sucesso && retorno.JsonRetorno.Contains("PROCESSADO_COM_SUCESSO"))
            {
                await GravarNFSeEmDiscoAsync(
                    retorno.JsonRetorno,
                    $"{dps.Informacoes.NumeroDps:000000}_nfse.xml",
                    documento,
                    dps.Informacoes.DhEmissao.DateTime
                , cancellationToken: cancellationToken);
            }

            return retorno;
        }

        #endregion NFS-e

        #endregion Métodos

        #region Métodos Auxiliares

        

        private static void AjustarDpsVilaVelha(ref Dps dps)
        {
            dps.Informacoes.LocalidadeEmitente = "3205200";
            dps.Informacoes.Servico.Localidade.CodMunicipioPrestacao = "3205200";

            if (dps.Informacoes.Prestador.Endereco is { Municipio: null } endereco)
            {
                endereco.Municipio = new MunicipioNacional
                {
                    CodMunicipio = "3205200"
                };
            }
        }

        private static string AdicionarEventoDeCancelarVilaVelha(PedidoRegistroEvento evento)
        {
            XNamespace ns = "http://www.sped.fazenda.gov.br/nfse";

            EventoCancelamento cancelamento = (EventoCancelamento)evento.Informacoes.Evento;

            string infEvtId = "EVT" + evento.Informacoes.Id.Substring(3) + evento.Informacoes.nSeq;

            var canEvt = new XDocument(
                new XElement(ns + "evento",
                    new XAttribute("versao", "1.00"),
                    new XElement(ns + "infEvento",
                        new XAttribute("Id", infEvtId),
                        new XElement(ns + "verAplic", "SilTecnologia_v1.00"),
                        new XElement(ns + "ambGer", "1"),
                        new XElement(ns + "nSeqEvento", evento.Informacoes.nSeq),
                        new XElement(ns + "dhProc", evento.Informacoes.DhEvento.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                        new XElement(ns + "nDFSe", evento.Informacoes.nSeq),
                        new XElement(ns + "pedRegEvento",
                        new XAttribute("versao", "1.00"),
                            new XElement(ns + "infPedReg",
                                new XAttribute("Id", evento.Informacoes.Id),
                                new XElement("tpAmb", "1"),
                                new XElement(ns + "verAplic", "SilTecnologia_v1.00"),
                                new XElement(ns + "dhEvento", evento.Informacoes.DhEvento.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                                new XElement(ns + (string.IsNullOrEmpty(evento.Informacoes.CPFAutor) ? "CNPJAutor" : "CPFAutor"), string.IsNullOrEmpty(evento.Informacoes.CPFAutor) ? evento.Informacoes.CNPJAutor.OnlyNumbers() : evento.Informacoes.CPFAutor.OnlyNumbers()),
                                new XElement(ns + "chNFSe", evento.Informacoes.ChNFSe),
                                new XElement(ns + "e101101", 
                                    new XElement(ns + "xDesc", cancelamento.Descricao),
                                    new XElement(ns + "cMotivo", cancelamento.CodMotivo.GetDFeValue()),
                                    new XElement(ns + "xMotivo", cancelamento.Motivo)
                                )
                            )
                        )
                    )
                )
            );

            return canEvt.ToString();
        }

        private static string AdicionarNFSeVilaVelha(string xmlEnvio, Dps dps)
        {
            xmlEnvio = xmlEnvio.Replace("<?xml version=\"1.0\" encoding=\"utf-8\"?>", "").Trim();

            var dpsElement = XElement.Parse(xmlEnvio);

            var assinaturaDps = dpsElement.Elements().FirstOrDefault(x => x.Name.LocalName == "Signature");
            assinaturaDps?.Remove();

            string nfseId = "NFS"
                + "3205200"
                + "1"
                + (string.IsNullOrEmpty(dps.Informacoes.Prestador.CPF) ? "2" : "1")
                + (string.IsNullOrEmpty(dps.Informacoes.Prestador.CPF)
                    ? Uteis.SomenteDigitos(dps.Informacoes.Prestador.CNPJ).PadLeft(14, '0')
                    : Uteis.SomenteDigitos(dps.Informacoes.Prestador.CPF).PadLeft(14, '0'))
                + dps.Informacoes.NumeroDps.ToString().PadLeft(13, '0')
                + dps.Informacoes.Competencia.ToString("yyMM")
                + dps.Informacoes.NumeroDps.ToString().PadLeft(9, '0');

            nfseId += Uteis.CalcularDvModulo11(nfseId);

            XNamespace ns = "http://www.sped.fazenda.gov.br/nfse";

            var emit = new XElement(ns + "emit");

            if (string.IsNullOrEmpty(dps.Informacoes.Prestador.CPF))
                emit.Add(new XElement(ns + "CNPJ", Uteis.SomenteDigitos(dps.Informacoes.Prestador.CNPJ)));
            else
                emit.Add(new XElement(ns + "CPF", Uteis.SomenteDigitos(dps.Informacoes.Prestador.CPF)));

            emit.Add(new XElement(ns + "IM", dps.Informacoes.Prestador.InscricaoMunicipal));

            var enderNac = MontarEnderNacDoEmit(ns, dpsElement);
            if (enderNac != null)
                emit.Add(enderNac);

            var nfse = new XDocument(
                new XElement(ns + "NFSe",
                    new XAttribute("versao", "1.00"),
                    new XElement(ns + "infNFSe",
                        new XAttribute("Id", nfseId),
                        new XElement(ns + "xLocEmi", "Vila Velha"),
                        new XElement(ns + "xLocPrestacao", "Vila Velha"),
                        new XElement(ns + "nNFSe", "0"),
                        new XElement(ns + "cLocIncid", "3205200"),
                        new XElement(ns + "xLocIncid", "Vila Velha"),
                        new XElement(ns + "xTribNac", "Serviços de registros públicos, cartorários e notariais."),
                        new XElement(ns + "verAplic", "SilTecnologia_v1.00"),
                        new XElement(ns + "ambGer", "1"),
                        new XElement(ns + "tpEmis", "2"),
                        new XElement(ns + "cStat", "100"),
                        new XElement(ns + "dhProc", dps.Informacoes.DhEmissao.ToString("yyyy-MM-ddTHH:mm:sszzz")),
                        new XElement(ns + "nDFSe", dps.Informacoes.NumeroDps.ToString()),
                        emit,
                        new XElement(ns + "valores",
                            new XElement(ns + "vBC", Uteis.FormatarValorPadraoNFSe(dps.Informacoes.Valores.ValoresServico.Valor)),
                            new XElement(ns + "pAliqAplic", Uteis.FormatarValorPadraoNFSe(dps.Informacoes.Valores.Tributos.Total.PorcentagemTotal.TotalMunicipal)),
                            new XElement(ns + "vISSQN", Uteis.FormatarValorPadraoNFSe(
                                    (dps.Informacoes.Valores.ValoresServico.Valor - (dps.Informacoes.Valores.ValoresDeducaoReducao != null ? dps.Informacoes.Valores.ValoresDeducaoReducao.Valor.Value : 0.00m))
                                    * (dps.Informacoes.Valores.Tributos.Total.PorcentagemTotal.TotalMunicipal / 100m))),
                            new XElement(ns + "vTotalRet", Uteis.FormatarValorPadraoNFSe(dps.Informacoes.Valores.ValoresDeducaoReducao != null ? dps.Informacoes.Valores.ValoresDeducaoReducao.Valor.Value : 0.00m)),
                            new XElement(ns + "vLiq", Uteis.FormatarValorPadraoNFSe(dps.Informacoes.Valores.ValoresServico.Valor - (dps.Informacoes.Valores.ValoresDeducaoReducao != null ? dps.Informacoes.Valores.ValoresDeducaoReducao.Valor.Value : 0.00m)))
                        ),
                        dpsElement
                    )
                )
            );

            return nfse.ToString();
        }

        private static XElement? MontarEnderNacDoEmit(XNamespace ns, XElement dpsElement)
        {
            var prest = dpsElement.Descendants().FirstOrDefault(x => x.Name.LocalName == "prest");
            var end = prest?.Elements().FirstOrDefault(x => x.Name.LocalName == "end");

            if (end == null)
                return null;

            string? xLgr = end.Elements().FirstOrDefault(x => x.Name.LocalName == "xLgr")?.Value;
            string? nro = end.Elements().FirstOrDefault(x => x.Name.LocalName == "nro")?.Value;
            string? xCpl = end.Elements().FirstOrDefault(x => x.Name.LocalName == "xCpl")?.Value;
            string? xBairro = end.Elements().FirstOrDefault(x => x.Name.LocalName == "xBairro")?.Value;
            string? cep = end.Elements().FirstOrDefault(x => x.Name.LocalName == "CEP")?.Value;

            // Como no seu DPS de prestador não existe cMun/UF/CEP dentro de <end>,
            // você precisa preencher manualmente ou puxar de outra fonte.
            var cMun = "3205200";
            var uf = "ES";
            //var cep = "29100000"; // troque pelo CEP real se tiver

            var enderNac = new XElement(ns + "enderNac",
                new XElement(ns + "xLgr", xLgr ?? "NAO INFORMADO"),
                new XElement(ns + "nro", string.IsNullOrWhiteSpace(nro) ? "0" : nro),
                new XElement(ns + "xBairro", xBairro ?? "NAO INFORMADO"),
                new XElement(ns + "cMun", cMun ?? "NAO INFORMADO"),
                new XElement(ns + "UF", uf ?? "NAO INFORMADO"),
                new XElement(ns + "CEP", cep ?? "NAO INFORMADO")
            );

            if (!string.IsNullOrWhiteSpace(xCpl))
                enderNac.Add(new XElement(ns + "xCpl", xCpl));

            return enderNac;
        }

        public override Task<NFSeResponse<RespostaEnvioDps>> ConsultaChaveDpsAsync(string chave, string token, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        #endregion Métodos Auxiliares
    }
}
