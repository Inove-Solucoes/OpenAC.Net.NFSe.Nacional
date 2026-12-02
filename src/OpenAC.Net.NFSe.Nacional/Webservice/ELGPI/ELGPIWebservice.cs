using OpenAC.Net.DFe.Core.Storage;
using OpenAC.Net.DFe.Core.Http;
using OpenAC.Net.DFe.Core.Common;
using OpenAC.Net.Core.Logging;
using OpenAC.Net.NFSe.Nacional.Common;
using OpenAC.Net.NFSe.Nacional.Common.Model;
using OpenAC.Net.NFSe.Nacional.Common.Types;
using System;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace OpenAC.Net.NFSe.Nacional.Webservice.ELGPI
{
    /// <summary>
    /// Provedor para o Webservice ELGPI.
    /// Este é o provedor de 27 municípios
    /// Autor: Lucas Giovani de Paula Salgado
    /// Contato: lucas@salgado.dev
    /// Data: 13/03/2026
    /// </summary>
    public class ELGPIWebservice : NFSeWebserviceBase
    {
        #region Constructor
        /// <summary>
        /// Inicializa uma nova instância da classe <see cref="ELGPIWebservice"/>
        /// </summary>
        /// <param name="configuracaoNFSe">Configuração da NFSe.</param>
        /// <param name="serviceInfo">Informações do serviço</param>
        public ELGPIWebservice(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo)
            : this(configuracaoNFSe, serviceInfo, null)
        { Console.WriteLine("Provider ELG GPI Caregado."); }

        public ELGPIWebservice(ConfiguracaoNFSe configuracaoNFSe, NFSeServiceInfo serviceInfo, IDFeHttpTransport? httpTransport)
            : base(configuracaoNFSe, serviceInfo, httpTransport)
        { }

        #endregion Constructor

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
        /// Retorna a NFS-e utilizando a chave de acesso
        /// </summary>
        /// <param name="id">Identificação do DPS.</param>
        /// <param name="token">Token de integração com a prefeitura.</param>
        /// <returns>Resposta da consulta contendo a chave de acesso.</returns>
        /// <param name="cancellationToken">Token para cancelar a operação assíncrona.</param>
        public override async Task<NFSeResponse<RespostaEnvioDps>> ConsultaChaveDpsAsync(string chave, string token, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(token))
                throw new Exception("O Token de acesso não foi informado nas configurações");

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][TipoUrl.ConsultarChave];
            using var httpResponse = await SendAsync(null, HttpMethod.Get, $"{url}/{chave}?token={token}", cancellationToken: cancellationToken);

            var strResponse = await httpResponse.Content.ReadAsStringAsync();

            var retorno = NFSeResponse<RespostaEnvioDps>.Create(string.Empty, string.Empty, strResponse, httpResponse.IsSuccessStatusCode, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true });

            return retorno;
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
            if (string.IsNullOrEmpty(token))
                throw new Exception("O Token de acesso não foi informado nas configurações");

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][TipoUrl.ConsultaExisteDps];
            using var httpResponse = await SendAsync(null, HttpMethod.Get, $"{url}/{idDPS}?token={token}", cancellationToken: cancellationToken);

            var strResponse = await httpResponse.Content.ReadAsStringAsync();

            var retorno = NFSeResponse<RespostaEnvioDps>.Create(string.Empty, string.Empty, strResponse, httpResponse.IsSuccessStatusCode, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase, PropertyNameCaseInsensitive = true });

            return retorno;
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
            if (evento.Informacoes.Evento.Descricao == null || string.IsNullOrEmpty(evento.Informacoes.Evento.Descricao))
                throw new Exception("O Token de acesso não foi informado nas configurações");

            var token = evento.Informacoes.Evento.Descricao;
            evento.Informacoes.Evento.Descricao = "Cancelamento de NFS-e";

            evento.Assinar(Configuracao);

            var documento = evento.Informacoes.CPFAutor ?? evento.Informacoes.CNPJAutor;

            var prefixoNomeArquivoDps = Configuracao.Arquivos.PadronizarNomes
                ? evento.Informacoes.Id
                : $"{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento.Descricao}";

            await GravarDpsEmDiscoAsync(evento.Xml, $"{prefixoNomeArquivoDps}_evento.xml",
                    documento, evento.Informacoes.DhEvento.DateTime, DFeArquivoExiste.LancarErro, cancellationToken: cancellationToken);

            var envio = new EventoEnvio
            {
                XmlEvento = evento.Xml
            };

            var content = JsonContent.Create(envio);
            var strEnvio = await content.ReadAsStringAsync();

            this.Log().Debug($"Webservice: [Evento][Envio] - {strEnvio}");

            // O arquivo local contém XML legível; o content enviado à API mantém GZip/Base64.
            var jsonArquivo = JsonSerializer.Serialize(new { pedidoRegistroEventoXmlGZipB64 = envio.XmlEvento },
                new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
            await GravarArquivoEmDiscoAsync(jsonArquivo, $"Evento-{prefixoNomeArquivoDps}-env.json",
                documento, cancellationToken: cancellationToken);

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][TipoUrl.EnviarEvento];

            const string sufixoEventos = "/eventos";
            var urlBase = url.EndsWith(sufixoEventos, StringComparison.OrdinalIgnoreCase)
                ? url.Substring(0, url.Length - sufixoEventos.Length)
                : url.TrimEnd('/');
            var urlEvento = $"{urlBase}/{evento.Informacoes.ChNFSe}/eventos?token={Uri.EscapeDataString(token)}";

            using var httpResponse = await SendAsync(content, HttpMethod.Post, urlEvento, cancellationToken: cancellationToken);

            var strResponse = await httpResponse.Content.ReadAsStringAsync();

            this.Log().Debug($"Webservice: [Evento][Resposta] - {strResponse}");

            await GravarArquivoEmDiscoAsync(strResponse, $"Evento-{prefixoNomeArquivoDps}-resp.json",
                documento, cancellationToken: cancellationToken);

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            };

            RespostaEnvioEvento? respostaEvento = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(strResponse))
                    respostaEvento = JsonSerializer.Deserialize<RespostaEnvioEvento>(strResponse, jsonOptions);
            }
            catch (Exception)
            {
                // O retorno original será mantido em JsonRetorno para diagnóstico.
            }

            var sucesso = httpResponse.IsSuccessStatusCode &&
                          respostaEvento != null &&
                          respostaEvento.Erros.Count == 0 &&
                          !string.IsNullOrWhiteSpace(respostaEvento.XmlEvento);

            var retorno = NFSeResponse<RespostaEnvioEvento>.Create(evento.Xml, strEnvio, strResponse, sucesso, jsonOptions);

            if (retorno.Sucesso && retorno.Resultado != null &&
                !string.IsNullOrWhiteSpace(retorno.Resultado.XmlEvento))
            {
                var prefixoNomeArquivoEventoNfse = Configuracao.Arquivos.PadronizarNomes
                    ? evento.Informacoes.ChNFSe
                    : $"{evento.Informacoes.ChNFSe}{evento.Informacoes.Evento.Descricao}";

                var nSeqEvento = XDocument.Parse(retorno.Resultado.XmlEvento)
                    .Descendants()
                    .FirstOrDefault(x => x.Name.LocalName == "nSeqEvento")?.Value ?? "00";

                await GravarNFSeEmDiscoAsync(retorno.Resultado.XmlEvento, $"{prefixoNomeArquivoEventoNfse}_evento_{nSeqEvento}.xml", documento, evento.Informacoes.DhEvento.DateTime, DFeArquivoExiste.LancarErro, cancellationToken: cancellationToken);
            }

            return retorno;
        }

        #endregion Eventos

        #region NFS-e

        // <summary>
        /// Recepciona a DPS e gera a NFS-e de forma síncrona.
        /// </summary>
        /// <param name="dps">DPS a ser enviada.</param>
        /// <returns>Resposta do envio da DPS.</returns>
        public override async Task<NFSeResponse<RespostaEnvioDps>> EnviarAsync(Dps dps, CancellationToken cancellationToken = default)
        {
            if (dps.Informacoes.Servico.InformacoesComplementares == null || string.IsNullOrEmpty(dps.Informacoes.Servico.InformacoesComplementares.Informacoes))
                throw new Exception("O Token de acesso não foi informado nas configurações");

            var token = dps.Informacoes.Servico.InformacoesComplementares.Informacoes;
            // O token segue na autenticação; null omite xInfComp, pois o schema rejeita texto vazio.
            dps.Informacoes.Servico.InformacoesComplementares.Informacoes = null;
            
            dps.Assinar(Configuracao, usarLayoutMunicipal: Configuracao.WebServices.Ambiente != DFeTipoAmbiente.Homologacao);
            
            ValidarSchema(SchemaNFSe.DPS, dps.Xml, dps.Versao);

            var documento = dps.Informacoes.Prestador.CPF ?? dps.Informacoes.Prestador.CNPJ;

            await GravarDpsEmDiscoAsync(dps.Xml, $"{dps.Informacoes.NumeroDps:000000}_dps.xml",
                documento, dps.Informacoes.DhEmissao.DateTime, cancellationToken: cancellationToken);

            var envio = new DpsEnvio
            {
                XmlDps = dps.Xml
            };

            var content = JsonContent.Create(envio);
            var strEnvio = await content.ReadAsStringAsync();

            this.Log().Debug($"Webservice ELG GPI: [Enviar][Envio] - {strEnvio}");

            // O arquivo local contém XML legível; o content enviado à API mantém GZip/Base64.
            var jsonArquivo = JsonSerializer.Serialize(new { dpsXmlGZipB64 = envio.XmlDps },
                new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping });
            await GravarArquivoEmDiscoAsync(jsonArquivo, $"Enviar-{dps.Informacoes.NumeroDps:000000}-env.json", documento, cancellationToken: cancellationToken);

            var url = ServiceInfo[Configuracao.WebServices.Ambiente][TipoUrl.Enviar];
            using var httpResponse = await SendAsync(content, HttpMethod.Post, $"{url}?token={token}", cancellationToken: cancellationToken);

            var strResponse = await httpResponse.Content.ReadAsStringAsync();

            var respostaVazia = string.IsNullOrWhiteSpace(strResponse) || strResponse.Trim() == "{}";

            var sucesso = httpResponse.StatusCode == HttpStatusCode.NoContent ||
                          (httpResponse.IsSuccessStatusCode && !respostaVazia);

            this.Log().Debug($"Webservice ELG GPI: [Enviar][Resposta] - {strResponse}");

            await GravarArquivoEmDiscoAsync(strResponse, $"Enviar-{dps.Informacoes.NumeroDps:000000}-resp.json", documento, cancellationToken: cancellationToken);
            var retorno = NFSeResponse<RespostaEnvioDps>.Create(dps.Xml, await JsonContent.Create(envio.XmlDps).ReadAsStringAsync(), strResponse, sucesso, new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            if (retorno.Sucesso && retorno.Resultado != null && !retorno.JsonRetorno.Contains("em processamento adn nacional"))
                await GravarNFSeEmDiscoAsync(retorno.Resultado.XmlNFSe, $"{dps.Informacoes.NumeroDps:000000}_nfse.xml", documento, dps.Informacoes.DhEmissao.DateTime, cancellationToken: cancellationToken);

            return retorno;
        }

        #endregion NFS-e

        #endregion Métodos
    }
}
